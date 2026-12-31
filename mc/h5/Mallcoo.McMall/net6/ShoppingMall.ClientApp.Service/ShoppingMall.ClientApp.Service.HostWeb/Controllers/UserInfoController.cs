using Mc.Util;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.Code;
using ShoppingMall.ClientApp.Service.HostWeb.Filters;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Product;
using ShoppingMall.ClientApp.ServiceModel.Request;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers
{
    /// <summary>
    /// 用户相关信息（例如收货地址、发票等）
    /// </summary>
    [Route("[controller]/[action]")]
    public class UserInfoController : BaseApiController
    {
        private UserInfoService userInfoService;
        private ShoppingCartService shoppingCartService;
        private MallConfigService mallConfigService;
        public UserInfoController()
        {
            userInfoService = new UserInfoService();
            shoppingCartService = new ShoppingCartService();
            mallConfigService = new MallConfigService();
        }

        #region 收货地址
        /// <summary>
        /// 收货地址列表
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<UserAddressResponse> GetUserAddressList()
        {
            var data = userInfoService.GetUserAddressList(UID);
            ResponseModel<UserAddressResponse> result = new ResponseModel<UserAddressResponse>(data);
            return result;
        }

        /// <summary>
        /// 添加收货地址
        /// </summary>
        /// <param name="addSModel"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<long> AddUserAddress(long id, string userName, string mobile, string zipcode, int provinceId, int cityId,
            int districtId, string address, bool isFrequent, int? townId = 0)
        {
            UserAddressSModel addSModel = new UserAddressSModel();
            addSModel.ID = id;
            addSModel.UserName = userName;
            addSModel.Mobile = mobile;
            addSModel.ZipCode = zipcode;
            addSModel.ProvinceID = provinceId;
            addSModel.CityID = cityId;
            addSModel.DistrictID = districtId;
            addSModel.TownID = townId ?? 0;
            addSModel.Address = address;
            addSModel.IsFrequent = isFrequent;
            addSModel.IsValid = true;
            addSModel.UID = UID;
            return userInfoService.AddOrUpdateUserAddress(addSModel);
        }

        /// <summary>
        /// 删除一条收货地址
        /// </summary>
        /// <param name="addrId">收货地址主键</param>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel DeleteById(long addrId)
        {
            return userInfoService.DeleteById(UID, addrId);
        }

        /// <summary>
        /// 编辑收货地址
        /// </summary>
        /// <param name="uid">用户UID</param>
        /// <param name="postData">收货地址实体的json字符串</param>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel UpdateById(string postData)
        {
            return userInfoService.UpdateById(UID, postData, MallID);
        }

        /// <summary>
        /// 设置默认收货地址
        /// </summary>
        /// <param name="addrId">收货地址主键</param>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel SetDefault(long addrId)
        {
            return userInfoService.SetDefault(addrId, UID);
        }

        /// <summary>
        /// 根据用户id和主键id获取其对应的用户收货地址实体
        /// </summary>
        /// <param name="addrId">主键id</param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public ResponseModel<UserAddressForEditResponse> GetByUidAndId(long addrId)
        {
            return userInfoService.GetByUidAndId(UID, addrId);
        }

        #endregion

        #region 用户评价
        /// <summary>
        /// 用户评价
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public ResponseModel<UserEvaluateResponse> GetUserEvaluateList(long uid)
        {
            return userInfoService.GetUserEvaluateList(uid);
        }
        #endregion

        #region 购物车

        #region 一键清理购物车中失效的商品
        /// <summary>
        /// 一键清理购物车中失效的商品
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel OneClearFail()
        {
            return shoppingCartService.OneClearFail(MallID, UID);
        }
        #endregion

        #region 获取购物车
        #region 获取用户购物车
        /// <summary>
        /// 获取用户购物车
        /// </summary>
        /// <param name="supportSeckill">true|支持秒杀功能，false|不支持秒杀功能（兼容旧版本小程序及h5）</param>
        /// <param name="platform">来源  默认0 </param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<ShoppingCartResponse> GetListShoppingCart(bool supportSeckill = false, DeliveryChannelType platform = 0)
        {
            var shoppingCart = shoppingCartService.GetShoppingCartModelListExt(UID, MallID, supportSeckill,Enum.CartSourceType.Normal, platform);
            ResponseModel<ShoppingCartResponse> result = new ResponseModel<ShoppingCartResponse>(shoppingCart);
            return result;
        }

        /// <summary>
        /// 获取用户购物车
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<ShoppingCartResponse> GetShoppingCart(UserLocalModel request) {
            var shoppingCart = shoppingCartService.GetShoppingCartModelListExt(UID, MallID, true,request:request);
            ResponseModel<ShoppingCartResponse> result = new ResponseModel<ShoppingCartResponse>(shoppingCart);
            return result;
        }
        #endregion

        #region 获取用户购物车列表
        /// <summary>
        /// 根据用户、商品ID 及 商品属性 获取该用户在该商品下单的购物车列表
        /// </summary>
        /// <param name="productId"></param>
        /// <param name="propertyValueIds"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<long> GetShoppingCartListCountByWhere(long productId, string propertyValueIds)
        {
            var shoppingCart = shoppingCartService.GetListCount(UID, MallID, productId, propertyValueIds,Enum.CartSourceType.Normal);
            ResponseModel<long> result = new ResponseModel<long>(shoppingCart);
            return result;
        }
        #endregion

        #region 购物车数量
        /// <summary>
        /// 购物车数量
        /// </summary>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<long> GetShoppingCartCount()
        {
            var count = shoppingCartService.ItemCount(MallID, UID,Enum.CartSourceType.Normal);
            ResponseModel<long> result = new ResponseModel<long>() { Data = count };
            return result;
        }
        #endregion
        #endregion

        #region 添加商品到购物车
        /// <summary>
        /// 添加商品到购物车
        /// </summary>
        /// <param name="shopId">商户ID</param>
        /// <param name="productId">商品ID</param>
        /// <param name="propertyValueIds">规格id组合| 123,231</param>
        /// <param name="quantity">数量</param>
        /// <param name="backupfield1">备用字段1</param>
        /// <param name="backupfield2">备用字段2</param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel AddShoppingCart(long sid, long productId, string propertyValueIds, int quantity, string backupfield1 = null, string backupfield2 = null, string DistributerNo = null, long? DAID = 0, string channelCode = "")
        {
            return shoppingCartService.Add(UID, sid, productId, propertyValueIds, quantity, backupfield1, backupfield2, MallID, false, DistributerNo, DAID??0, channelCode);
        }

        /// <summary>
        /// 添加商品到购物车
        /// </summary>
        /// <param name="shopId">商户ID</param>
        /// <param name="productId">商品ID</param>
        /// <param name="propertyValueIds">规格id组合| 123,231</param>
        /// <param name="quantity">数量</param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel AddShoppingCartBatch(long sid, string itemsStr)
        {
            ResponseModel response = new ResponseModel();
            try
            {
                JArray jArray = JArray.Parse(itemsStr);
                foreach (var jToken in jArray)
                {
                    var ProductId = jToken.Value<long>("productId");
                    var PropertyValueIds = jToken.Value<string>("propertyValueIds");
                    var Quantity = jToken.Value<int>("quantity");
                    var backupfield1 = jToken.Value<string>("backupfield1");
                    var backupfield2 = jToken.Value<string>("backupfield2");

                    var addResponse = shoppingCartService.Add(UID, sid, ProductId, PropertyValueIds, Quantity, backupfield1, backupfield2, MallID, true);

                    if (addResponse.Code != CodeEnum.Success)
                    {
                        return addResponse;
                    }
                }
            }
            catch (Exception ex)
            {
                response.Code = CodeEnum.Error;
                response.Message = "选购商品信息错误";
                return response;
            }
            return response;
        }

        #endregion

        #region 更新购物车中的商品规格
        /// <summary>
        /// 更新购物车中的商品规格
        /// </summary>
        /// <param name="shopID">商户ID</param>
        /// <param name="productID">商品ID</param>
        /// <param name="id">购物车中数据主键ID</param>
        /// <param name="propertyValueIds">选择规格ID</param>
        /// <param name="quantity">要更改的数量</param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel UpdateSku(long shopID, long productID, long id, string propertyValueIds, int quantity)
        {
            return shoppingCartService.UpdateSku(MallID, shopID, productID, id, UID, propertyValueIds, quantity);
        }
        #endregion

        #region 更新购物车的商品数量
        /// <summary>
        /// 更新购物车的商品数量
        /// </summary>
        /// <param name="id"></param>
        /// <param name="quantity"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<int> UpdateQuantityShoppingCart(long id, int quantity)
        {
            return shoppingCartService.UpdateQuantity(MallID, UID, id, quantity);
        }
        #endregion

        #region 删除购物车中选中商品
        /// <summary>
        /// 删除购物车中选中商品
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel DeleteShoppingCart(string ids)
        {
            return shoppingCartService.UpdateStatus(UID, ids);
        }
        #endregion
        #endregion 

        #region 发票信息

        /// <summary>
        /// 获取发票信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Obsolete]
        public ResponseModel<InvoiceForOrderConfirmResponse> Invoice()
        {
            return userInfoService.Invoice();
        }

        #endregion

        #region 用户信息

        /// <summary>
        /// 获取用户基本信息（包括积分）
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<UserResponse> GetUserAndBonus()
        {
            var response = userInfoService.GetUserAndBonus(UID, MallID);
            return response;
        }

        #endregion

        #region 兑换积分及兑换码

        /// <summary>
        /// 获取积分兑换说明
        /// </summary>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        [Obsolete]
        public ResponseModel<string> GetBonusText()
        {
            ResponseModel<string> response = new ResponseModel<string>();
            var mallConfigResponse = mallConfigService.GetByMallID(MallID);
            var mallConfig = mallConfigResponse.Data;
            if (mallConfig != null && !string.IsNullOrEmpty(mallConfig.BonusText))
            {
                response.Data = mallConfig.BonusText.Replace("\r\n", "<br />");
            }
            return response;
        }

        /// <summary>
        /// 获取兑换码说明
        /// </summary>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        [Obsolete]
        public ResponseModel<string> GetRedeemCodeText()
        {
            ResponseModel<string> response = new ResponseModel<string>();
            var mallConfigResponse = mallConfigService.GetByMallID(MallID);
            var mallConfig = mallConfigResponse.Data;
            if (mallConfig != null)
            {
                response.Data = mallConfig.RedeemCodeText;
            }
            return response;
        }

        /// <summary>
        /// 良币兑换
        /// 将各个大悦城的会员积分兑换为良食局对应良币
        /// </summary>
        /// <param name="maId">用户选择的商场ID</param>
        /// <param name="Strbonus">兑换良币消耗的积分</param>
        ///// <returns></returns>
        //[CheckUserToken]
        //[HttpPost]
        //public ResponseModel<long> LiangExchange(long maId, decimal Strbonus)
        //{
        //    ResponseModel<long> response = null;
        //    if (maId == MallID)
        //    {
        //        response = new ResponseModel<long>();
        //        response.Code = CodeEnum.Error;
        //        response.Message = "不能选择同一个商场去兑换";
        //    }
        //    else
        //    {
        //        response = userInfoService.LiangExchange(MallID, maId, UID, Strbonus);
        //    }
        //    return response;
        //}

        #endregion

        #region 积分明细

        /// <summary>
        /// 获取用户的积分明细
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="uid"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        [Obsolete]
        public ResponseModel<BonusHistoryResponse> GetBonusHistoryList(int pageIndex = 1, int pageSize = 10)
        {
            return userInfoService.GetBonusHistoryList(MallID, UID, pageIndex, pageSize);
        }

        #endregion

        #region 清关信息
        /// <summary>
        /// 根据用户ID获取其对应的清关信息
        /// </summary>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<CustomClearanceInfoSModel> GetCustomClearanceInfoByUid()
        {
            var response = userInfoService.GetCustomClearanceInfoByUid(UID);
            return response;
        }
        #endregion


        #region 商品开售提醒登记

        /// <summary>
        /// 商品开售提醒登记
        /// </summary>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel ProductSaleRemind(long productId, string msgAuthApplyId = "")
        {
            return userInfoService.ProductSaleRemind(UID, productId, msgAuthApplyId);
        }

        /// <summary>
        /// 商品开售提醒登记取消
        /// </summary>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel ProductSaleRemindCancel(long productId)
        {
            return userInfoService.ProductSaleRemindCancel(UID, productId);
        }
        #endregion

        #region 发票相关

        /// <summary>
        /// 用户保存发票信息
        /// </summary>
        /// <param name="userInvoice"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<UserInvoiceResponse> SaveInvoice(UserInvoiceRequest userInvoice)
        {
            return userInfoService.SaveInvoice(userInvoice, userInvoice.BCOrderTradeId, UID, MallID);
        }

        /// <summary>
        ///获取用的发票信息
        /// </summary>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<UserInvoiceResponse> GetUserInvoice()
        {
            return userInfoService.GetUserInvoice(UID, MallID);
        }
        #endregion


        /// <summary>
        /// 获取用户分享的映射关系
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public ResponseModel<UserShareDTO> GetUserNo()
        {
            if (MallID == 0 || UID == 0)
            {
                return new ResponseModel<UserShareDTO>();
            }
            return userInfoService.GetUserNo(MallID, UID);
        }

        #region 更新用户地址

        /// <summary>
        /// 编辑收货地址
        /// </summary>
        /// <param name="addressResponse"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel UpdateAddress(AddressRequest addressResponse)
        {
            return userInfoService.UpdateById(UID, addressResponse, MallID);
        }

        /// <summary>
        /// 添加收货地址
        /// </summary>
        /// <param name="addSModel"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<long> AddAddress(AddressRequest response)
        {
            if (response == null)
            {
                return new ResponseModel<long> { Code = CodeEnum.Error, Message = "参数错误" };
            }
            UserAddressSModel addSModel = ModelConverter.ConvertObject<AddressRequest, UserAddressSModel>(response);
            addSModel.UID = UID;
            addSModel.IsValid = true;
            return userInfoService.AddOrUpdateUserAddress(addSModel);
        }
        #endregion


        /// <summary>
        /// 获取用户邀请记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public ResponseModel<GetInviteRecordDto> InviteRecord(GetInviteRecordRequest request)
        {
            return userInfoService.GetInviteRecord(MallID, UID, request);
        }
    }
}