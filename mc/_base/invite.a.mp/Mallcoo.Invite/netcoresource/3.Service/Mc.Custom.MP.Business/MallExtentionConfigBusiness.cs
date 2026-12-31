using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mc.Custom.Entity.MallExtentionConfig;
using Mc.Custom.MP.Repository;
using Mc.Custom.Util;

namespace Mc.Custom.MP.Business
{
    /// <summary>
    /// 商场扩展信息配置
    /// </summary>
    public class MallExtentionConfigBusiness
    {
        private static MallExtentionConfigRepository mallExtentionConfigRepo = ServiceContainer.Resolve<MallExtentionConfigRepository>();

        /// <summary>
        /// 获取商场扩展信息配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="keyWorld"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        public static async Task<Tuple<List<MallExtentionConfig>, long>> GetList(long? mallID, string keyWorld, int pageSize = 10, int pageIndex = 1)
        {
            return await mallExtentionConfigRepo.GetList(mallID, keyWorld, pageSize, pageIndex);
        }

        /// <summary>
        /// 根据商场获取商场扩展信息配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public static async Task<List<MallExtentionConfig>> GetListByMallID(long mallID)
        {
            return await mallExtentionConfigRepo.GetListByMallID(mallID);
        }

        /// <summary>
        /// 根据ID查询
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static async Task<MallExtentionConfig> GetMallExtentionConfig(string id)
        {
            return await mallExtentionConfigRepo.GetConfigByID(id);
        }

        /// <summary>
        /// 根据ID删除
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static async Task RmoveConfig(MallExtentionConfig model)
        {
            await mallExtentionConfigRepo.RmoveConfig(model);
        }

        /// <summary>
        /// 根据Key和MallID删除
        /// </summary>
        /// <param name="key"></param>
        /// <param name="mallID"></param>
        /// <param name="updatorId"></param>
        /// <param name="updatorName"></param>
        /// <returns></returns>
        public static async Task RemoveConfig(string key, long mallID, long updatorId, string updatorName)
        {
            await mallExtentionConfigRepo.RmoveConfig(key, mallID, updatorId, updatorName);
        }

        /// <summary>
        /// 创建配置信息
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public static async Task AddConfig(MallExtentionConfig model)
        {
            await mallExtentionConfigRepo.Repository().InsertAsync(model);
        }

        /// <summary>
        /// 更新配置信息
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public static async Task UpdateConfig(MallExtentionConfig model, bool isUpdateDescription = true, bool isUpdateValueType = false)
        {
            await mallExtentionConfigRepo.UpdateConfig(model, isUpdateDescription, isUpdateValueType);
        }

        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public static async Task RemoveConfigList(long mallID, long updatorId, string updatorName, List<string> ids)
        {
            if (ids.Count > 0)
            {
                await mallExtentionConfigRepo.RemoveConfigList(mallID, updatorId, updatorName, ids);
            }
        }

        /// <summary>
        /// 校验可以是否已存在
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="keys"></param>
        /// <returns></returns>
        public static async Task<bool> IsExistConfigKey(long mallID, List<string> keys)
        {
            return await mallExtentionConfigRepo.IsExistConfigKey(mallID, keys);
        }

        /// <summary>
        /// 根据key查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MallExtentionConfig> GetMallExtentionConfig(long mallID, string configKey)
        {
            var configModel = await mallExtentionConfigRepo.GetConfigByMallIDAndKey(mallID, configKey);
            if (configModel == null)
            {
                return null;
            }
            return configModel;
        }

        //public static async Task<MallExtentionConfig> GetMallExtentionConfigAsync(long mallID, string configKey)
        //{

        //}
        /// <summary>
        /// 根据key获取扩展信息配置列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public static async Task<List<MallExtentionConfig>> GetListByKey(string key, List<string> excludeIDs = null)
        {
            return await mallExtentionConfigRepo.GetListByKey(key, excludeIDs);
        }

        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="key"></param>
        /// <param name="updatorId"></param>
        /// <param name="updatorName"></param>
        /// <param name="mallids"></param>
        /// <returns></returns>
        public static async Task RemoveConfigListbyKey(string key, long updatorId, string updatorName, List<long> mallids)
        {
            if (mallids.Count > 0)
            {

                await mallExtentionConfigRepo.RemoveConfigListbyKey(key, updatorId, updatorName, mallids);
            }
        }
        /// <summary>
        /// 校验key是否已存在
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="keys"></param>
        /// <returns></returns>
        public static async Task<bool> IsExistConfigKeyBykey(string key, List<long> mallids)
        {
            return await mallExtentionConfigRepo.IsExistConfigKeyBykey(key, mallids);
        }

        public static async Task<Tuple<bool, string>> CloneConfig(long mallID, List<string> keys, List<long> mallIDs, string creator, long creatorID)
        {
            var mallExtentions = await mallExtentionConfigRepo.GetListByMallIDAndKey(mallID, keys);
            if (mallExtentions == null || !mallExtentions.Any())
            {
                return new Tuple<bool, string>(false, $"【{mallID}】无对应配置");
            }
            var malls = Mc.Mall.Client.APIClient.GetInstance.GetMallList(new Mall.Service.ContractModel.GetMallListRequest()
            {
                MallIDList = mallIDs,
                PageIndex = 1,
                PageSize = mallIDs.Count
            });
            foreach (var item in mallIDs)
            {
                try
                {
                    var exts = mallExtentions.Select(s => new MallExtentionConfig()
                    {
                        ConfigKey = s.ConfigKey,
                        ConfigValue = s.ConfigValue,
                        CreateTime = DateTime.Now,
                        Creator = creator,
                        CreatorID = creatorID,
                        Description = s.Description,
                        ValueType = s.ValueType,
                        MallID = item,
                        MallName = malls.Data?.FirstOrDefault(f => f.MallID == item)?.MallName,
                        Status = Mall.Enum.Status.Normal,
                        UpdateTime = DateTime.Now,
                        Updator = creator,
                        UpdatorID = creatorID
                    }).ToList();
                    await mallExtentionConfigRepo.InserExtentionConfigtList(exts);
                }
                catch (Exception ex)
                {
                    break;
                }

            }
            return new Tuple<bool, string>(true, "");
        }


        /// <summary>
        /// 获取扩展配置的开放平台应用 appid#publicKey#privateKey#DevId(可选)
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="configKey"></param>
        /// <returns></returns>
        public static async Task<Tuple<bool, AppSetting>> GetMallExtentionConfigMcOpen10AppSetting(long mallID, string configKey)
        {
            var config = await GetMallExtentionConfig(mallID, configKey);
            if (config != null)
            {
                string configValue = config.ConfigValue;
                if (!string.IsNullOrWhiteSpace(configValue))
                {
                    var appSettings = configValue.Split('#');
                    if (appSettings.Length >= 3)
                    {
                        var res = new AppSetting()
                        {
                            AppId = appSettings[0],
                            PublicKey = appSettings[1],
                            PrivateKey = appSettings[2],
                        };
                        if (appSettings.Length > 3)
                        {
                            res.DevId = appSettings[3].ToLong();
                        }
                        return new Tuple<bool, AppSetting>(true, res);
                    }
                }
            }
            return new Tuple<bool, AppSetting>(false, null);
        }

    }


    /// <summary>
    /// 开放平台应用配置
    /// </summary>
    public class AppSetting
    {
        public string AppId { get; set; }
        public string PublicKey { get; set; }
        public string PrivateKey { get; set; }
        public long DevId { get; set; }
    }
}
