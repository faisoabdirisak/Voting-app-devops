
using System;
using System.Diagnostics;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Worker
{
    public static class HealthServer
    {
        private static int initialized = 0;
        private static int dependenciesReady = 0;

        private static long lastHeartbeat =
            Stopwatch.GetTimestamp();

        private static readonly TimeSpan HeartbeatTimeout =
            TimeSpan.FromSeconds(60);

        public static void MarkInitialized()
        {
            Heartbeat();
            Volatile.Write(ref initialized, 1);
        }

        public static void SetDependenciesReady(bool ready)
        {
            Volatile.Write(
                ref dependenciesReady,
                ready ? 1 : 0
            );
        }

        public static void Heartbeat()
        {
            Interlocked.Exchange(
                ref lastHeartbeat,
                Stopwatch.GetTimestamp()
            );
        }

        private static bool IsInitialized()
        {
            return Volatile.Read(ref initialized) == 1;
        }

        private static bool IsAlive()
        {
            long elapsed =
                Stopwatch.GetTimestamp() -
                Interlocked.Read(ref lastHeartbeat);

            double seconds =
                (double)elapsed / Stopwatch.Frequency;

            return seconds <= HeartbeatTimeout.TotalSeconds;
        }

        private static bool IsReady()
        {
            return IsInitialized()
                && IsAlive()
                && Volatile.Read(ref dependenciesReady) == 1;
        }

        public static void Start(int port)
        {
            var listener = new HttpListener();

            listener.Prefixes.Add(
                $"http://*:{port}/"
            );

            listener.Start();

            Console.WriteLine(
                $"Worker health server listening on port {port}"
            );

            _ = Task.Run(async () =>
            {
                while (listener.IsListening)
                {
                    var context =
                        await listener.GetContextAsync();

                    try
                    {
                        await HandleRequest(context);
                    }
                    catch (Exception)
                    {
                        context.Response.Abort();
                    }
                }
            });
        }

        private static async Task HandleRequest(
            HttpListenerContext context)
        {
            bool healthy;
            string status;

            switch (context.Request.Url.AbsolutePath)
            {
                case "/health/startup":
                    healthy = IsInitialized();
                    status = healthy
                        ? "started"
                        : "starting";
                    break;

                case "/health/live":
                    healthy = IsAlive();
                    status = healthy
                        ? "alive"
                        : "unhealthy";
                    break;

                case "/health/ready":
                    healthy = IsReady();
                    status = healthy
                        ? "ready"
                        : "not_ready";
                    break;

                default:
                    context.Response.StatusCode = 404;
                    context.Response.Close();
                    return;
            }

            string json =
                $"{{\"service\":\"worker\",\"status\":\"{status}\"}}";

            byte[] body = Encoding.UTF8.GetBytes(json);

            context.Response.StatusCode =
                healthy ? 200 : 503;

            context.Response.ContentType =
                "application/json";

            context.Response.ContentLength64 =
                body.Length;

            await context.Response.OutputStream.WriteAsync(
                body, 0, body.Length
            );

            context.Response.Close();
        }
    }
}
