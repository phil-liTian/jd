using Dop.Api.AfterSaleDetail.Data;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Config;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Enum;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 平台分账商场配置
    /// </summary>
    public class PlatformShareConfigController : BaseApiController
    {
        /// <summary>
        /// 查询平台分账商场配置列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.PlatformShareConfigEdit)]
        public Result GetList(PlatformBrokerageConfigSearch request)
        {
            return PlatformShareConfigBusiness.GetInstance.GetList(request);
        }

        /// <summary>
        /// 查询不需要显示的商户集合
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [HttpGet]
        [CheckPermission(PermissionType.PlatformShareConfigEdit)]
        public Result GetNotShopIdList(long mallID, [FromRouteAndQuery] long? id)
        {
            return PlatformShareConfigBusiness.GetInstance.GetNotShopIdList(mallID, id);
        }

        /// <summary>
        /// 编辑平台分账商场配置
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.PlatformShareConfigEdit)]
        public Result UpdateConfig(UpdatePSConfigModel model)
        {
            model.UpdaterID = CurrentCMSUser.ID;
            model.Updater = CurrentCMSUser.Name;
            model.UpdaterTime = DateTime.Now;
            return PlatformShareConfigBusiness.GetInstance.UpdateConfig(model);
        }

        /// <summary>
        /// 根据指定商场和渠道集合，获取其对应的商户ID集合
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.PlatformShareConfigEdit)]
        public Result GetShopIDsByMallAndChannel(GetShopIDsByMallAndChannelRequest request)
        {
            return PlatformShareConfigBusiness.GetInstance.GetShopIDsByMallAndChannel(request);
        }

        #region 集团层

        /// <summary>
        /// 查询平台分账商场配置列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUltraViresGroup]
        [CheckPermission(PermissionType.GroupSubAccount)]
        public Result GetListForGroup(PlatformBrokerageConfigSearch request)
        {
            return PlatformShareConfigBusiness.GetInstance.GetList(request);
        }


        /// <summary>
        /// 编辑平台分账商场配置
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.GroupSubAccount)]
        [CheckUltraViresGroup]
        public Result UpdateConfigForGroup(UpdatePSConfigModel model)
        {
            model.UpdaterID = CurrentCMSUser.ID;
            model.Updater = CurrentCMSUser.Name;
            model.UpdaterTime = DateTime.Now;
            return PlatformShareConfigBusiness.GetInstance.UpdateConfig(model);
        }

        /// <summary>
        /// 启用配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.GroupSubAccount)]
        [CheckUltraViresGroup]
        public async Task<Result> ConfigEnableForGroup(ChangeStatusForGroupRequest request)
        {
            return await PlatformShareConfigBusiness.GetInstance.ChangeStatusForGroup(request, true, CurrentCMSUser);
        }


        /// <summary>
        /// 禁用配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.GroupSubAccount)]
        [CheckUltraViresGroup]
        public async Task<Result> ConfigDisEnableForGroup(ChangeStatusForGroupRequest request)
        {
            return await PlatformShareConfigBusiness.GetInstance.ChangeStatusForGroup(request, false, CurrentCMSUser);
        }

        #endregion

    }
}