using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.CMS.BusinessModel.Request;

namespace ShoppingMall.CMS.WebSite.Controllers.PCL
{
    /// <summary>
    ///物流配置
    /// </summary>
    public class LogisticsConfigController : BaseController
    {

        [CheckPermission(PermissionType.PCL_OperateTool)]
        public IActionResult Index()
        {
            return View();
        }


        [HttpGet]
        public Result<List<ExpressCompany>> GetCompany()
        {
            return CMSAPIClient._client.Get<Result<List<ExpressCompany>>>(CMSAPIUrlConfig.Express_Companys);
        }

        /// <summary>
        /// 保存物流公司
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.PCL_OperateTool)]
        public async Task<Result> SaveCompany(SaveExpressCompanysRequest request)
        {
            return await CMSAPIClient._client.PostAsync<SaveExpressCompanysRequest, Result>(CMSAPIUrlConfig.Express_SaveCompany, request);
        }
    }
}
