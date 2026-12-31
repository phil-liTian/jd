using System.Collections.Specialized;
using System.Configuration;
using System.Reflection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Repository;

namespace Mc.ClientUser.Service.Tests.Sms
{
    /// <summary>
    /// 将独立 appsettings*.json 灌入 ConfigurationManager.AppSettings（仅测试项目）。
    /// </summary>
    internal static class SmsQuotaTestConfig
    {
        private static readonly object Gate = new object();
        private static bool repoReady;

        public static void Load(string appsettingsFileName)
        {
            lock (Gate)
            {
                var path = Path.Combine(AppContext.BaseDirectory, appsettingsFileName);
                if (!File.Exists(path))
                {
                    throw new FileNotFoundException("SmsQuota 测试配置不存在: " + path);
                }

                var config = new ConfigurationBuilder()
                    .AddJsonFile(path, optional: false, reloadOnChange: false)
                    .Build();

                EnsureAppSettingsWritable();
                foreach (var kv in config.AsEnumerable())
                {
                    if (kv.Value == null)
                    {
                        continue;
                    }

                    if (config.GetSection(kv.Key).GetChildren().Any())
                    {
                        continue;
                    }

                    SetAppSetting(kv.Key, kv.Value);
                }

                EnsureRepositoryContainer();
            }
        }

        public static void EnsureRepositoryContainer()
        {
            if (repoReady)
            {
                return;
            }

            new ServiceCollection().AddRepositoryContainer();
            repoReady = true;
        }

        private static void SetAppSetting(string key, string value)
        {
            if (System.Configuration.ConfigurationManager.AppSettings[key] == null)
            {
                System.Configuration.ConfigurationManager.AppSettings.Add(key, value);
            }
            else
            {
                System.Configuration.ConfigurationManager.AppSettings.Set(key, value);
            }
        }

        private static void EnsureAppSettingsWritable()
        {
            var settings = System.Configuration.ConfigurationManager.AppSettings;
            var readOnly = typeof(NameValueCollection).GetField("_readOnly", BindingFlags.Instance | BindingFlags.NonPublic);
            readOnly?.SetValue(settings, false);
        }
    }
}
