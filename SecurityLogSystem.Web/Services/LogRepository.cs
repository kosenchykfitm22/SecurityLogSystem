using System;
using System.Collections.Generic;
using System.Linq;
using SecurityLogSystem.Core;

namespace SecurityLogSystem.Web.Services
{
    public class LogRepository
    {
        private readonly List<LogEntry> _logs = new();
        private readonly object _lock = new();

        public void Add(LogEntry log)
        {
            lock (_lock)
            {
                _logs.Add(log);
            }
        }

        public IEnumerable<LogEntry> GetAll()
        {
            lock (_lock)
            {
                return _logs.OrderByDescending(x => x.Timestamp).ToList();
            }
        }

        public IEnumerable<LogEntry> Search(string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return GetAll();

            lock (_lock)
            {
                return _logs.Where(x => 
                    x.Message.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    x.Source.Contains(query, StringComparison.OrdinalIgnoreCase)
                ).OrderByDescending(x => x.Timestamp).ToList();
            }
        }
    }
}
