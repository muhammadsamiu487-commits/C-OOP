using System;
using System.IO;

namespace ConsoleApp6_Desktop.Common
{
    public static class Logger
    {
        private static readonly string _logFile = "log.txt";

        /// <summary>
        /// Appends a timestamp, message, and current stack trace to log.txt.
        /// </summary>
        public static void Log(string message)
        {
            WriteEntry(message, Environment.StackTrace);
        }

        /// <summary>
        /// Appends a timestamp, exception message, and stack trace to log.txt.
        /// </summary>
        public static void Log(Exception ex)
        {
            WriteEntry(ex.Message, ex.StackTrace ?? Environment.StackTrace);
        }

        private static void WriteEntry(string message, string stackTrace)
        {
            using (StreamWriter writer = new StreamWriter(_logFile, true))
            {
                writer.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}");
                writer.WriteLine(stackTrace);
                writer.WriteLine(new string('-', 50));
            }
        }
    }
}
