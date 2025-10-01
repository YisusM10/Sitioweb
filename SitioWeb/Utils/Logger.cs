using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SitioWeb.Utils
{
    public static class Logger
    {
        private static readonly string logPath = Path.Combine("Website", "log.txt");
        public static void Info(string message) => Write("INFO", message);
        public static void Error(string message) => Write("ERROR", message);
        private static void Write(string level, string message)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(logPath) ?? "");
                File.AppendAllText(logPath, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [{level}] {message}{Environment.NewLine}");
            }
            catch { }
        }
    }
}
