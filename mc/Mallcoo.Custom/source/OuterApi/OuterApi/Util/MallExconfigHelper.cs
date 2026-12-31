using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace OuterApi.Util
{
    public class MallExconfigHelper
    {
        public class MallExconfigResult
        {
            public bool IsExist { get; set; }
            public string ConfigValue { get; set; }
        }
        public static async Task<Models.OpenAPI.OpenAPIAppConfig> GetMcOpenPlatformApp(long mallId, string configKey)
        {
            var configRes = await GetExConfig(mallId, configKey);
            if (configRes.IsExist)
            {
                var tempConfigs = configRes.ConfigValue.Split('#');
                if (tempConfigs.Length < 3)
                {
                    return null;
                }
                var openapiConfig = new Models.OpenAPI.OpenAPIAppConfig()
                {
                    AppID = tempConfigs[0],
                    PublicKey = tempConfigs[1],
                    PrivateKey = tempConfigs[2],
                };
                return openapiConfig;
            }
            return null;
        }

        public static async Task<MallExconfigResult> GetExConfig(long mallId, string configKey)
        {
            var res = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = mallId,
                ConfigKey = configKey,
            });
            if (res.Code != 1)
            {
                return new MallExconfigResult()
                {
                    IsExist = false,
                };
            }
            return new MallExconfigResult()
            {
                IsExist = true,
                ConfigValue = res.Data?.ConfigValue
            };
        }
    }
}