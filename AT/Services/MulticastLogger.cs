using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;

namespace AT.Services
{
    public class MulticastLogger
    {
        private Action<string>? _logHandlers;
        private readonly ConcurrentQueue<string> _memoryLogs = new();
        public string LogFilePath { get; }

        public MulticastLogger(string? logFilePath = null)
        {
            LogFilePath = logFilePath ?? Path.Combine(AppContext.BaseDirectory, "app-operations.log");
            AddHandler(LogToConsole);
            AddHandler(LogToFile);
            AddHandler(LogToMemory);
        }

        public void AddHandler(Action<string> handler) => _logHandlers += handler;
        public void RemoveHandler(Action<string> handler) => _logHandlers -= handler;

        public void LogToConsole(string message)
            => Console.WriteLine($"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}");

        public void LogToFile(string message)
        {
            try
            {
                var line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}{Environment.NewLine}";
                File.AppendAllText(LogFilePath, line, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                _memoryLogs.Enqueue($"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - ERROR writing log: {ex.Message}");
            }
        }

        public void LogToMemory(string message)
            => _memoryLogs.Enqueue($"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}");

        public void Log(string message)
        {
            var snapshot = _logHandlers;
            snapshot?.Invoke(message);
        }

        public List<string> GetMemoryLogs() => new List<string>(_memoryLogs);
    }
}