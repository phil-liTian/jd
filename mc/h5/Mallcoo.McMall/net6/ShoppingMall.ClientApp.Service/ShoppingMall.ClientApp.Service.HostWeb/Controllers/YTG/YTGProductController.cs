using Microsoft.AspNetCore.Mvc;
using ShoppingMall.ClientApp.Service.YTG;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.YTG.Request;
using ShoppingMall.ClientApp.ServiceModel.YTG.Response;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers.YTG
{
    /// <summary>
    /// 颐堤港定制 商品
    /// </summary>
    [Route("")]
    public class YTGProductController : BaseApiController
    {

        /// <summary>
        ///  根据人气获取商品列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("ytg/product/hot/list")]
        public ResponseModel<List<YtgGetProductListModel>> GetProductBySale(YtgGetProductRequest request)
        {
            return YTGProductService.GetInstance.GetProducts(request, 401);
        }

        /// <summary>
        ///  根据上新获取商品列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("ytg/product/new/list")]
        public ResponseModel<List<YtgGetProductListModel>> GetProductByNew(YtgGetProductRequest request)
        {
            return YTGProductService.GetInstance.GetProducts(request, 101);
        }

        /// <summary>
        /// 获取店铺商品
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("ytg/shop/product/list")]
        public ResponseModel<List<YtgGetShopProductModel>> GetShopProduct(YtgGetShopProductRequest request)
        {
            return YTGProductService.GetInstance.GetShopProduct(request);
        }

    }
}
