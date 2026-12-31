using Com.Ctrip.Framework.Apollo;
using Mallcoo.Liteapp.Intercept.Filter.Model;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.Liteapp.Intercept.Filter.Apollo
{
    /// <summary>
    /// apollo扩展
    /// </summary>
    public static class ApolloAppConfigExtensions
    {
        ///销控-AI小票审核系统应用编号
        static string aiReceiptVerifySystemNo = System.Configuration.ConfigurationManager.AppSettings["PMS_AIReceiptVerifySystemNo"];

        ///销控-全托管小票审核服务应用编号
        static string trusteeshipReceiptVerifyNo = System.Configuration.ConfigurationManager.AppSettings["PMS_TrusteeshipReceiptVerifyNo"];


        /// <summary>
        /// 转换为配置对象
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        internal static ApolloAppConfig ToApolloAppConfig(this IConfig config)
        {
            var appConfig = new ApolloAppConfig
            {
                ProjectConfigDic = new ConcurrentDictionary<string, string>()
            };

            try
            {
                var propertyNames = config.GetPropertyNames().Distinct();
                foreach (var propertyName in propertyNames)
                {
                    config.TryGetProperty(propertyName, out string value);

                    if(propertyName.StartsWith("mall_"+ aiReceiptVerifySystemNo + "_") || propertyName.StartsWith("mall_" + trusteeshipReceiptVerifyNo + "_"))
                    {
                        appConfig.ProjectConfigDic.TryAdd(propertyName, value);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("ApolloAppConfigExtensions.ToApolloAppConfig报错：" + ex.ToString());
            }

            return appConfig;
        }
    }
}
