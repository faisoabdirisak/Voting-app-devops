
using System;
using System.Data;
using System.Data.Common;
using System.Threading;
using Newtonsoft.Json;
using Npgsql;
using StackExchange.Redis;

namespace Worker
{
    public class Program
    {
        public static int Main(string[] args)
        {
            try
            {
                // Application environment
                string appEnv =
                    Environment.GetEnvironmentVariable("APP_ENV")
                    ?? "development";

                // PostgreSQL configuration
                var dbConfig = new NpgsqlConnectionStringBuilder
                {
                    Host = RequiredEnv("DB_HOST"),

                    Port = int.Parse(
                        Environment.GetEnvironmentVariable("DB_PORT")
                        ?? "5432"
                    ),

                    Database = RequiredEnv("DB_NAME"),
                    Username = RequiredEnv("DB_USER"),
                    Password = RequiredEnv("DB_PASSWORD"),

                    KeepAlive = 30
                };

                // Redis configuration
                string redisHost = RequiredEnv("REDIS_HOST");

                int redisPort = int.Parse(
                    Environment.GetEnvironmentVariable("REDIS_PORT")
                    ?? "6379"
                );

                int redisDb = int.Parse(
                    Environment.GetEnvironmentVariable("REDIS_DB")
                    ?? "0"
                );

                Console.WriteLine($"Environment: {appEnv}");

                using var pgsql =
                    OpenDbConnection(dbConfig.ConnectionString);

                using var redisConn =
                    OpenRedisConnection(redisHost, redisPort);

                var redis = redisConn.GetDatabase(redisDb);

                var definition = new
                {
                    vote = "",
                    voter_id = ""
                };

                // Continuously process voting messages
                while (true)
                {
                    Thread.Sleep(100);

                    // Restore database connectivity before consuming
                    if (pgsql.State != ConnectionState.Open)
                    {
                        Console.WriteLine("Reconnecting DB");

                        pgsql.Close();
                        pgsql.Open();
                    }

                    RedisValue message = redis.ListLeftPop("votes");

                    if (message.IsNull)
                    {
                        continue;
                    }

                    var vote = JsonConvert.DeserializeAnonymousType(
                        message.ToString(),
                        definition
                    );

                    if (vote == null ||
                        string.IsNullOrWhiteSpace(vote.voter_id) ||
                        vote.voter_id.Length > 255 ||
                        (vote.vote != "a" && vote.vote != "b"))
                    {
                        Console.Error.WriteLine(
                            "Invalid voting message"
                        );

                        continue;
                    }

                    Console.WriteLine(
                        $"Processing vote for '{vote.vote}'"
                    );

                    UpdateVote(
                        pgsql,
                        vote.voter_id,
                        vote.vote
                    );
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(
                    $"Worker failed: {ex.GetType().Name}"
                );

                return 1;
            }
        }

        // Validate required configuration
        private static string RequiredEnv(string name)
        {
            string value =
                Environment.GetEnvironmentVariable(name);

            if (string.IsNullOrWhiteSpace(value))
            {
                throw new InvalidOperationException(
                    $"Missing required environment variable: {name}"
                );
            }

            return value;
        }

        // Establish PostgreSQL connection
        private static NpgsqlConnection OpenDbConnection(
            string connectionString)
        {
            while (true)
            {
                var connection =
                    new NpgsqlConnection(connectionString);

                try
                {
                    connection.Open();

                    using var command =
                        connection.CreateCommand();

                    command.CommandText = @"
                        CREATE TABLE IF NOT EXISTS votes (
                            id VARCHAR(255) NOT NULL UNIQUE,
                            vote VARCHAR(255) NOT NULL
                        )";

                    command.ExecuteNonQuery();

                    Console.WriteLine("Connected to db");

                    return connection;
                }
                catch (DbException)
                {
                    connection.Dispose();

                    Console.Error.WriteLine("Waiting for db");

                    Thread.Sleep(1000);
                }
            }
        }

        // Establish Redis connection
        private static ConnectionMultiplexer OpenRedisConnection(
            string hostname,
            int port)
        {
            var options = new ConfigurationOptions
            {
                AbortOnConnectFail = false
            };

            options.EndPoints.Add(hostname, port);

            while (true)
            {
                try
                {
                    Console.WriteLine("Connecting to redis");

                    var connection =
                        ConnectionMultiplexer.Connect(options);

                    Console.WriteLine("Redis client initialized");

                    return connection;
                }
                catch (RedisConnectionException)
                {
                    Console.Error.WriteLine("Waiting for redis");

                    Thread.Sleep(1000);
                }
            }
        }

        // Insert or update a vote
        private static void UpdateVote(
            NpgsqlConnection connection,
            string voterId,
            string vote)
        {
            using var command = connection.CreateCommand();

            command.CommandText = @"
                INSERT INTO votes (id, vote)
                VALUES (@id, @vote)
                ON CONFLICT (id)
                DO UPDATE SET vote = EXCLUDED.vote";

            command.Parameters.AddWithValue("@id", voterId);
            command.Parameters.AddWithValue("@vote", vote);

            command.ExecuteNonQuery();
        }
    }
}
