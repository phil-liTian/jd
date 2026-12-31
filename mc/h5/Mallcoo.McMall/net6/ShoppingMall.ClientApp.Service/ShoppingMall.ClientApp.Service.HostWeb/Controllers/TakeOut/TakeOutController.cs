using ShoppingMall.ClientApp.ServiceModel.Request;
using ShoppingMall.ClientApp.ServiceModel.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.Service.HostWeb.Filters;
using ShoppingMall.ClientApp.Service.Custom;
using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers.TakeOut
{
    /// <summary>
    /// 外卖项目
    /// </summary>
    [Route("TakeOut")]
    public class TakeOutController : BaseApiController
    {

        /// <summary>
        /// 获取商户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("Get/Shop")]
        public ResponseModel<GetShopForTakeOutDto> GetShop(GetTakeOutRequest request)
        {
            return ShopService.GetInstance.GetShopForTakeOut(request);
        }

        /// <summary>
        /// 获取商品列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>

        [HttpPost("Get/ProductList")]
        [CheckUserToken_NotThrow]
        public ResponseModel<List<GetProductListForTakeOutDto>> GetProductList(GetProductListForTakeOutRequest request)
        {
            return ProductService.GetInstance.GetProductListForTakeOut(request, UID);
        }

        /// <summary>
        /// 获取用户购物车
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("Get/UserCart")]
        [CheckUserToken]
        public ResponseModel<GetUserCartForTakeOutModel> GetUserCart(GetTakeOutRequest request)
        {
            return ShoppingCartService.GetInstance.GetUserCartForTakeOut(request, UID);
        }

        /// <summary>
        /// 清空购物车
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("Clear/UserCart")]
        [CheckUserToken]
        public ResponseModel ClearShoppingCart(GetTakeOutRequest request)
        {
            return ShoppingCartService.GetInstance.ClearShoppingCart(request, UID,sourceType:Enum.CartSourceType.TakeOut);
        }

        /// <summary>
        /// 添加购物车
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("Add/ShoppingCart")]
        [CheckUserToken]
        public ResponseModel AddShoppingCart(AddShoppingCartRequest request)
        {
            return ShoppingCartService.GetInstance.Add(UID, request.ShopID, request.ProductID, request.SkuID, request.Quantity, "", "", request.MallID);
        }

        /// <summary>
        /// 获取商铺优惠券信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("Get/ShopPromotion")]
        public ResponseModel<GetShopPromotionDto> GetShopPromotion(GetTakeOutRequest request)
        {
            return ShopService.GetInstance.GetShopPromotion(request);
        }

        /// <summary>
        /// 更新购物车的商品数量
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("Update/Cart/Qty")]
        [CheckUserToken]
        public ResponseModel<int> UpdateQtyShoppingCart(UpdateQtyShoppingCartRequest request)
        {
            return ShoppingCartService.GetInstance.UpdateQty(request, UID);
        }

        /// <summary>
        /// 获取商品自提预约时段
        /// </summary>
        /// <returns></returns>
        [HttpPost("product/GetPickUpTimeList")]
        public ResponseModel<List<GetPickUpTimeListDto>> GetPickUpTimeList(GetPickUpTimeListForTakeOutRequest request)
        {
            return ProductService.GetInstance.GetPickUpTimeList(request);
        }

        /// <summary>
        /// 获取商户列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("shop/list")]
        public ResponseModel<List<GetShopListForTakeOutDto>> GetShopList(GetTakeOutListRequest request) {

            return ShopService.GetInstance.GetShopListForTakeOut(request);
        }
    }
}
