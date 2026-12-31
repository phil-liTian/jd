using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Entity;
using ShoppingMall.Enum;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// JDSendConfig
    /// </summary>
    public class JDSendConfigController : BaseApiController
    {
        /// <summary>
        /// 根据mallID，shopID获取JDSendConfig
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckPermission(PermissionType.JDSendConfig)]
        [CheckUltraVires]
        public Result Get(long mallID,long shopID)
        {
            return JDSendConfigBusiness.GetInstance.Get(mallID,shopID);
        }

        /// <summary>
        /// 保存更新MallConfig
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.JDSendConfig)]
        [HttpPost]
        [CheckUltraVires]
        public Result AddUpdate(JDSendConfig model)
        {
            return JDSendConfigBusiness.GetInstance.AddUpdate(model, this.CurrentCMSUser);
        }

        /// <summary>
        /// 根据mallID，shopID获取JDSendConfig
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JDSendConfig)]
        [CheckUltraVires]
        public Result Config(GetJDSendConfigRequest request) {
            return JDSendConfigBusiness.GetInstance.Get(request.MallID, request.ShopID);
        }
             
    }
}