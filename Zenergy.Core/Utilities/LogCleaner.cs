using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Zenergy.Core.Configuration;

namespace Zenergy.Core.Utilities
{
    public class LogCleaner
    {
        /// <summary>
        /// 清理指定目录下超过指定天数的日期文件夹（格式：yyyyMMdd）
        /// </summary>
        /// <param name="logRootPath">日志根目录，如 "Logs/"</param>
        /// <param name="expireDays">过期天数，如30表示删除30天前的文件夹</param>
        public static void CleanExpiredLogFolders()
        {
            if (AppSetting.LogOptions.IsCleanExpiredLogFolders==false)
            {
                return;
            }
            try
            {
                // 校验根目录是否存在
                if (!Directory.Exists(AppSetting.LogOptions.LogFilePath))
                {
                    Console.WriteLine($"日志根目录不存在：{AppSetting.LogOptions.LogFilePath}");
                    return;
                }

                // 获取当前时间往前推expireDays的日期
                DateTime expireDate = DateTime.Now.AddDays(-AppSetting.LogOptions.ExpirationDays);
                Console.WriteLine($"开始清理 {expireDate:yyyyMMdd} 及更早的日志文件夹...");

                // 遍历所有子文件夹（仅处理yyyyMMdd格式的文件夹）
                foreach (var folderPath in Directory.GetDirectories(AppSetting.LogOptions.LogFilePath))
                {
                    // 提取文件夹名称（如20260103）
                    string folderName = Path.GetFileName(folderPath);

                    // 验证文件夹名称是否为8位数字的日期格式
                    if (folderName.Length == 8 && long.TryParse(folderName, out _))
                    {
                        // 解析文件夹对应的日期
                        if (DateTime.TryParseExact(folderName, "yyyyMMdd",
                            System.Globalization.CultureInfo.InvariantCulture,
                            System.Globalization.DateTimeStyles.None, out DateTime folderDate))
                        {
                            // 如果文件夹日期早于过期日期，删除该文件夹（包含所有日志文件）
                            if (folderDate < expireDate)
                            {
                                // 强制删除文件夹（包含子文件/子目录）
                                Directory.Delete(folderPath, true);
                                Console.WriteLine($"已删除过期日志文件夹：{folderPath}");
                            }
                        }
                    }
                }

                Console.WriteLine("日志文件夹清理完成！");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"清理日志文件夹失败：{ex.Message}");
                // 可记录到log4net中
                // log4net.LogManager.GetLogger(typeof(LogCleaner)).Error("清理日志失败", ex);
            }
        }


    }
}
