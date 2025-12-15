using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using SecurityLogSystem.Core;

namespace SecurityLogSystem.Collector
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Starting Security Collector...");
            var client = new HttpClient();
            var apiUrl = "http://localhost:5275/api/logs"; 

            Console.WriteLine($"Sending logs to {apiUrl} (Press Ctrl+C to stop)");

            var random = new Random();
            var levels = new[] { "Info", "Warning", "Error", "Critical" };
            var sources = new[] { "Firewall", "AuthService", "Database", "Gateway" };

            while (true)
            {
                try
                {
                    var log = new LogEntry
                    {
                        Timestamp = DateTime.UtcNow,
                        Source = sources[random.Next(sources.Length)],
                        Level = levels[random.Next(levels.Length)],
                        Message = $"Simulated event {random.Next(1000, 9999)} occurred.",
                        Properties = new Dictionary<string, string> { { "User", "admin" } }
                    };

                    var response = await client.PostAsJsonAsync(apiUrl, log);
                    if (response.IsSuccessStatusCode)
                    {
                        Console.WriteLine($"[Sent] {log.Level}: {log.Message}");
                    }
                    else
                    {
                        Console.WriteLine($"[Error] Failed to send: {response.StatusCode}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[Exception] {ex.Message}");
                }

                await Task.Delay(2000); 
            }
        }
    }
}
