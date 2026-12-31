using Mc.HF.ContractModels;
using ShoppingMall.Task.OrderService;
using ShoppingMall.Task.OrderService.JDCPT;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace ShoppingMall.Task.Service.HostWeb.Controllers
{

    /// <summary>
    /// 京东开普勒相关
    /// </summary>
    [RoutePrefix("JDCPT")]
    public class JDCPTController : ApiController
    {
        /// <summary>
        /// 京东开普勒商品信息变更
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse> SkuChange()
        {
            var result = new JobResponse();
            await JDCPTProductSyncService.JCQ_SkuChange();
            //todo
            return result;
        }

        /// <summary>
        /// 同步开普勒商品到本地
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("SyncProduct")]
        [RedisLock(expireTime: 180)]
        public async Task<JobResponse> SyncProduct()
        {
            //开普勒商品暂停销售 2022-12-05
            var result = new JobResponse();
            try
            {
                await JDCPTProductSyncService.SyncProduct();
            }
            catch (Exception ex)
            {
                result.Code = -1;
                result.Message = ex.Message;
            }
            return result;
        }


        /// <summary>
        /// 京东开普勒售后单的退货地址补全任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("ReturnAddress")]
        [RedisLock(expireTime: 180)]
        public JobResponse<string> ReturnAddress()
        {
            return JDCPTReturnAddressService.GetInstance.ReturnAddress();
        }
    }
}
