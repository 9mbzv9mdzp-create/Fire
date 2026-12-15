using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using JshRCSWebApi.Infrastructure.Domain.DTO;
using Newtonsoft.Json;

namespace JshRCSWebApi.ServiceImpl
{
    public class ApiCallLogger
    {
        private const string LogRootDirectory = @"D:\RcsApiLogs";
        public static void LogApiCall(string apiName, object parameters, string result)
        {
            try
            {
                string yearFolder = Path.Combine(LogRootDirectory, $"{DateTime.Now:yyyy}");
                string monthFolder = Path.Combine(yearFolder, $"{DateTime.Now:MM}");
                string dateFolder = Path.Combine(monthFolder, $"{DateTime.Now:dd}");
                CreateFolders(yearFolder, monthFolder, dateFolder);
                string logFileName = $"{DateTime.Now:yyyy-MM-dd}{apiName}.csv";
                string logFilePath = Path.Combine(dateFolder, logFileName);
                string header = "接口名称,参数详情,调用结果,调用时间\n";
                bool writeHeader = true;
                if (File.Exists(logFilePath))
                {
                    writeHeader = false;
                }
                string parametersJson = "";
                if (parameters != null)
                {
                    try
                    {
                        parametersJson = JsonConvert.SerializeObject(parameters);
                        parametersJson = parametersJson.Replace("\"", "\"\"").Replace("\n", "\\n").Replace("\r", "\\r");
                    }
                    catch (Exception serEx)
                    {
                        parametersJson = $"参数序列化失败，异常信息: {serEx.Message}";
                    }
                }
                string logContent = $"{apiName},\"{parametersJson}\",{result},{DateTime.Now:yyyy-MM-dd HH:mm:ss:fff}\n";
                using (StreamWriter writer = new StreamWriter(logFilePath, true, Encoding.UTF8))
                {
                    if (writeHeader)
                    {
                        writer.Write(header);
                    }
                    writer.Write(logContent);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"记录接口调用日志时出现异常: {ex.Message}");
            }
        }

        private static void CreateFolders(params string[] folderPaths)
        {
            foreach (var folderPath in folderPaths)
            {
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }
            }
        }
    }
}