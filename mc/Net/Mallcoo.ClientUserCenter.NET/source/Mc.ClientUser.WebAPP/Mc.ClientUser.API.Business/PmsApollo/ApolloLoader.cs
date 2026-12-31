using Com.Ctrip.Framework.Apollo;
using Com.Ctrip.Framework.Apollo.Core.Dto;
using Com.Ctrip.Framework.Apollo.Internals;
using Mallcoo.Liteapp.Intercept.Filter.Apollo;
using Mallcoo.PMS.Contract.Response;
using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.Liteapp.Intercept.Filter
{
    /// <summary>
    /// 拦截管理
    /// </summary>
    public class ApolloLoader
    {

        internal static ApolloManager apolloManager;

        /// <summary>
        /// 风险拦截管理初始化
        /// </summary>
        public static void Init()
        {
            NameValueCollection apolloSettingNv = new NameValueCollection(3);
            apolloSettingNv.Add("Apollo.AppId", System.Configuration.ConfigurationManager.AppSettings["PMS.Apollo.AppId"]);
            apolloSettingNv.Add("Apollo.Env", System.Configuration.ConfigurationManager.AppSettings["PMS.Apollo.Env"]);
            apolloSettingNv.Add("Apollo.MetaServer", System.Configuration.ConfigurationManager.AppSettings["PMS.Apollo.MetaServer"]);

            Com.Ctrip.Framework.Apollo.Util.ConfigUtil.AppSettings = apolloSettingNv;
            apolloManager = new ApolloManager(ApolloConfigurationManager.Manager);
        }

        /// <summary>
        /// 获取默认的apollo配置
        /// </summary>
        /// <returns></returns>
        public static async Task<ApolloAppConfig> GetDefaultConfig()
        {
            return await apolloManager.GetAsync("APP.pms.recognize").ConfigureAwait(false);
        }

        public static async Task<ResultVO<object>> CheckAsync(long mallId,string productCode)
        {
            ResultVO<object> result = new ResultVO<object>()
            {
                Code = PMS.Code.CodeEnum.Error
            };
            //1. 获取apollo上配置的规则
            ApolloAppConfig apolloConfig = await GetDefaultConfig().ConfigureAwait(false);
           
            //配置不存在
            if (apolloConfig.ProjectConfigDic == null || apolloConfig.ProjectConfigDic.Count == 0)
            {
                result.Code = PMS.Code.CodeEnum.Error;
                return result;
            }

            //不包含该商场的key
            string key = "mall_" + productCode + "_" + mallId;
            if (apolloConfig.ProjectConfigDic.ContainsKey(key) == false)
            {
                result.Code = PMS.Code.CodeEnum.Error;
                return result;
            }

            //正常来说只有0和1，1表示存在， 0表示失败
            string value= apolloConfig.ProjectConfigDic[key];
            if (value.Equals("1"))
            {
                result.Code = PMS.Code.CodeEnum.Success;
                result.Data = new BizResult<object>() { BizCode = PMS.Code.CodeEnum.Success };
                return result;
            }


            return result;

        }
    }
}
