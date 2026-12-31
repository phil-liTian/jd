using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Entity.Other;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 商场基础配置
    /// </summary>
    public class ShopBaseConfigController : BaseApiController
    {

        #region 查询数据
        /// <summary>
        /// 获取指定商户对应的商户配置信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.ShopBaseConfigEdit)]
        public Result Get(ShopBaseConfigRequest request)
        {
            var result = new Result<ShopBaseConfig>();
            result.Data = ShopBaseConfigBusiness.GetInstance.Get(request.MallID, request.ShopID);
            return result;
        }
        #endregion

        #region 保存数据
        /// <summary>
        /// 新增或修改商户基础配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ShopBaseConfigEdit)]
        public Result AddOrUpdateShopConfig(ShopConfigSaveModel request)
        {
            request.Updator = CurrentCMSUser.Name;
            request.UpdatorID = CurrentCMSUser.ID;
            request.UpdateTime = DateTime.Now;
            return ShopBaseConfigBusiness.GetInstance.AddOrUpdate(request);
        }


        /// <summary>
        /// 保存餐饮配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.TakeOutProduct)]
        public Result SaveRepastConfig(SaveRepastConfigRequest request)
        {
            return ShopBaseConfigBusiness.GetInstance.SaveRepastConfig(request, CurrentCMSUser);
        }
        #endregion
    }
}
