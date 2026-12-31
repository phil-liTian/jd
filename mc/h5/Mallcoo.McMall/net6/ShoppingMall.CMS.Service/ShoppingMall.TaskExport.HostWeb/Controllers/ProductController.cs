using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business.TaskExport;
using ShoppingMall.TaskExport.HostWeb.Filter;

namespace ShoppingMall.TaskExport.HostWeb.Controllers
{
    /// <summary>
    /// 商品相关
    /// </summary>
    public class ProductController : BaseApiController
    {
        /// <summary>
        /// 商品列表导出
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [RedisLock(expireTime: 120)]
        public async Task<JobResponse<string>> ProductListExport()
        {
            return await ExportUnificationBusiness.GetInstance.HandleTask(Enum.DownLoadType.ProductList);
        }
    }
}
