using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Entity.Other;
using ShoppingMall.Enum;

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
        [CheckUltraVires]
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
        [HttpPost]
        [CheckUltraVires]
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
        [HttpPost]
        [CheckUltraVires]
        public Result SaveRepastConfig(SaveRepastConfigRequest request)
        {
            return ShopBaseConfigBusiness.GetInstance.SaveRepastConfig(request, CurrentCMSUser);
        }
        #endregion

        /// <summary>
        /// 获取指定商户对应的商户配置信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.PCL_OperateTool)]
        [CheckUltraViresPCL]
        public Result GetForPCL(ShopBaseConfigRequest request)
        {
            var result = new Result<ShopBaseConfig>();
            result.Data = ShopBaseConfigBusiness.GetInstance.Get(request.MallID, request.ShopID);
            return result;
        }

        /// <summary>
        /// 新增或修改商户基础配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_OperateTool)]
        [HttpPost]
        [CheckUltraViresPCL]
        public Result AddOrUpdateShopConfigForPCL(ShopConfigSaveModel request)
        {
            request.Updator = CurrentCMSUser.Name;
            request.UpdatorID = CurrentCMSUser.ID;
            request.UpdateTime = DateTime.Now;
            return ShopBaseConfigBusiness.GetInstance.AddOrUpdate(request);
        }


        #region 集团层

        [HttpPost]
        [CheckUltraViresGroup]
        [CheckPermission(PermissionType.GroupBaseConfig)]
        public Result GetForGroup(ShopBaseConfigRequest request)
        {
            var result = new Result<ShopBaseConfig>();
            if (request.GroupID <= 0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误");
            }
            result.Data = ShopBaseConfigBusiness.GetInstance.Get(request.MallID, request.ShopID, request.GroupID);
            return result;
        }

        /// <summary>
        /// 新增或修改商户基础配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUltraViresGroup]
        [CheckPermission(PermissionType.GroupBaseConfig)]
        public Result AddOrUpdateShopConfigForGroup(ShopConfigSaveModel request)
        {
            if (request.GroupID <= 0)
            {
                return Result.Error(CodeEnum.ParamError,"参数错误");
            }
            request.Updator = CurrentCMSUser.Name;
            request.UpdatorID = CurrentCMSUser.ID;
            request.UpdateTime = DateTime.Now;
            return ShopBaseConfigBusiness.GetInstance.AddOrUpdate(request);
        }
        #endregion

    }
}
