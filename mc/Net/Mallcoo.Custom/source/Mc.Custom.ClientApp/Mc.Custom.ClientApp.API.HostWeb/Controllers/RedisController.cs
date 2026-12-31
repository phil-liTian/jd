using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 缓存操作
    /// </summary>
    public class RedisController : BaseApiController
    {
        /// <summary>
        /// 设置缓存
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<bool>> SetRedisData(RedisRequest request)
        {
            var result = await RedisServiceClient.CacheInstance.SetAsync<string>(request.Key, request.Value, TimeSpan.FromMinutes(request.Minutes));
            return new ResponseModel<bool> {
                Data = result
            };
        }


        /// <summary>
        /// 读取缓存
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<string>> GetRedisData(RedisRequest request)
        {
            var redisModel = await RedisServiceClient.CacheInstance.GetAsync<string>(request.Key);
            return new ResponseModel<string>
            {
                Data = redisModel ?? ""
            };
        }

        /// <summary>
        /// 清除缓存
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<bool>> RemoveRedisData(RedisRequest request)
        {
            var flag = await RedisServiceClient.CacheInstance.RemoveAsync(request.Key);
            return new ResponseModel<bool>
            {
                Data = flag
            };
        }
    }
}
