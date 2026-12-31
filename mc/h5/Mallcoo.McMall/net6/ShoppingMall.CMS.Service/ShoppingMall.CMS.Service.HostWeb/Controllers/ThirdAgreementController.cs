using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Entity;
using ShoppingMall.Enum;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 第三方协议
    /// </summary>
    public class ThirdAgreementController : BaseApiController
    {
        /// <summary>
        /// 获取协议
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.PCL_OperateTool)]
        public Result<ThirdAgreement> GetInfo(ThirdApiType type)
        {
            return ThirdAgreementBusiness.GetInstance.GetByType(type);
        }

        /// <summary>
        /// 保存协议
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_OperateTool)]
        [HttpPost]
        public Result Save(ThirdAgreement model)
        {
            return ThirdAgreementBusiness.GetInstance.Save(model,CurrentCMSUser);
        }
    }
}
