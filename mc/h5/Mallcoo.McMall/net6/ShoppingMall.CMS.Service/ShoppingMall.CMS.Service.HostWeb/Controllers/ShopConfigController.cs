using Mc.MPUserIdentity.AuthService.Client.Mvc;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Config;
using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Enum;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 商户配置 控制器
    /// </summary>
    public class ShopConfigController : BaseApiController
    {
        #region 获取商场下所有商户的展示配置，支持查询条件和分页
        /// <summary>
        /// 获取商场下所有商户的展示配置
        /// </summary>
        /// <param name="request">接口入参DTO</param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.ShopShowList)]
        [CheckUltraVires]
        public Result GetShowShopList(ShopShowConfigSearch request)
        {
            return ShopShowConfigBusiness.GetInstance.GetList(request, CurrentCMSUser);
        }

        /// <summary>
        /// 根据商户ID获取展示配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <returns></returns>
        [HttpGet]
        [CheckUltraVires]
        [CheckPermissions]
        public Result GetShopShowConfigByShopID(long mallID, long shopID)
        {
            return ShopShowConfigBusiness.GetInstance.GetShopShowConfigByShopID(mallID, shopID);
        }
        #endregion

        #region 新增指定商户的展示配置（有则修改）
        /// <summary>
        /// 新增指定商户的展示配置（有则修改）
        /// </summary>
        /// <param name="request">接口入参DTO</param>
        [IgnoreCheckMall]
        [CheckPermission(PermissionType.ShopShowList)]
        [HttpPost]
        [CheckUltraVires]
        public Result AddOrUpdateShopShow(ShopShowConfigUpdateModel request)
        {
            request.Updater = CurrentCMSUser.Name;
            request.UpdaterID = CurrentCMSUser.ID;
            request.UpdaterTime = DateTime.Now;
            request.IsShowOnShopList = request.Status == 1 ? true : false;
            return ShopShowConfigBusiness.GetInstance.AddOrUpdate(request,CurrentCMSUser);
        }
        #endregion


        #region 获取指定商户对应的商户配置信息
        /// <summary>
        /// 获取指定商户对应的商户配置信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopID">商户ID</param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckPermissions]
        [CheckUltraVires]
        public Result GetByShopID(long mallID, long shopID)
        {
            return ShopMarketingConfigBusiness.GetInstance.GetByShopID(mallID, shopID);
        }
        #endregion

        #region 编辑指定商户对应的配置信息
        /// <summary>
        /// 编辑指定商户对应的配置信息
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ShopMarketingConfig_Update)]
        [HttpPost]
        [CheckUltraVires]
        public Result AddOrUpdate(ShopConfigUpdateModel request)
        {
            return ShopMarketingConfigBusiness.GetInstance.AddOrUpdate(request, CurrentCMSUser);
        }
        #endregion

        #region 导出商户列表
        /// <summary>
        /// 导出商户列表
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ShopShowList)]
        [HttpPost]
        [CheckUltraVires]
        public async Task<Result> ExportShopList(ShopShowConfigSearch search)
        {
            return await ShopShowConfigBusiness.GetInstance.ExportShopList(search, this.CurrentCMSUser, Core.WebConfig.Export_MaxCount, Core.WebConfig.UploadUrl, Core.WebConfig.UploadBaseKey);
        }

        #endregion

        [HttpPost]
        [CheckPermission(PermissionType.ShopShowList)]
        [CheckUltraVires]
        public Result UpdateMallBrokerageScale(UpdateMallBrokerageScaleModel request)
        {
            request.Updater = CurrentCMSUser.Name;
            request.UpdaterID = CurrentCMSUser.ID;
            request.UpdaterTime = DateTime.Now;
            return ShopShowConfigBusiness.GetInstance.UpdateMallBrokerageScale(request);
        }

        /// <summary>
        /// 更新商户商品上架是否审核字段
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.MallProductCheck)]
        [CheckUltraVires]
        public Result UpdProductChangeOnSale(UpdProductChangeOnSaleRequest request)
        {

            return ShopShowConfigBusiness.GetInstance.UpdProductChangeOnSale(request, CurrentCMSUser);
        }

        /// <summary>
        /// 更新客服状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.ShopShowList)]
        [CheckUltraVires]
        public Result UpdQwKfStatus(UpdKfStatusRequest request)
        {
            return ShopShowConfigBusiness.GetInstance.UpdQwKfStatus(request, CurrentCMSUser);
        }

        /// <summary>
        /// 更新企微客服ID
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.ShopShowList)]
        [CheckUltraVires]
        public Result UpdQwKfID(UpdQwKfUserRequest request)
        {
            return ShopShowConfigBusiness.GetInstance.UpdQwKfID(request, CurrentCMSUser);
        }

        #region 微信物流助手

        /// <summary>
        /// 是否开启微信物流助手
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.ShopShowList)]
        [CheckUltraVires]
        public Result UpdWxExpressStatus(UpdWxExpressStatusRequest request)
        {
            return ShopShowConfigBusiness.GetInstance.UpdWxExpressStatus(request, CurrentCMSUser);
        }

        /// <summary>
        /// 微信物流助手物流公司配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.ShopShowList)]
        [CheckUltraVires]
        public Result UpdWxExpressConfig(UpdWxExpressConfigRequest request)
        {
            return ShopShowConfigBusiness.GetInstance.UpdWxExpressConfig(request, CurrentCMSUser);
        }

        #endregion


        /// <summary>
        /// 批量修改配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.ShopShowList)]
        [CheckUltraVires]
        public Result BatchUpdateSettings(ShopConfigBatchSettingsRequest request)
        {
            return ShopShowConfigBusiness.GetInstance.BatchUpdateSettings(request, CurrentCMSUser);
        }


        /// <summary>
        /// 获取商场抽佣账号下拉框列表数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermissions(PermissionType.ShopShowList)]
        [CheckUltraVires]
        public async Task<Result<List<GetSharePayAccountForDDLModel>>> GetSharePayAccountForDDL(GetSharePayAccountForDDLRequest request)
        {
            return await ShopShowConfigBusiness.GetInstance.GetSharePayAccountForDDL(request);
        }

        /// <summary>
        /// 获取商场抽佣账号下拉框列表数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermissions(PermissionType.GroupSubAccount)]
        [CheckUltraViresGroup]
        public async Task<Result<List<GetSharePayAccountForDDLModel>>> GetSharePayAccountForGroup(GetSharePayAccountForDDLRequest request)
        {
            return await ShopShowConfigBusiness.GetInstance.GetSharePayAccountForDDL(request);
        }
    }
}