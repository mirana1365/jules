using System;
using System.Collections.Generic;
using System.ServiceProcess;

namespace WinDoctor
{
    public class SystemScanner
    {
        public List<string> CheckWindowsServices()
        {
            var results = new List<string>();
            string[] servicesToCheck = { "wuauserv", "Spooler", "MpsSvc", "BITS" };

            // This code will only run on Windows
            if (OperatingSystem.IsWindows())
            {
                foreach (var serviceName in servicesToCheck)
                {
                    try
                    {
                        using (var sc = new ServiceController(serviceName))
                        {
                            results.Add($"سرویس '{sc.DisplayName}': {TranslateStatus(sc.Status)}");
                        }
                    }
                    catch (InvalidOperationException)
                    {
                        results.Add($"سرویس '{serviceName}' پیدا نشد.");
                    }
                    catch (Exception ex)
                    {
                        results.Add($"خطا در بررسی سرویس '{serviceName}': {ex.Message}");
                    }
                }
            }
            else
            {
                results.Add("بررسی سرویس‌ها فقط روی ویندوز امکان‌پذیر است.");
            }

            return results;
        }

        private string TranslateStatus(ServiceControllerStatus status)
        {
            return status switch
            {
                ServiceControllerStatus.Running => "در حال اجرا (Running)",
                ServiceControllerStatus.Stopped => "متوقف (Stopped)",
                ServiceControllerStatus.Paused => "متوقف موقت (Paused)",
                ServiceControllerStatus.StartPending => "در حال شروع (StartPending)",
                ServiceControllerStatus.StopPending => "در حال توقف (StopPending)",
                _ => status.ToString(),
            };
        }
    }
}
