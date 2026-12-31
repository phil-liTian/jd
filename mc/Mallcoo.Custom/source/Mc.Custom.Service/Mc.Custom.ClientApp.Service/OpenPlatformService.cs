using Mc.CacheEntity;
using Mc.Custom.Entity.MallcooOpenPlatform.Dev;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public static class OpenPlatformService
    {
        /// <summary>
        /// 开放平台配置
        /// </summary>
        public const string AppListConfigKey = "Custom_OpenPlatform_AppInfo";
        /// <summary>
        /// 默认取扩展配置的商场
        /// </summary>
        public const long DefaultExMallID = 10008;
        /// <summary>
        /// 小程序授权开卡的AppName
        /// </summary>
        public const string DefaultAppNameMiniProgramOpenUserMallCard = "小程序授权开卡";

        /// <summary>
        /// 获取扩展配置中的开放平台应用信息 存储格式为appid#publicKey#privateKey(#appName) ()代表可选内容
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async static Task<AppModel> GetExConfigAppInfo(long mallID, string configKey)
        {
            var configResult = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = mallID,
                ConfigKey = configKey
            });
            if (configResult.Code == 1)
            {
                if (configResult.Data != null)
                {
                    if (!string.IsNullOrWhiteSpace(configResult.Data.ConfigValue))
                    {
                        string[] _t = configResult.Data.ConfigValue.Split('#');
                        var app = new AppModel()
                        {
                            AppID = _t[0],
                            PublicKey = _t[1],
                            PrivateKey = _t[2]
                        };
                        if (_t.Length == 4)
                        {
                            app.AppName = _t[3];
                        }
                        return app;
                    }
                }
            }
            return null;
        }

        /// <summary>
        /// 获取开放平台应用列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async static Task<List<AppModel>> GetAppList(long mallID, long exMallID, string configKey, string appID = null, string publicKey = null, string privateKey = null)
        {
            string redisKey = OpenPlatformAppList_CE.GetKey(mallID + "");
            var redisModel = await RedisServiceClient.CacheInstance.GetAsync<OpenPlatformAppList_CE>(redisKey);
            if (redisModel == null)
            {
                AppModel configAppInfo;
                if (appID == null)
                {
                    // 查数据库
                    configAppInfo = await GetExConfigAppInfo(exMallID, configKey);
                }
                else
                {
                    configAppInfo = new AppModel()
                    {
                        AppID = appID,
                        PublicKey = publicKey,
                        PrivateKey = privateKey
                    };
                }
                if (configAppInfo != null)
                {
                    var openPlatformResult = await Mc.Custom.WeiXin.McOpenApi.GetInstance.GetAppList(mallID, configAppInfo.AppID, configAppInfo.PublicKey, configAppInfo.PrivateKey);
                    if (openPlatformResult.Code == 1)
                    {
                        if (openPlatformResult.Data != null && openPlatformResult.Data.Count > 0)
                        {
                            //默认缓存时间
                            var cacheEndTime = TimeSpan.FromMinutes(3);
                            var appList = openPlatformResult.Data.OrderByDescending(o => o.IsPerpetual).ThenBy(o => o.EndTime).ToList();
                            foreach (var app in openPlatformResult.Data)
                            {
                                if (!app.IsPerpetual)
                                {
                                    //判断生效时间
                                    var _startTime = DateTime.Parse(app.BeginTime);
                                    var _endTime = DateTime.Parse(app.EndTime);
                                    if (DateTime.Now > _endTime || DateTime.Now < _startTime)
                                    {
                                        //不在生效时间段
                                        return null;
                                    }
                                    //调整缓存时间
                                    if (DateTime.Now + cacheEndTime > _endTime)
                                    {
                                        cacheEndTime = _endTime - DateTime.Now;
                                    }
                                }
                            }

                            // 添加缓存
                            RedisServiceClient.CacheInstance.Set(redisKey, new OpenPlatformAppList_CE() { AppList = Mc.Util.ModelConverter.ConvertObject<List<AppModel>, List<OpenPlatformAppModel_CE>>(openPlatformResult.Data) }, cacheEndTime);
                            return openPlatformResult.Data;
                        }
                    }
                }
                return null;
            }
            return Mc.Util.ModelConverter.ConvertObject<List<OpenPlatformAppModel_CE>, List<AppModel>>(redisModel.AppList);
        }

        /// <summary>
        /// 获取开放平台应用信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="appName"></param>
        /// <returns></returns>
        public async static Task<AppModel> GetAppInfo(long mallID, string appName, string exConfigKey = AppListConfigKey, long exMallID = DefaultExMallID)
        {
            var appList = new List<AppModel>();
            if (appName == null)
            {
                return null;
            }
            else
            {
                appList = await GetAppList(mallID, exMallID, exConfigKey);
            }
            if (appList == null)
            {
                return null;
            }
            return appList.FirstOrDefault(o => o.MallID == mallID && o.AppName == appName);
        }
    }
}
