using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business.Tiktok;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Tiktok.Request;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Enum;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 抖音开发能力构建
    /// </summary>
    public class TiktokSolutionController : BaseApiController
    {
        /// <summary>
        /// 1 配置开放能力
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.DevelopOperate)]
        public async Task<Result> SetTemplate(TiktokSetTemplateRequest request)
        {
            return await TiktokSolutionBusiness.GetInstance.SetTemplate(request);
        }

        /// <summary>
        /// 2 构建开放能力接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.DevelopOperate)]
        public async Task<Result<string>> BuildTemplate(TiktokBuildTemplateRequest request)
        {
            return await TiktokSolutionBusiness.GetInstance.BuildTemplate(request, CurrentCMSUser);
        }

        /// <summary>
        /// 3 部署开放能力
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.DevelopOperate)]
        public async Task<Result> DeployTemplate(TiktokDeployTemplateRequest request)
        {
            return await TiktokSolutionBusiness.GetInstance.DeployTemplate(request, CurrentCMSUser);
        }
    }
}
