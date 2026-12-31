using Mc.HF.ContractModels;
using ShoppingMall.Task.OrderService.DouYin;
using ShoppingMall.Task.OrderService.TiktokApplet;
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
    /// 抖音相关任务
    /// </summary>
    public class TiktokAppletController : BaseController
    {

        /// <summary>
        /// 抖音clientToken刷新任务
        /// </summary>
        /// <param name="limit"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("TiktokApplet/RefreshClientToken")]
        public async Task<JobResponse<string>> RefreshClientToken(int limit = 5)
        {
            return await TTProductSyncService.GetInstance.RefreshClientToken(limit);
        }

        /// <summary>
        /// 抖音库存同步
        /// </summary>
        /// <param name="limit"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("TiktokApplet/StockSync")]
        public async Task<JobResponse<string>> StockSync(int limit = 5)
        {
            return await TTProductSyncService.GetInstance.StockSync(limit);
        }

        /// <summary>
        /// 商品同步
        /// </summary>
        /// <param name="limit"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("TiktokApplet/ProductSync")]
        public async Task<JobResponse<string>> ProductSync(int limit = 5)
        {
            return await TTProductSyncService.GetInstance.ProductSync(limit);
        }

        /// <summary>
        /// 单个商品商品同步
        /// </summary>
        /// <param name="limit"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("TiktokApplet/ProductSync/item")]
        public async Task<JobResponse<string>> ProductSync(JobRequestString request)
        {
            return await TTProductSyncService.GetInstance.ProductSync(request);
        }


        /// <summary>
        /// 抖音券状态同步任务
        /// </summary>
        /// <param name="type">1 核销状态同步 2 撤销同步</param>
        /// <param name="limit"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("TiktokApplet/Coupon/Sync")]
        public async Task<JobResponse<string>> CouponVerifyTask(int type, int limit = 5)
        {
            return await TTVerifyStatusSyncService.GetInstance.VerifyTask(type, limit);
        }

        /// <summary>
        /// 单个券状态同步
        /// </summary>
        /// <param name="limit"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("TiktokApplet/VerifySync/item")]
        public async Task<JobResponse<string>> VerifySync(JobRequestString request)
        {
            return await TTVerifyStatusSyncService.GetInstance.VerifySync(request);
        }

        /// <summary>
        /// 单个券撤销核销同步
        /// </summary>
        /// <param name="limit"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("TiktokApplet/CancelVerifySync/item")]
        public async Task<JobResponse<string>> CancelVerifySync(JobRequestString request)
        {
            return await TTVerifyStatusSyncService.GetInstance.CancelVerifySync(request);
        }

        /// <summary>
        /// 查询任务
        /// </summary>
        /// <param name="type">1 订单 2 退单</param>
        /// <param name="limit"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("TiktokApplet/Query/Job")]
        public JobResponse<string> QueryJob(int type, int limit = 5)
        {

            return TiktokAppletQueryService.GetInstance.QueryJob(type, limit);
        }


        /// <summary>
        /// 订单查询任务
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("TiktokApplet/Query/Order")]
        public async Task<JobResponse<string>> QueryOrder(JobRequestString request)
        {
            return await TiktokAppletQueryService.GetInstance.QueryOrder(request);
        }


        /// <summary>
        /// 退单查询任务
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("TiktokApplet/Query/Refund")]
        public async Task<JobResponse<string>> QueryRefund(JobRequestString request)
        {
            return await TiktokAppletQueryService.GetInstance.QueryRefund(request);
        }


        /// <summary>
        /// 抖音退单自动任务
        /// </summary>
        /// <param name="type">1 过期自动退  2 自动驳回</param>
        /// <param name="limit"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("TiktokApplet/Reject/Auto")]
        public async Task<JobResponse<string>> AutoRejcetJob(int type,int limit = 5)
        {
            return await TTVerifyStatusSyncService.GetInstance.AutoRejcetJob(type,limit);
        }

    }
}
