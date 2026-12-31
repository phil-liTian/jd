using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Invite.MQ.Service.Util
{
    public static class MallExConfig
    {
        //根据任务名取商场ID配置
        public static long[] GetMallIDsByJobName(string jobName)
        {
            var configValue = GetExConfig(10000, "Custom_MQ_" + jobName).Result;
            if (!string.IsNullOrWhiteSpace(configValue))
            {
                return configValue.Split(',').Select(o => long.Parse(o)).ToArray();
            }
            return new long[] { };
        }

        /// <summary>
        /// 获取商场扩展配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="exConfigKey"></param>
        /// <returns></returns>
        public static async Task<string> GetExConfig(long mallId, string exConfigKey)
        {
            Mc.Custom.Client.APIClient customAPIClient = null;
            try
            {
                customAPIClient = Mc.Custom.Client.APIClient.GetInstance;
            }
            catch (Exception e)
            {
                Mc.Custom.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(Config.CustomConfigService));
                customAPIClient = Mc.Custom.Client.APIClient.GetInstance;
            }
            try
            {
                var configRes = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
                {
                    MallID = mallId,
                    ConfigKey = exConfigKey
                });
                if (configRes.Code == 1)
                {
                    return configRes.Data.ConfigValue;
                }
            }
            catch (Exception ex)
            {
                Mc.Util.LocalLog.GetInstance.LogError($"获取配置出错，{exConfigKey}", ex);
                throw ex;
            }
            return "";
        }
    }
}
