using Microsoft.AspNetCore.Mvc;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.Product;
using ShoppingMall.ContractModel.Request;
using ShoppingMall.ContractModel.Response;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;

namespace ShoppingMall.Service.HostCore.Controllers
{
    /// <summary>
    /// 商品相关
    /// </summary>
    [Route("[controller]")]
    public class ProductController: BaseApiController
    {

        /// <summary>
        /// 获取商品详情微信小程序太阳码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetWxShortCode")]
        public async Task<ResponseModel<GetWxShortCodeDTO>> GetWxShortCode(GetWxShortCodeRequest request) {
            return await ProductService.GetInstance.GetWxShortCode(request);
        }

        /// <summary>
        /// 获取商品列表 返回销售价最低的sku
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SumPriceLowest/GetList")]
        public ResponseModel<List<GetProductListDTO>> GetListForSumPriceLowest(GetProductListRequest request) {
            return ProductService.GetInstance.GetListForSumPriceLowest(request);
        }

        /// <summary>
        /// 获取商品详情 返回销售价最低的sku
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SumPriceLowest/GetDetail")]
        public ResponseModel<GetProductDTO> GetDetailForSumPriceLowest(GetDetailRequest request) {
            return ProductService.GetInstance.GetDetailForSumPriceLowest(request);
        }

        /// <summary>
        /// 获取商品 活动价格
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Activity/Price")]
        public ResponseModel<List<GetActivityPriceDTO>> GetActivityPrice(GetActivityPriceRequest request) {
            return ProductService.GetInstance.GetActivityPrice(request);
        }

        /// <summary>
        /// 获取商品详情根据ID集合 不校验商品得状态 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetDetailList")]
        public ResponseModel<List<GetProductDetailDTO>> GetDetailList(GetProductDetailRequest request) {
            return ProductService.GetInstance.GetDetailList(request);
        }


        /// <summary>
        /// 获取商品集合（返回spu）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [Route("GetSpuList")]
        [HttpPost]
        public ResponseModel<PageBase<GetSpuListDto>> GetSpuList(GetSpuListRequest request) {
            return ProductService.GetInstance.GetSpuList(request);
        }
    }
}
