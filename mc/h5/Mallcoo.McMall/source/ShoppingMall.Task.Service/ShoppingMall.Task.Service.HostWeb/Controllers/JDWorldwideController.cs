using Mc.HF.ContractModels;
using ShoppingMall.Task.OrderService;
using ShoppingMall.Task.OrderService.JDWorldwide;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace ShoppingMall.Task.Service.HostWeb.Controllers
{
    /// <summary>
    /// 京东全球购相关任务
    /// </summary>
    [RoutePrefix("JDWorldwide")]
    public class JDWorldwideController: ApiController
    {
        /// <summary>
        /// 京东全球购商品信息变更
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("SkuChange")]
        public async Task<JobResponse> SkuChange()
        {
            var result = new JobResponse();
            await JDWorldwideProductSyncService.GetInstance.JCQ_SkuChange();
            //todo
            return result;
        }

        /// <summary>
        /// 同步京东全球购商品中间sku到本地
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("SyncProduct")]
        [RedisLock(expireTime: 180)]
        public async Task<JobResponse> SyncProduct()
        {
            var result = new JobResponse();
            try
            {
                await JDWorldwideProductSyncService.GetInstance.SyncProduct();
            }
            catch (Exception ex)
            {
                result.Code = -1;
                result.Message = ex.Message;
            }
            return result;
        }


        /// <summary>
        /// 导入京东全球购商品到猫酷表中
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("ImportProduct")]
        [RedisLock(expireTime: 180)]
        public async Task<JobResponse> ImportProduct()
        {
            var result = new JobResponse();
            try
            {
                await JDWorldwideImportProductService.GetInstance.ImportProduct();
            }
            catch (Exception ex)
            {
                result.Code = -1;
                result.Message = ex.Message;
            }
            return result;
        }


        /// <summary>
        /// 申请清关任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("ApplyClearance")]
        public async Task<JobResponse<string>> ApplyClearance()
        {
            return await JDWorldwideOrderService.GetInstance.ApplyClearance();
        }
    }
}