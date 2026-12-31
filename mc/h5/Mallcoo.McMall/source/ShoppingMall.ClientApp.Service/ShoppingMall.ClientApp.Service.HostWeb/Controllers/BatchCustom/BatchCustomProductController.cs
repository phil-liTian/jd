using ShoppingMall.ClientApp.BusinessModel.Request;
using ShoppingMall.ClientApp.BusinessModel.Response;
using ShoppingMall.ClientApp.Service.HostWeb.Core;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Product;
using ShoppingMall.ClientApp.ServiceModel.Response;
using ShoppingMall.ClientApp.ServiceModel.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ShoppingMall.ClientApp.ServiceModel.Custom.Response;
using ShoppingMall.ClientApp.ServiceModel.Custom.Request;
using ShoppingMall.ClientApp.Service.HostWeb.Filters;
using System.Web.Http;
using System.Threading.Tasks;
using ShoppingMall.ClientApp.ServiceModel.BatchCustom;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers
{
    /// <summary>
    /// 酒鬼酒 批量定制接口
    /// </summary>
    public class BatchCustomProductController : BaseApiController
    {
        public BatchCustomProductController()
        {
        }


        /// <summary>
        /// 获取商品规格列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [Route("BatchCustom/Sku/GetList")]
        [System.Web.Http.HttpPost]
        [Filters.CheckUserToken_NotThrow]
        public async Task<ResponseModel<GetSkuListResponse>> GetSkuList(GetSkuListRequest request)
        {
            return await BatchCustomService.GetInstance.GetSkuList(request, UID);
        }


        /// <summary>
        /// 获取批量定制配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [Route("BatchCustom/Config/Get")]
        [System.Web.Http.HttpPost]
        [Filters.CheckUserToken_NotThrow]
        public async Task<ResponseModel<BatchCustomConfigModel>> GetConfig(GetBCConfigRequest request)
        {
            return await BatchCustomService.GetInstance.GetConfig(request);
        }

    }
}