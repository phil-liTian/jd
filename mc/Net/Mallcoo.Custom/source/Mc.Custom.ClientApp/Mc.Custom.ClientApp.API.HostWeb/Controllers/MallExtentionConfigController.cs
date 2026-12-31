using Mc.CacheEntity;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig;
using Mc.Custom.ClientApp.API.HostCore.Util;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;
using Mc.Custom.ClientApp.Service.ContractModel.UnionPay;
using Mc.Custom.Code;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class MallExtentionConfigController : BaseApiController
    {
        /// <summary>
        /// 测试
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        public object Test()
        {
            return "success";
        }

        /// <summary>
        /// 根据指定的key查询配置项
        /// </summary>
        /// <param name="MallID"></param>
        /// <param name="ConfigKey"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MallExtentionConfigResponse> GetMallExtentionConfig(MallExtentionConfigRequest request)
        {
            // 三级缓存处理：内存缓存 -> Redis缓存 -> 数据库
            string redisKey = MallExtentionConfig_CE.GetKey(request.MallID + "_" + request.ConfigKey);
            
            // 1. 优先从内存缓存获取
            var memoryModel = MemoryCacheManager.Get<MallExtentionConfig_CE>(redisKey);
            if (memoryModel == null)
            {
                // 2. 内存缓存未命中，从Redis缓存获取
                memoryModel = await RedisServiceClient.CacheInstance.GetAsync<MallExtentionConfig_CE>(redisKey);
                if (memoryModel != null)
                {
                    // Redis缓存命中，同时更新内存缓存
                    MemoryCacheManager.Set(redisKey, memoryModel, TimeSpan.FromMinutes(2)); // 内存缓存2分钟
                }
                else
                {
                    // 3. Redis缓存也未命中，查询数据库
                    var responseModel = await MallExtentionConfigService.GetMallExtentionConfig(request);
                    if (responseModel.Code != 1)
                    {
                        memoryModel = new MallExtentionConfig_CE
                        {
                            ID = "no_config_id",
                            MallID = request.MallID,
                            ConfigKey = request.ConfigKey
                        };
                    }
                    else
                    {
                        memoryModel = Mc.Util.ModelConverter.ConvertObject<MallExtentionConfigModel, MallExtentionConfig_CE>(responseModel.Data);
                    }
                    // 配置不存在，同时缓存到Redis和内存
                    RedisServiceClient.CacheInstance.Set<MallExtentionConfig_CE>(redisKey, memoryModel, TimeSpan.FromMinutes(3));
                    MemoryCacheManager.Set(redisKey, memoryModel, TimeSpan.FromMinutes(2)); // 内存缓存2分钟
                }
            }
            if(memoryModel == null || memoryModel.ID== "no_config_id")
            {
                return new MallExtentionConfigResponse { Code = 0, Message = "配置不存在" };
            }
            return new MallExtentionConfigResponse { Code = 1, Data = Mc.Util.ModelConverter.ConvertObject<MallExtentionConfig_CE, MallExtentionConfigModel>(memoryModel)};
        }

        /// <summary>
        /// 根据指定的key查询配置项
        /// </summary>
        /// <param name="MallID"></param>
        /// <param name="ConfigKey"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<string> GetExtentionConfig([FromUri] MallExtentionConfigRequest request)
        {
            // 缓存处理
            string redisKey = MallExtentionConfig_CE.GetKey(request.MallID + "_" + request.ConfigKey);
            var redisModel = await RedisServiceClient.CacheInstance.GetAsync<MallExtentionConfig_CE>(redisKey);
            if (redisModel == null)// 查数据库
            {
                var responseModel = await MallExtentionConfigService.GetMallExtentionConfig(request);
                if (responseModel.Code != 1)
                {
                    return null;
                }
                // 添加缓存
                RedisServiceClient.CacheInstance.Set<MallExtentionConfig_CE>(redisKey, Mc.Util.ModelConverter.ConvertObject<MallExtentionConfigModel, MallExtentionConfig_CE>(responseModel.Data), TimeSpan.FromMinutes(3));
                return responseModel.Data.ConfigValue;
            }
            return Mc.Util.ModelConverter.ConvertObject<MallExtentionConfig_CE, MallExtentionConfigModel>(redisModel).ConfigValue;
        }


        /// <summary>
        /// 根据商场ID批量查询配置项（缓存）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<List<MallExtentionConfigModel>>> GetMallExtConfigList(MallExtentionConfigRequest request)
        {
            string redisKey = MallExtentionConfig_CE.GetKey(request.MallID + "_All");
            var redisModel = await RedisServiceClient.CacheInstance.GetAsync<List<MallExtentionConfig_CE>>(redisKey);
            if (redisModel == null)// 查数据库
            {
                var responseList = await MallExtentionConfigService.GetMallExtConfigList(request);
                if (responseList.Code != 1)
                {
                    return new ResponseModel<List<MallExtentionConfigModel>>
                    {
                        Data = new List<MallExtentionConfigModel>()
                    };
                }
                // 添加缓存
                RedisServiceClient.CacheInstance.Set<List<MallExtentionConfig_CE>>(redisKey, Mc.Util.ModelConverter.ConvertObject<List<MallExtentionConfigModel>, List<MallExtentionConfig_CE>>(responseList.Data), TimeSpan.FromMinutes(3));
                return new ResponseModel<List<MallExtentionConfigModel>>
                {
                    Data = responseList.Data
                };
            }
            return new ResponseModel<List<MallExtentionConfigModel>>
            {
                Data = Mc.Util.ModelConverter.ConvertObject<List<MallExtentionConfig_CE>, List<MallExtentionConfigModel>>(redisModel)
            };
        }

        /// <summary>
        /// 根据商场批量查询配置项
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MallExtentionConfigListResponse> GetMallExtentionConfigList(MallExtentionConfigRequest request)
        {
            return await MallExtentionConfigService.GetMallExtentionConfigList(request);
        }


        /// <summary>
        /// 根据指定的key查询配置项
        /// </summary>
        /// <param name="ConfigKey"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MallExtentionConfigResponse> GetMallExtentionConfigByKey(MallExtentionConfigRequest request)
        {
            // 缓存处理
            string redisKey = MallExtentionConfig_CE.GetKey(request.ConfigKey);
            
            var redisModel = await RedisServiceClient.CacheInstance.GetAsync<MallExtentionConfig_CE>(redisKey);
            if (redisModel == null)// 查数据库
            {
                var responseModel = await MallExtentionConfigService.GetMallExtentionConfigByKey(request);
                if (responseModel.Code != 1)
                {
                    return responseModel;
                }
                // 添加缓存
                RedisServiceClient.CacheInstance.Set<MallExtentionConfig_CE>(redisKey, Mc.Util.ModelConverter.ConvertObject<MallExtentionConfigModel, MallExtentionConfig_CE>(responseModel.Data), TimeSpan.FromMinutes(3));
                return responseModel;
            }
            return new MallExtentionConfigResponse { Data = Mc.Util.ModelConverter.ConvertObject<MallExtentionConfig_CE, MallExtentionConfigModel>(redisModel) };
        }

        /// <summary>
        /// 新增配置项
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> AddMallExtentionConfig(AddMallExtentionConfigRequest request)
        {
            return await MallExtentionConfigService.AddMallExtentionConfig(request);
        }

        public async Task<bool> RemoveAllMallExtentionCache(MallExtentionConfigRequest request)
        {
            MemoryCacheManager.Trim();
            return true;
        }
    }
}
