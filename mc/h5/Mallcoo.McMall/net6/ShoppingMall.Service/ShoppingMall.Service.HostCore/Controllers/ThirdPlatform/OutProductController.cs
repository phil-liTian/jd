using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.ContractModel.ThirdPlatform.Request;
using ShoppingMall.ContractModel.ThirdPlatform.Response;
using ShoppingMall.ContractModel;
using ShoppingMall.Service.ChengQuan;
using ShoppingMall.Service.HostCore.Filters;

namespace ShoppingMall.Service.HostCore.Controllers.ThirdPlatform
{
    /// <summary>
    /// 提供给第三方商品
    /// </summary>
    [Route("third")]
    [OpenApiExceptionFilter]
    public class OutProductController : ControllerBase
    {
        /// <summary>
        /// 获取商品列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("get/product/list")]
        public ResponseModel<Pager<ProductListForCQModel>> GetProductList([FromBody] ProductListForCQRequest request)
        {
            return CQProductService.GetInstance.GetList(request);
        }

        /// <summary>
        /// 获取商品详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        [HttpPost]
        [Route("get/product/info")]
        public ResponseModel<ProductInfoForCQModel> GetProductInfo([FromBody] ProductInfoForCQRequest request)
        {
            return CQProductService.GetInstance.GetInfo(request);
        }

        /// <summary>
        /// 批量获取商品价格
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        [HttpPost]
        [Route("get/price/batch")]
        public ResponseModel<List<ProductPriceBatchForCQModel>> GetPriceBatch([FromBody] ProductPriceBatchForCQRequest request)
        {
            return CQProductService.GetInstance.GetPriceBatch(request);
        }

        /// <summary>
        /// 批量查询上下架状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        [HttpPost]
        [Route("get/state/batch")]
        public ResponseModel<List<ProductStateBatchForCQModel>> GetStateBatch([FromBody] ProductStateBatchForCQRequest request)
        {
            return CQProductService.GetInstance.GetStateBatch(request);
        }

    }
}
