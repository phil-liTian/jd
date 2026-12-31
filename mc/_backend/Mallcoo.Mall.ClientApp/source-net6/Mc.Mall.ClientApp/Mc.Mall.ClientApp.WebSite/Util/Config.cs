using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Mall.ClientApp.WebSite.Util
{
    public class MallSiteConfig
    {
        public string HeaderbgTag { get; set; }
    }
    public class Config
    {
        /// <summary>
        /// 本地配置文件缓存
        /// </summary>
        private static ConcurrentDictionary<long, string> configs = new ConcurrentDictionary<long, string>();

        private static MallSiteConfig GetConfig()
        {
            MallSiteConfig cfg = null;
            string customCfgStr = null;

            //2023-02-23注释，该文件不存在，访问直接404
            //本地定制配置
            //if (System.IO.File.Exists(System.Web.Hosting.HostingEnvironment.MapPath("http://res-t.mallcoo.net/nativeapp/custom-t/pa_25/TabHeaderConfig.json")))
            //{
            //    customCfgStr = System.IO.File.ReadAllText("http://res-t.mallcoo.net/nativeapp/custom-t/pa_25/TabHeaderConfig.json");
            //    configs.TryAdd(10196, customCfgStr);
            //}

            if (!string.IsNullOrWhiteSpace(customCfgStr))
            {
                cfg = Newtonsoft.Json.JsonConvert.DeserializeObject<MallSiteConfig>(customCfgStr);

                var type = cfg.GetType();
            }

            return cfg;
        }

        public static string HeaderbgTag
        {
            get
            {
                MallSiteConfig msc = GetConfig();
                return msc.HeaderbgTag;
            }
        }
    }
}