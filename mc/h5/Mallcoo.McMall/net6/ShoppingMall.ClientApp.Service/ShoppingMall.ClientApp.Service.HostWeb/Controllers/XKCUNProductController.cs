using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Request;
using ShoppingMall.ClientApp.ServiceModel.Response;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers
{
    /// <summary>
    /// 享库存相关接口
    /// </summary>
    [Route("product/xkcun")]
    public class XKCUNProductController : BaseApiController
    {


        /// <summary>
        /// 获取享库存商品列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Filters.CheckUserToken_NotThrow]
        [Route("getlist")]
        public ResponseModel<List<GetXKCUNProductsDto>> GetList(GetXKCUNProductsRequest request)
        {
            try
            {
                return XKCUNProductService.GetInstance.GetProductList(request);
            }
            catch (Exception ex)
            {

                return new ResponseModel<List<GetXKCUNProductsDto>>
                {
                    Code = Code.CodeEnum.Error,
                    Message = ex.Message
                };
            }

        }


        /// <summary>
        /// 获取商品的适用商户
        /// </summary>
        /// <param name="requset"></param>
        /// <returns></returns>
        [HttpPost]
        [Filters.CheckUserToken_NotThrow]
        [Route("getsuitshops")]
        public ResponseModel<GetSuitShopDto> GetSuitShops(GetProductSuitShopRequset requset)
        {
            return ProductService.GetInstance.GetSuitShops(requset);
        }
    }
}
