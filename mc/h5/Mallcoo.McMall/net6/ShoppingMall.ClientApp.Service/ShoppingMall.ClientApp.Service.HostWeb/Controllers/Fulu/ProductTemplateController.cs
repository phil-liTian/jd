using ShoppingMall.ClientApp.BusinessModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Request;
using System.Threading.Tasks;
using ShoppingMall.ClientApp.Business.Fulu;
using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers.Fulu
{
    /// <summary>
    /// 商品模板
    /// </summary>
    [Route("[controller]/[action]")]
    public class ProductTemplateController : BaseApiController
    {


        /// <summary>
        /// 获取商品模板信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Filters.CheckUserToken_NotThrow]
        public async Task<ResponseModel<ProductTemplate>> GetProductTplData(GetProductTplDataRequest request)
        {
            return await ProductTemplateBusiness.GetInstance.GetTemplate(request);
        }
    }
}
