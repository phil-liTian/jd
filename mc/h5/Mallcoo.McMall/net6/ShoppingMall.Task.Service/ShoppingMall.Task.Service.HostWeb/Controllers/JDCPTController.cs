using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.Task.OrderService;
using ShoppingMall.Task.OrderService.JDCPT;
using ShoppingMall.Task.Service.HostWeb.Filter;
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
    [Route("JDCPT")]
    public class JDCPTController : ControllerBase
    {
        ///// <summary>
        ///// 京东开普勒商品信息变更
        ///// </summary>
        ///// <returns></returns>
        //[HttpPost]
        //[Route("SkuChange")]
        //public async Task<JobResponse> SkuChange()
        //{
        //    var result = new JobResponse();
        //    try
        //    {
        //        await JDCPTProductSyncService.GetInstance.JCQ_SkuChange();
        //    }
        //    catch (Exception ex)
        //    {
        //        result.Code = -1;
        //        result.Message = ex.Message;
        //    }

        //    return result;
        //}

        ///// <summary>
        ///// 同步开普勒商品到本地
        ///// </summary>
        ///// <returns></returns>
        //[HttpPost("SyncProduct")]
        //[RedisLock(expireTime: 180)]
        //public async Task<JobResponse> SyncProduct()
        //{
        //    //开普勒商品暂停销售 2022-12-05
        //    var result = new JobResponse();
        //    try
        //    {
        //        await JDCPTProductSyncService.GetInstance.SyncProduct();
        //    }
        //    catch (Exception ex)
        //    {
        //        result.Code = -1;
        //        result.Message = ex.Message;
        //    }
        //    return result;
        //}


        /// <summary>
        /// 京东开普勒售后单的退货地址补全任务
        /// </summary>
        /// <returns></returns>
        [HttpPost("ReturnAddress")]
        [RedisLock(expireTime: 180)]
        public JobResponse<string> ReturnAddress()
        {
            return JDCPTReturnAddressService.GetInstance.ReturnAddress();
        }


        /// <summary>
        /// 京东开普勒中间商品库信息
        /// </summary>
        /// <returns></returns>
        [HttpPost("JDCPSkuSync")]
        public async Task<JobResponse> JDCPSkuSync(int pageSize = 100) {
            var result = new JobResponse();
            try
            {
                await JDCPTProductSyncService.GetInstance.JDCPSkuSync(pageSize);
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
