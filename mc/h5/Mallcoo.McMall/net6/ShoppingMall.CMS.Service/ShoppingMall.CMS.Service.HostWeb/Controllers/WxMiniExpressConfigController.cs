using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.CMS.BusinessModel.WxMiniExpress;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Entity;
using ShoppingMall.Enum;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 微信物流助手
    /// </summary>
    public class WxMiniExpressConfigController : BaseApiController
    {

        /// <summary>
        /// 获取配置列表-商场层
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.WxMiniExpress)]
        [CheckUltraVires]
        public PageResult<List<WxMiniExpressConfig>> GetList(GetWxMiniExpressConfigRequest request)
        {
            return WxMiniExpressConfigBusiness.GetInstance.GetList(request, false);
        }

        /// <summary>
        /// 获取配置列表-商户层
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.WxMiniExpress)]
        [CheckUltraVires]
        public PageResult<List<WxMiniExpressConfig>> GetListForShop(GetWxMiniExpressConfigRequest request)
        {
            return WxMiniExpressConfigBusiness.GetInstance.GetList(request, true);
        }


        /// <summary>
        /// 配置保存--商场层
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.WxMiniExpress)]
        [CheckUltraVires]
        public async Task<Result> SaveConfig(WxMiniExpressConfig config)
        {
            return await WxMiniExpressConfigBusiness.GetInstance.SaveConfig(config, false, CurrentCMSUser);
        }

        /// <summary>
        /// 配置保存--商户层
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.WxMiniExpress)]
        [CheckUltraVires]
        public async Task<Result> SaveConfigForShop(WxMiniExpressConfig config)
        {
            return await WxMiniExpressConfigBusiness.GetInstance.SaveConfig(config, true, CurrentCMSUser);
        }


        /// <summary>
        /// 更新状态--商场层
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.WxMiniExpress)]
        [CheckUltraVires]
        public Result UpdConfigStatus(UpdWxMiniExpressConfigRequest request)
        {

            return WxMiniExpressConfigBusiness.GetInstance.UpdConfigStatus(request, false, CurrentCMSUser);
        }

        /// <summary>
        /// 更新状态--商户层
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.WxMiniExpress)]
        [CheckUltraVires]
        public Result UpdConfigStatusForShop(UpdWxMiniExpressConfigRequest request)
        {

            return WxMiniExpressConfigBusiness.GetInstance.UpdConfigStatus(request, true, CurrentCMSUser);
        }
        /// <summary>
        ///获取物流公司
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.WxMiniExpress)]
        [CheckUltraVires]
        public async Task<Result<List<WxDeliveryModel>>> GetExpressCompany(long mallId, long shopId)
        {
            return await WxMiniExpressConfigBusiness.GetInstance.GetExpressCompany(mallId, shopId);
        }

        /// <summary>
        ///获取商场微信小程序appid
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.WxMiniExpress)]
        [CheckUltraVires]
        public async Task<Result<List<string>>> GetMallWxAppID(long mallId)
        {
            return await WxMiniExpressConfigBusiness.GetInstance.GetMallWxAppID(mallId);
        }

        /// <summary>
        /// 获取已配置物流公司信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopId"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.WxMiniExpress)]
        [CheckUltraVires]
        public async Task<Result<List<WxDeliveryCompanyModel>>> GetConfigDelivery(long mallId, long shopId)
        {
            return await WxMiniExpressConfigBusiness.GetInstance.GetConfigDelivery(mallId, shopId);
        }

        /// <summary>
        /// 判断是否有菜单权限
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopId"></param>
        /// <returns></returns>
        [HttpPost]
        public Result CheckPermission(long mallId, long shopId)
        {
            return WxMiniExpressConfigBusiness.GetInstance.CheckPermission(mallId, shopId);
        }

        /// <summary>
        /// 微信物流助手-绑定面单打印员
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.WxMiniExpress)]
        [CheckUltraVires]
        public async Task<Result> BindPrinter(WxMiniExpressUpdatePrinterRequest request)
        {
            return await WxMiniExpressConfigBusiness.GetInstance.UpdatePrinter(request, "bind", CurrentCMSUser);
        }

        /// <summary>
        /// 微信物流助手-解绑定面单打印员
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.WxMiniExpress)]
        [CheckUltraVires]
        public async Task<Result> UnBindPrinter(WxMiniExpressUpdatePrinterRequest request)
        {
            return await WxMiniExpressConfigBusiness.GetInstance.UpdatePrinter(request, "unbind", CurrentCMSUser);
        }

        /// <summary>
        /// 获取面单打印员列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopId"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.WxMiniExpress)]
        [CheckUltraVires]
        public Result<List<WxMiniExpressPrinter>> GetPrinterList(long mallId, long shopId)
        {
            return WxMiniExpressConfigBusiness.GetInstance.GetPrinterList(mallId, shopId);
        }
    }
}
