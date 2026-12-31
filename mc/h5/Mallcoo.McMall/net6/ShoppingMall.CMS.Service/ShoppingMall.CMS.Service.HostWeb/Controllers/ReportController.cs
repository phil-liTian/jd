using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Enum;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 报表
    /// </summary>
    public class ReportController : BaseApiController
    {
        /// <summary>
        /// 商铺报表
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderShopReport)]
        [HttpPost]
        [CheckUltraVires]
        public Result ShopOrderStatusReport(ShopReportSearch search)
        {
            return ReportBusiness.GetInstance.ShopOrderStatusReport(search);
        }


        /// <summary>
        /// 商铺订单概况报表
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderShopReport)]
        [HttpPost]
        [CheckUltraVires]
        public Result ShopOrderReport(ShopReportSearch search)
        {
            return ReportBusiness.GetInstance.ShopOrderReport(search);
        }


        
   


        /// <summary>
        /// 商铺产品报表
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderShopReport)]
        [HttpPost]
        [CheckUltraVires]
        public Result ShopProductReport(ShopReportSearch search)
        {
            return ReportBusiness.GetInstance.ShopProductReport(search);
        }


        /// <summary>
        /// 商铺产品交易报表
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderShopReport)]
        [HttpPost]
        [CheckUltraVires]
        public Result ShopTradeReport(ShopReportSearch search)
        {
            return ReportBusiness.GetInstance.ShopTradeReport(search);
        }


        /// <summary>
        /// 商场订单概况报表
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderMallReport)]
        [HttpPost]
        [CheckUltraVires]
        public Result MallOrderReport(ShopReportSearch search)
        {
            return ReportBusiness.GetInstance.MallOrderReport(search);
        }
        

        /// <summary>
        /// 商场产品交易报表
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderMallReport)]
        [HttpPost]
        [CheckUltraVires]
        public Result MallTradeReport(ShopReportSearch search)
        {
            return ReportBusiness.GetInstance.MallTradeReport(search);
        }

        /// <summary>
        /// 商场产品交易报表导出
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderMallReport)]
        [HttpPost]
        [CheckUltraVires]
        public async Task<Result> MallTradeReportExport(ShopReportSearch search) {
            return await ReportBusiness.GetInstance.MallTradeReportExport(search,this.CurrentCMSUser, Core.WebConfig.UploadUrl, Core.WebConfig.UploadBaseKey);
        }
	}
}