using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig;
using System.Web.Http;
using Mc.Custom.ClientApp.Service;
using Mc.CacheEntity;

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
            // 缓存处理
            string redisKey = MallExtentionConfig_CE.GetKey(request.MallID + "_" + request.ConfigKey);
            var redisModel = await RedisServiceClient.CacheInstance.GetAsync<MallExtentionConfig_CE>(redisKey);
            if (redisModel == null)// 查数据库
            {
                var responseModel = await MallExtentionConfigService.GetMallExtentionConfig(request);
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
        /// 根据指定的key查询配置项
        /// </summary>
        /// <param name="MallID"></param>
        /// <param name="ConfigKey"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<string> GetExtentionConfig([FromUri]MallExtentionConfigRequest request)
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
    }
}
