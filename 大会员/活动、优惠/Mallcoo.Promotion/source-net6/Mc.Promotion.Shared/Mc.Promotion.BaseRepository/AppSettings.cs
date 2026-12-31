using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.BaseRepository
{
    /// <summary>
    /// appsettings.json操作类
    /// </summary>
    public class AppSettings
    {
        static IConfiguration Configuration { get; set; }

        public AppSettings(IConfiguration configuration)
        {
            Configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", false, true)
                .Build();
        }


        //DBConfig
        public static DBSetting DBConfig => Configuration.GetSection(nameof(DBSetting)).Get<DBSetting>();


        /// <summary>
        /// 封装要操作的字符
        /// </summary>
        /// <param name="sections">节点配置</param>
        /// <returns></returns>
        public static string Key(params string[] keyArr)
        {
            try
            {
                if (keyArr.Any())
                {
                    return Configuration[string.Join(":", keyArr)];
                }
            }
            catch (Exception) { }

            return "";
        }

        /// <summary>
        /// 封装要操作的字符
        /// </summary>
        /// <param name="keyPoint">节点配置 key.key</param>
        /// <returns></returns>
        public static string Key(string keyPoint)
        {
            try
            {
                var keyArr = keyPoint.Split(".");

                if (keyArr.Any())
                {
                    return Configuration[string.Join(":", keyArr)];
                }
            }
            catch (Exception) { }

            return "";
        }



    }
}
