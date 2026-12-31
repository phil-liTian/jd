using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.CMS.BusinessModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using ShoppingMall.CMS.Business;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Enum;
using ShoppingMall.Entity;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 商户自提预约时间配置
    /// </summary>
    public class ShopPickUpTimeConfigController : BaseApiController
    {

        /// <summary>
        /// 获取自提预约时间配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.DeliverTemplateList)]
        [CheckUltraVires]
        public Result<GetShopPickUpTimeConfigModel> GetConfig(GetShopPickUpTimeConfigRequest request)
        {
            return ShopPickUpTimeConfigBusiness.GetInstance.GetConfig(request);
        }

        /// <summary>
        /// 保存自提预约时间配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.DeliverTemplateList)]
        [CheckUltraVires]
        public Result SaveConfig(SaveShopPickUpTimeConfigRequest request)
        {
            return ShopPickUpTimeConfigBusiness.GetInstance.SaveConfig(request, CurrentCMSUser.ID, CurrentCMSUser.NickName);
        }


        #region 集团层

        /// <summary>
        /// 获取自提预约时间配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUltraViresGroup]
        [CheckPermissions(PermissionType.GroupFreight,PermissionType.GroupProduct)]
        public Result<GetShopPickUpTimeConfigModel> GetConfigForGroup(GetShopPickUpTimeConfigRequest request)
        {
            if (request.GroupID <= 0)
            {
                return Result<GetShopPickUpTimeConfigModel>.Success(new GetShopPickUpTimeConfigModel());
            }
            return ShopPickUpTimeConfigBusiness.GetInstance.GetConfig(request);
        }

        /// <summary>
        /// 保存自提预约时间配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUltraViresGroup]
        [CheckPermission(PermissionType.GroupFreight)]
        public Result SaveConfigForGroup(SaveShopPickUpTimeConfigRequest request)
        {
            if (request.GroupID <= 0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误");
            }
            return ShopPickUpTimeConfigBusiness.GetInstance.SaveConfig(request, CurrentCMSUser.ID, CurrentCMSUser.NickName);
        }

        #endregion
    }
}
