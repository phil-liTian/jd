using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace Mc.CatCoupon.API.Business
{
    /// <summary>
    /// 配置获取方法
    /// </summary>
    public class CatCouponCacheConfig
    {
        /// <summary>
        /// 缓存在当前应用程序池的内容中
        /// </summary>
        private static Dictionary<string, string> dict = new Dictionary<string, string>();
        private static object @object = new object();

        /// <summary>
        /// 获取小程序的配置参数
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public static string Get(string key)
        {
            if (!dict.ContainsKey(key))
            {
                lock (@object)
                {
                    if (!dict.ContainsKey(key))
                    {
                        dict.Add(key, ConfigurationManager.AppSettings[key]);
                    }
                }
            }
            return dict[key];
        }
    }
}
