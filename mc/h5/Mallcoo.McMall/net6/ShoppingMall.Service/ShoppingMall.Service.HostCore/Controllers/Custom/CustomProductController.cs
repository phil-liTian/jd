using Microsoft.AspNetCore.Mvc;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.Custom.dto;
using ShoppingMall.ContractModel.Custom.request;
using ShoppingMall.Service.Custom;
using System.Collections.Generic;
using System.Web.Http;

namespace ShoppingMall.Service.HostCore.Controllers.Custom
{

    /// <summary>
    ///定制商品相关
    /// </summary>
    [Route("Custom")]
    public class CustomProductController : BaseApiController
    {

        /// <summary>
        /// 获取商品的sku编号信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("Product/GetProductSkuCode")]
        public ResponseModel<List<GetProductSkuCodeDTO>> GetProductSkuCode(GetProductSkuCodeRequest request)
        {
            return CustomProductService.GetInstance.GetProductSkuCode(request);
        }
    }
}
