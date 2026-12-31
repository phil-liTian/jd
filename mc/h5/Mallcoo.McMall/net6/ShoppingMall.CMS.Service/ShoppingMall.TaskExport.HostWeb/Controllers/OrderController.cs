using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business.TaskExport;
using ShoppingMall.TaskExport.HostWeb.Filter;

namespace ShoppingMall.TaskExport.HostWeb.Controllers
{
    /// <summary>
    /// 订单相关导出Controller
    /// </summary>
    public class OrderController : BaseApiController
    {
        /// <summary>
        /// 订单列表导出
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [RedisLock(expireTime: 120)]
        public async Task<JobResponse<string>> OrderListExport()
        {
            return await ExportUnificationBusiness.GetInstance.HandleTask(Enum.DownLoadType.OrderList);
        }


        /// <summary>
        /// 集团订单列表导出
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [RedisLock(expireTime: 120)]
        public async Task<JobResponse<string>> GroupOrderListExport()
        {
            return await ExportUnificationBusiness.GetInstance.HandleTask(Enum.DownLoadType.GroupOrderList);
        }

        /// <summary>
        /// 对账单导出
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [RedisLock(expireTime: 120)]
        public async Task<JobResponse<string>> AccountStatementExport()
        {
            return await ExportUnificationBusiness.GetInstance.HandleTask(Enum.DownLoadType.AccountStatement);
        }

        /// <summary>
        /// 订单统计导出
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [RedisLock(expireTime: 120)]
        public async Task<JobResponse<string>> OrderStatisticsExport()
        {
            return await ExportUnificationBusiness.GetInstance.HandleTask(Enum.DownLoadType.OrderStatistics);
        }

        /// <summary>
        /// 抖音券列表导出
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [RedisLock(expireTime: 120)]
        public async Task<JobResponse<string>> orderCouponDetailExport() {
            return await ExportUnificationBusiness.GetInstance.HandleTask(Enum.DownLoadType.CouponDetailForDouyin);
        }
    }
}
