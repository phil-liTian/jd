using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using Mc.CacheEntity;
using Mc.Custom.Util;
using System.Threading.Tasks;
using Mc.Custom.ClientApp.Repository.Lease;
using Mc.Custom.ClientApp.Repository;
using Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig;
using Mc.Custom.Entity;
using Mc.Custom.ClientApp.Service.ContractModel;
using System.Linq;

namespace Mc.Custom.API.Service
{
    public class MallExtentionConfigService
    {
        private static MallExtentionConfigRepo mallExtentionConfigRepo => ServiceContainer.Resolve<MallExtentionConfigRepo>();


        /// <summary>
        /// 根据商场ID和key查询
        /// MallIDAndKey
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MallExtentionConfigResponse> GetMallExtentionConfig(MallExtentionConfigRequest request)
        {
            var configModel = await mallExtentionConfigRepo.GetConfigByMallIDAndKey(request.MallID, request.ConfigKey);
            if (configModel == null)
            {
                return new MallExtentionConfigResponse { Code = 0, Message = "配置不存在" };
            }
            return new MallExtentionConfigResponse { Data = Mc.Util.ModelConverter.ConvertObject<MallExtentionConfig, MallExtentionConfigModel>(configModel) };
        }

        /// <summary>
        /// 根据商场ID和key查询 缓存30分钟
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MallExtentionConfigResponse> GetMallExtentionConfigHasCache(MallExtentionConfigRequest request)
        {
            var responseModel = await mallExtentionConfigRepo.GetConfigByMallIDAndKey(request.MallID, request.ConfigKey);
            if (responseModel == null)
            {
                return new MallExtentionConfigResponse { Code = 0, Message = "配置不存在" };
            }
            return new MallExtentionConfigResponse { Data = Mc.Util.ModelConverter.ConvertObject<MallExtentionConfig, MallExtentionConfigModel>(responseModel) };
        }


        /// <summary>
        /// 根据商场ID和key查询（缓存）,数据库不存在缓存值为-999
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MallExtentionConfigResponse> GetMallExtentionConfigHasDefaultCache(MallExtentionConfigRequest request, int expireMins = 5)
        {
           
                var responseModel = await mallExtentionConfigRepo.GetConfigByMallIDAndKey(request.MallID, request.ConfigKey);
                if (responseModel == null)
                {
                    responseModel = new MallExtentionConfig
                    {
                        ConfigKey = request.ConfigKey,
                        MallID = request.MallID,
                        ConfigValue = "-999"
                    };
                }
            if (responseModel == null || responseModel.ConfigValue == "-999")
            {
                return new MallExtentionConfigResponse { Code = 0, Message = "配置不存在" };
            }

            return new MallExtentionConfigResponse { Data = Mc.Util.ModelConverter.ConvertObject<MallExtentionConfig, MallExtentionConfigModel>(responseModel) };
        }


        /// <summary>
        /// 根据key查询
        /// Only Key
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MallExtentionConfigResponse> GetMallExtentionConfigByKey(MallExtentionConfigRequest request)
        {
            var configModel = await mallExtentionConfigRepo.GetConfigByKey(request.ConfigKey);
            if (configModel == null)
            {
                return new MallExtentionConfigResponse { Code = 0, Message = "配置不存在" };
            }
            return new MallExtentionConfigResponse { Data = Mc.Util.ModelConverter.ConvertObject<MallExtentionConfig, MallExtentionConfigModel>(configModel) };
        }

        /// <summary>
        /// 根据商场ID查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MallExtentionConfigListResponse> GetMallExtentionConfigList(MallExtentionConfigRequest request)
        {
            var configModelList = await mallExtentionConfigRepo.GetListByMallID(request.MallID);
            if (configModelList == null && configModelList.Count > 0)
            {
                return new MallExtentionConfigListResponse { Code = 0, Message = "配置不存在" };
            }
            return new MallExtentionConfigListResponse { Data = Mc.Util.ModelConverter.ConvertObject<List<MallExtentionConfig>, List<MallExtentionConfigModelDetail>>(configModelList) };
        }

        /// <summary>
        /// 根据mallid查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<List<MallExtentionConfigModel>>> GetMallExtConfigList(MallExtentionConfigRequest request)
        {
            var configModelList = await mallExtentionConfigRepo.GetListByMallID(request.MallID);
            if (configModelList == null)
            {
                return new ResponseModel<List<MallExtentionConfigModel>> { Code = 0, Message = "配置不存在" };
            }
            return new ResponseModel<List<MallExtentionConfigModel>> { Data = Mc.Util.ModelConverter.ConvertObject<List<MallExtentionConfig>, List<MallExtentionConfigModel>>(configModelList) };
        }

        /// <summary>
        /// 查询对应商场下的Key，若不存在则取全局任意一个
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<MallExtentionConfigModel>> GetSpecialMallExtConfig(MallExtentionConfigRequest request)
        {
            var configModelList = await mallExtentionConfigRepo.GetConfigListByKey(request.ConfigKey);
            if (configModelList == null)
            {
                return new ResponseModel<MallExtentionConfigModel> { Code = 0, Message = "配置不存在" };
            }
            var specialCnf = configModelList.FirstOrDefault(e => e.MallID == request.MallID);
            if (specialCnf == null)
            {
                specialCnf = configModelList.FirstOrDefault();
            }
            return new ResponseModel<MallExtentionConfigModel> { Data = Mc.Util.ModelConverter.ConvertObject<MallExtentionConfig, MallExtentionConfigModel>(specialCnf) };
        }

        /// <summary>
        /// 获取扩展配置的开放平台应用 appid#publicKey#privateKey
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<Tuple<bool, AppSetting>> GetMallExtentionConfigMcOpen10AppSetting(MallExtentionConfigRequest request)
        {
            var config = await GetMallExtentionConfig(request);
            if (config.Code == 1)
            {
                string configValue = config.Data.ConfigValue;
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

        /// <summary>
        /// 获取配置值
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<Tuple<bool, T>> GetMallExtentionConfigValue<T>(MallExtentionConfigRequest request)
        {
            try
            {
                var configRes = await GetMallExtentionConfig(request);
                if (configRes.Code == 1)
                {
                    var type = typeof(T);
                    if (type.Name.Equals("String"))
                    {
                        return new Tuple<bool, T>(true, (T)(object)configRes.Data.ConfigValue);
                    }
                    switch (type.BaseType.Name)
                    {
                        case "Object":
                        case "Array":
                            T t = Newtonsoft.Json.JsonConvert.DeserializeObject<T>(configRes.Data.ConfigValue);
                            return new Tuple<bool, T>(true, t);
                        case "ValueType":
                            var _t = Convert.ChangeType(configRes.Data.ConfigValue, type);
                            if (_t != null)
                            {
                                return new Tuple<bool, T>(true, (T)_t);
                            }
                            break;
                    }
                }
                return new Tuple<bool, T>(false, default(T));
            }
            catch
            {
                return new Tuple<bool, T>(false, default(T));
            }
        }

        public static async Task<ResponseModel> AddMallExtentionConfig(AddMallExtentionConfigRequest request)
        {
            if (request.OpetorID <= 0)
            {
                return new ResponseModel { Code = 0, Message = "参数不合法" };
            }
            var config = await mallExtentionConfigRepo.Repository().GetAsync(e => e.MallID == request.MallID && e.ConfigKey == request.ConfigKey && e.Status == Mall.Enum.Status.Normal);
            if (config == null)
            {
                var _mall = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new Mall.Service.ContractModel.GetMallInfoRequest
                {
                    MallID = request.MallID
                });
                config = new MallExtentionConfig
                {
                    ConfigKey = request.ConfigKey,
                    MallID = request.MallID,
                    ConfigValue = request.ConfigValue,
                    CreateTime = DateTime.Now,
                    Creator = request.Opertor,
                    CreatorID = request.OpetorID,
                    Description = request.Description,
                    Status = Mall.Enum.Status.Normal,
                    UpdateTime = DateTime.Now,
                    Updator = request.Opertor,
                    UpdatorID = request.OpetorID,
                    MallName = _mall.Data?.MallName
                };

            }
            else
            {
                config.ConfigKey = request.ConfigKey;
                config.ConfigValue = request.ConfigValue;
                config.Description = request.Description;
                config.UpdateTime = DateTime.Now;
                config.Updator = request.Opertor;
                config.UpdatorID = request.OpetorID;
            }
            await mallExtentionConfigRepo.Repository().FindOneAndUpdateAsync(e => e.MallID == request.MallID && e.ConfigKey == request.ConfigKey, config, isUpsert: true);
            return new ResponseModel();
        }

        public static async Task<List<MallExtentionConfig>> AllMallExtention(MallExtentionConfigRequest request)
        {
            if (request == null)
            {
                request = new MallExtentionConfigRequest();
            }
            Expression<Func<MallExtentionConfig, bool>> filterExp = x => x.Status == Mall.Enum.Status.Normal;
            if (request.MallID > 0)
            {
                filterExp = filterExp.And(x => x.MallID == request.MallID);
            }
            if (!string.IsNullOrEmpty(request.ConfigKey))
            {
                filterExp = filterExp.And(x => x.ConfigKey == request.ConfigKey);
            }
            return await mallExtentionConfigRepo.Repository().GetListAsync(filterExp);
        }

    }
}
