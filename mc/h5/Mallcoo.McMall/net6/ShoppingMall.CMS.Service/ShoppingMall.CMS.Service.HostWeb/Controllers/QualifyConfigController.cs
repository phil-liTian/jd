using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Enum;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 资质管理
    /// </summary>
    public class QualifyConfigController : BaseApiController
    {

        /// <summary>
        /// 获取资质信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.MallConfigEdit)]
        [CheckUltraVires]
        public Result<GetQualifyConfigDto> GetQualify(GetQualifyConfigRequest request)
        {
            return QualifyConfigBusiness.GetInstance.GetQualify(request);
        }

        /// <summary>
        /// 保存资质信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.MallConfigEdit)]
        [CheckUltraVires]
        public Result SaveQualify(SaveQualifyRequest request) {
            return QualifyConfigBusiness.GetInstance.SaveQualify(request,CurrentCMSUser.Name,CurrentCMSUser.ID);
        }
    }
}
