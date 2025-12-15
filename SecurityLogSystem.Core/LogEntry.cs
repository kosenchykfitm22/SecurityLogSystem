using System;
using System.Collections.Generic;

namespace SecurityLogSystem.Core
{
    public class LogEntry
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public string Source { get; set; } = string.Empty;
        public string Level { get; set; } = "Info"; 
        public string Message { get; set; } = string.Empty;
        public Dictionary<string, string> Properties { get; set; } = new();
    }
}
