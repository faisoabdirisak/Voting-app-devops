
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
                // ==========================================
                // Health server configuration
                // ==========================================

                int healthPort = int.Parse(
                    Environment.GetEnvironmentVariable(
                        "WORKER_HEALTH_PORT"
                    ) ?? "8080"
                );

                HealthServer.Start(healthPort);

                HealthServer.SetDependenciesReady(false);

                // ==========================================
                // Application environment
                // ==========================================

                string appEnv =
                    Environment.GetEnvironmentVariable("APP_ENV")
                    ?? "development";

                // ==========================================
                // PostgreSQL configuration
                // ==========================================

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

                // ==========================================
                // Redis configuration
                // ==========================================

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

                // ==========================================
                // Initialize application dependencies
                // ==========================================

                using var pgsql =
                    OpenDbConnection(dbConfig.ConnectionString);

                using var redisConn =
                    OpenRedisConnection(redisHost, redisPort);

                var redis = redisConn.GetDatabase(redisDb);

                // Verify Redis is available before initialization
                while (true)
                {
                    try
                    {
                        redis.Ping();
                        break;
                    }
                    catch (RedisException)
                    {
                        Console.Error.WriteLine(
                            "Waiting for Redis connectivity"
                        );

                        Thread.Sleep(1000);
                    }
                }

                // Mark successful Worker initialization
                HealthServer.Heartbeat();

                HealthServer.SetDependenciesReady(true);

                HealthServer.MarkInitialized();

                Console.WriteLine(
                    "Worker initialization completed"
                );

                // ==========================================
                // Voting message definition
                // ==========================================

                var definition = new
                {
                    vote = "",
                    voter_id = ""
                };

                // ==========================================
                // Dependency health monitoring
                // ==========================================

                long nextDependencyCheck = 0;

                bool dependenciesHealthy = true;

                // ==========================================
                // Continuously process voting messages
                // ==========================================

                while (true)
                {
                    // Update Worker liveness heartbeat
                    HealthServer.Heartbeat();

                    Thread.Sleep(100);

                    // ======================================
                    // Restore PostgreSQL connectivity
                    // ======================================

                    if (pgsql.State != ConnectionState.Open)
                    {
                        dependenciesHealthy = false;

                        HealthServer.SetDependenciesReady(false);

                        Console.WriteLine("Reconnecting DB");

                        try
                        {
                            pgsql.Close();

                            pgsql.Open();

                            // Force immediate dependency validation
                            nextDependencyCheck = 0;

                            Console.WriteLine(
                                "Database connection restored"
                            );
                        }
                        catch (DbException)
                        {
                            Console.Error.WriteLine(
                                "Database reconnection failed"
                            );

                            Thread.Sleep(1000);

                            continue;
                        }
                    }

                    // ======================================
                    // Periodic dependency health checks
                    // ======================================

                    if (Environment.TickCount64 >= nextDependencyCheck)
                    {
                        nextDependencyCheck =
                            Environment.TickCount64 + 5000;

                        try
                        {
                            // Verify Redis connectivity
                            redis.Ping();

                            // Verify PostgreSQL connectivity
                            using (var healthCommand =
                                pgsql.CreateCommand())
                            {
                                healthCommand.CommandText =
                                    "SELECT 1";

                                healthCommand.CommandTimeout = 2;

                                healthCommand.ExecuteScalar();
                            }

                            dependenciesHealthy = true;

                            HealthServer.SetDependenciesReady(true);
                        }
                        catch (Exception)
                        {
                            dependenciesHealthy = false;

                            HealthServer.SetDependenciesReady(false);

                            Console.Error.WriteLine(
                                "Worker dependency health check failed"
                            );

                            Thread.Sleep(1000);

                            continue;
                        }
                    }

                    // ======================================
                    // Prevent consumption while unhealthy
                    // ======================================

                    if (!dependenciesHealthy)
                    {
                        Thread.Sleep(1000);

                        continue;
                    }

                    // ======================================
                    // Retrieve vote from Redis
                    // ======================================

                    RedisValue message;

                    try
                    {
                        message = redis.ListLeftPop("votes");
                    }
                    catch (RedisException)
                    {
                        dependenciesHealthy = false;

                        HealthServer.SetDependenciesReady(false);

                        nextDependencyCheck = 0;

                        Console.Error.WriteLine(
                            "Redis vote retrieval failed"
                        );

                        Thread.Sleep(1000);

                        continue;
                    }

                    if (message.IsNull)
                    {
                        continue;
                    }

                    // ======================================
                    // Deserialize voting message
                    // ======================================

                    var vote = JsonConvert.DeserializeAnonymousType(
                        message.ToString(),
                        definition
                    );

                    // ======================================
                    // Validate voting message
                    // ======================================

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

                    // ======================================
                    // Store vote in PostgreSQL
                    // ======================================

                    UpdateVote(
                        pgsql,
                        vote.voter_id,
                        vote.vote
                    );
                }
            }
            catch (Exception ex)
            {
                HealthServer.SetDependenciesReady(false);

                Console.Error.WriteLine(
                    $"Worker failed: {ex.GetType().Name}"
                );

                return 1;
            }
        }

        // ==========================================
        // Validate required configuration
        // ==========================================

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

        // ==========================================
        // Establish PostgreSQL connection
        // ==========================================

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

        // ==========================================
        // Establish Redis connection
        // ==========================================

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

        // ==========================================
        // Insert or update a vote
        // ==========================================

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
