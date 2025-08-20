using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Common
{
    public static class Logger
    {
        private static readonly string LogFilePath = "D:\\ErrorLog.txt"; // 修改为合适的文件路径

        private static bool ToFile = false;

        public static void log(Exception ex, string className="")
        {
            // 确保日志文件路径存在
            var directory = Path.GetDirectoryName(LogFilePath);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            // 构建日志消息
            string message = $"Time: {DateTime.Now}\n" +
                             $"Class Name: {className}\n" +
                             $"Message: {ex.Message}\n" +
                             $"StackTrace: {ex.StackTrace}\n" +
                             "---------------------------------------------\n";
            if(ToFile)
            {
                // 向文件写入日志消息
                File.AppendAllText(LogFilePath, message);
            }
            else
            {
                Console.WriteLine(message);
            }
           
        }
        public static void log(string message)
        {
            message += "\n---------------------------------------------\n";
            // 确保日志文件路径存在
            var directory = Path.GetDirectoryName(LogFilePath);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
            if (ToFile)
            {
                // 向文件写入日志消息
                File.AppendAllText(LogFilePath, message);
            }
            else
            {
                Console.WriteLine(message);
            }

        }
    }
}
