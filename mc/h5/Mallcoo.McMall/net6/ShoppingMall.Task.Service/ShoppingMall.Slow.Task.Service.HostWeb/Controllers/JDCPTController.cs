using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.Slow.Task.Service.HostWeb.Filter;
using ShoppingMall.Task.OrderService;

namespace ShoppingMall.Slow.Task.Service.HostWeb.Controllers
{
    /// <summary>
    /// 京东开普勒相关
    /// </summary>
    [Route("JDCPT")]
    public class JDCPTController : BaseController
    {
        /// <summary>
        /// 京东开普勒商品信息变更
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("SkuChange")]
        [RedisLock(expireTime: 180)]
        public async Task<JobResponse> SkuChange()
        {
            var result = new JobResponse();
            try
            {
                await JDCPTProductSyncService.GetInstance.JCQ_SkuChange();
            }
            catch (Exception ex)
            {
                result.Code = -1;
                result.Message = ex.Message;
            }

            return result;
        }


        /// <summary>
        /// 同步开普勒商品到本地
        /// </summary>
        /// <returns></returns>
        [HttpPost("SyncProduct")]
        [RedisLock(expireTime: 180)]
        public async Task<JobResponse> SyncProduct()
        {
            var result = new JobResponse();
            try
            {
                await JDCPTProductSyncService.GetInstance.SyncProduct();
            }
            catch (Exception ex)
            {
                result.Code = -1;
                result.Message = ex.Message;
            }
            return result;
        }

    }
}
