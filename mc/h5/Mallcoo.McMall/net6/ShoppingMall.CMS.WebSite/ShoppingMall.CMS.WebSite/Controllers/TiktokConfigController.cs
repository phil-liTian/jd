using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Tiktok.Request;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.Entity;
using ShoppingMall.Enum;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    /// <summary>
    /// 抖音小程序配置
    /// </summary>
    public class TiktokConfigController : BaseController
    {
        [CheckPermission(PermissionType.DevelopOperate)]
        public IActionResult Index()
        {
            return View();
        }


        [CheckPermission(PermissionType.DevelopOperate)]
        public IActionResult Group()
        {
            return View();
        }

        /// <summary>
        /// 1 配置开放能力
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.DevelopOperate)]
        public async Task<JsonResult> SetTemplate(TiktokSetTemplateRequest request)
        {
            var result = await CMSAPIClient._client.PostAsync<TiktokSetTemplateRequest, Result>(CMSAPIUrlConfig.TiktokSolution_SetTemplate, request);
            return Json(result);
        }

        /// <summary>
        ///  2 构建开放能力接口
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.DevelopOperate)]
        public async Task<JsonResult> BuildTemplate(TiktokBuildTemplateRequest request)
        {
            var result = await CMSAPIClient._client.PostAsync<TiktokBuildTemplateRequest, Result<string>>(CMSAPIUrlConfig.TiktokSolution_BuildTemplate, request);
            return Json(result);
        }


        /// <summary>
        ///  3 部署开放能力
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.DevelopOperate)]
        public async Task<JsonResult> DeployTemplate(TiktokDeployTemplateRequest request)
        {
            var result = await CMSAPIClient._client.PostAsync<TiktokDeployTemplateRequest, Result>(CMSAPIUrlConfig.TiktokSolution_DeployTemplate, request);
            return Json(result);
        }


        /// <summary>
        /// 抖音小程序配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.DevelopOperate)]
        public JsonResult SaveConfigForGroup(TiktokAppletConfig request)
        {
            //request.AccountType = 1;
            return Json(CMSAPIClient._client.Post<TiktokAppletConfig, Result>(CMSAPIUrlConfig.TiktokApplet_SaveConfig, request));
        }
    }
}
