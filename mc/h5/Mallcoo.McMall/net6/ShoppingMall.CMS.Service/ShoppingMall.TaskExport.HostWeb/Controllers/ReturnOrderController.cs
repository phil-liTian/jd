using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business.TaskExport;
using ShoppingMall.TaskExport.HostWeb.Filter;

namespace ShoppingMall.TaskExport.HostWeb.Controllers
{
    /// <summary>
    /// 退单
    /// </summary>
    public class ReturnOrderController : BaseApiController
    {
        /// <summary>
        /// 退单列表导出
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [RedisLock(expireTime: 120)]
        public async Task<JobResponse<string>> ReturnOrderListExport()
        {
            return await ExportUnificationBusiness.GetInstance.HandleTask(Enum.DownLoadType.ReturnOrderList);
        }

        /// <summary>
        /// 集团退单列表导出
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [RedisLock(expireTime: 120)]
        public async Task<JobResponse<string>> GroupReturnOrderListExport()
        {
            return await ExportUnificationBusiness.GetInstance.HandleTask(Enum.DownLoadType.GroupReturnOrderList);
        }
    }
}
