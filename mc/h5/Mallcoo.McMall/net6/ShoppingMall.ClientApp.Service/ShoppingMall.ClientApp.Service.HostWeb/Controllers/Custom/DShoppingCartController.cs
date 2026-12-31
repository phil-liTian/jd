using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.Service.Custom;
using ShoppingMall.ClientApp.Service.HostWeb.Filters;
using ShoppingMall.ClientApp.ServiceModel.Custom.Request;
using ShoppingMall.ClientApp.ServiceModel.Custom.Response;
using System.Web.Http;
using Newtonsoft.Json.Linq;
using System;
using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers.Custom
{
    /// <summary>
    /// 定制购物车相关
    /// </summary>
    [Route("[controller]/[action]")]
    public class DShoppingCartController : BaseApiController
    {
        private DShoppingCartService dShoppingCartService;

        public DShoppingCartController()
        {
            dShoppingCartService = new DShoppingCartService();
        }

        /// <summary>
        /// 添加商品到购物车
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel AddShoppingCart(AddShoppingCartRequest request)
        {
            return dShoppingCartService.Add(UID, request.SID, request.ProductId, request.PropertyValueIds
                , request.Quantity, MallID, request.WineLabelID, request.WineLabelBackID, request.WineWishID
                , request.WishTitle, request.WTFont, request.WishContent, request.WCFont,request.WCFontSize
                , request.TitleImg, request.ContentImg
                , request.ActID, request.DistributCode,
                false, request.TitleConfigID,request.TitleTemplateID);
        }

        /// <summary>
        /// 修改购物车接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel UpdateShoppingCart(UpdShoppingCartRequest request)
        {
            return dShoppingCartService.Update(UID, MallID, request);
        }

        ///暂时没有用到 先注释
        /// <summary>
        /// 添加商品到购物车
        /// 用于再来一单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        //[CheckUserToken]
        //[HttpPost]
        //public ResponseModel AddShoppingCartBatch(AddShoppingCartBatchRequest request)
        //{
        //    ResponseModel response = new ResponseModel();
        //    try
        //    {
        //        foreach (var item in request.Items)
        //        {
        //            var addResponse = dShoppingCartService.Add(UID, request.SID, item.ProductId, item.PropertyValueIds, item.Quantity,MallID, item.WineLabelID, item.WineLabelBackID, item.WineWishID, item.WishTitle, item.WTFont, item.WishContent, item.WCFont, item.ActID, true);

        //            if (addResponse.Code != ShoppingMall.ClientApp.Code.CodeEnum.Success)
        //            {
        //                return addResponse;
        //            }
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        response.Code = ShoppingMall.ClientApp.Code.CodeEnum.Error;
        //        response.Message = "选购商品信息错误";
        //        return response;
        //    }
        //    return response;
        //}

        /// <summary>
        /// 获取用户购物车
        /// </summary>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<DShoppingCartResponse> GetListShoppingCart()
        {
            var shoppingCart = dShoppingCartService.GetShoppingCartModelList(UID, MallID);
            ResponseModel<DShoppingCartResponse> result = new ResponseModel<DShoppingCartResponse>(shoppingCart);
            return result;
        }

        /// <summary>
        /// 更新购物车的商品数量
        /// </summary>
        /// <param name="id"></param>
        /// <param name="quantity"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<int> UpdateQuantity(long id, int quantity, long actID)
        {
            return dShoppingCartService.UpdateQuantity(MallID, UID, id, quantity, actID);
        }

        /// <summary>
        /// 删除购物车中选中商品
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel DeleteShoppingCart(string ids)
        {
            return dShoppingCartService.UpdateStatus(UID, ids);
        }

        /// <summary>
        /// 获取购物车明细（预览页）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<GetDCartPreDataModel> GetCartDetail(GetCartDetailRequest request)
        {
            return dShoppingCartService.GetCartDetail(request.CartID, request.MallID, UID);
        }

        /// <summary>
        /// 实时获取勾选购物车商品价格
        /// </summary>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<GetCartProductPriceModel> GetCartProductPrice(GetCartProductPriceRequest request)
        {
            return dShoppingCartService.GetCartProductPrice(request.MallID, UID, request.CartIds);
        }



        /// <summary>
        /// 获取用户购物车
        /// </summary>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<DShoppingCartResponse> GetShoppingCartList()
        {
            var shoppingCart = dShoppingCartService.GetShoppingCartModelList(UID, MallID,true);
            ResponseModel<DShoppingCartResponse> result = new ResponseModel<DShoppingCartResponse>(shoppingCart);
            return result;
        }


        /// <summary>
        /// 添加商品到购物车
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel AddCart(AddShoppingCartRequest request)
        {
           
            return dShoppingCartService.Save(UID, request.SID, request.ProductId, request.PropertyValueIds
                , request.Quantity, MallID, request.WineLabelID, request.WineLabelBackID, request.WineWishID
                , request.WishTitle, request.WTFont, request.WishContent, request.WCFont, request.WCFontSize
                , request.TitleImg, request.ContentImg
                , request.ActID, request.DistributCode,
                false, request.TitleConfigID, request.TitleTemplateID,request.WCTextAlign,request.WCVerticalAlign,request.IsWordHand);
        }


        /// <summary>
        /// 修改购物车接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel UpdateCart(UpdShoppingCartRequest request)
        {
            
            return dShoppingCartService.UpdateSave(UID, MallID, request);
        }

    }
}
