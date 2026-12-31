using Mc.ClientUser.Service.ContractModel;
using Mc.Gift.ClientApp.API.HostWeb.Util;
using Mc.Gift.ClientApp.ContractModel;
using Mc.Gift.ClientApp.Service;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.Mobile.API.Util.Filters;
using Mc.PayCenter.Protocol.Std;
using Microsoft.AspNetCore.Mvc;
using ConfigurationManager = Mallcoo.AspNetCore.ConfigurationManager;

namespace Mc.Gift.ClientApp.API.HostCore.Controllers
{
    public class GiftManagerController : BaseApiController
    {
        private GiftMangerService _giftMangerService;
        public GiftManagerController(GiftMangerService giftMangerService) {

            this._giftMangerService = giftMangerService;
        }
        private string Custom_GiftList_ComputePrice = ConfigurationManager.AppSettings["Custom_GiftList_ComputePrice"];

        #region 礼品分类管理
        /// <summary>
        /// 礼品分类列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<GiftCategoryResponse> GetGiftCategoryList(GiftCategoryRequest request)
        {
            return await _giftMangerService.GetGiftCategoryList(request);
        }
        #endregion

        #region 推荐位展示
        /// <summary>
        /// 推荐位展示
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FocusPhotoModelResponse> GetFocusPhotoList(FocusPhotoModelRequest request)
        {
            var res = await _giftMangerService.GetFocusPhotoList(request);
            if (res.Code == 1)
            {
                //#region 龙湖定制开发
                //var configSpec = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new Custom.ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest
                //{
                //    MallID = (Util.Config.EnvironmentType == "2" ? 10534 : 10008),
                //    ConfigKey = "Custom-Gift-MallIDS"
                //});
                //if (configSpec.Code == 1 && !string.IsNullOrEmpty(configSpec.Data?.ConfigValue))
                //{
                //    var mids = configSpec.Data.ConfigValue.Replace("，", ",").Split(',').ToList();
                //    if (mids.Contains(request.MallID.ToString()))
                //    {
                //        res.IsCustom = true;
                //    }
                //}
                //#endregion
            }
            return res;
        }
        #endregion

        #region 礼品展示
        /// <summary>
        /// 礼品列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(IsThrowException = false)]
        public async Task<GiftInfoListResponse> GetGiftInfoList(GiftInfoListRequest request)
        {
            request.UID = UID;
            try
            {
                if (!string.IsNullOrEmpty(Custom_GiftList_ComputePrice) && Custom_GiftList_ComputePrice.Split(",").ToList().Exists(item => item.Equals(request.MallID.ToString()))) {
                    return await _giftMangerService.GetGiftInfoListByComputePrice(request);
                }
            }
            catch (Exception)
            {

            }
            return await _giftMangerService.GetGiftInfoList(request);
        }
        /// <summary>
        /// 礼品列表 V2
        /// 支持分页、排序（0=默认 1=最新 2=人气 3=积分↓ 4=积分↑）、
        /// 专享过滤（ExclusiveLevels：-1=业主专享 -2=办公专享 正整数=付费会员卡等级ID，支持多传）、
        /// 我可兑换（CanExchange=1）、多分类查询（CategoryIDs）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(IsThrowException = false)]
        public async Task<GiftInfoListResponse> GetGiftInfoListV2(GiftInfoListV2Request request)
        {
            request.UID = UID;
            return await _giftMangerService.GetGiftInfoListV2(request);
        }

        /// <summary>
        /// 详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(IsThrowException = false)]
        public async Task<GiftInfoDetailResponse> GetGiftInfoDetail(GiftInfoDetailRequest request)
        {
            request.UID = UID > 0 ? UID : request.UID;
            return await _giftMangerService.GetGiftInfoDetail(request);
        }
        /// <summary>
        /// 礼品列表（用于大屏）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(IsThrowException = false)]
        public async Task<GiftInfoListForScreenResponse> GetGiftInfoListForScreen(GiftInfoListForScreenRequest request)
        {
            request.UID = UID;
            return await _giftMangerService.GetGiftInfoListForScreen(request);
        }

        /// <summary>
        /// 礼品搜索
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GiftAndCouponListResponse> GetGiftAndCouponList(GiftListRequest request)
        {
            return await _giftMangerService.GetGiftAndCouponList(request);
        }
        #endregion

        #region 优惠价信息
        /// <summary>
        /// 优惠价信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GiftDiscountPriceResponse> GetDiscountPrices(GiftInfoDetailRequest request)
        {
            return await _giftMangerService.GetDiscountPrices(request);
        }
        #endregion

        #region 礼品兑换
        /// <summary>
        /// 礼品兑换预判断
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Gift.ClientApp.ContractModel.ResponseModel> CheckForExchangeGift(CheckForExchangeGiftRequest request)
        {
            request.UID = UID;
            return await _giftMangerService.CheckForExchangeGift(request);
        }
        /// <summary>
        /// 礼品兑换
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ExchangeResponse> DoExchange(ExchangeRequest request)
        {
            request.UID = UID;
            return await _giftMangerService.ExchangeGiftForUser(request);
        }

        /// <summary>
        /// 礼品兑换
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ExchangeResponse> DoExchange_Encrypt(ExchangeRequest request)
        {
            request.UID = UID;
            if (request.Express!=null&&!string.IsNullOrEmpty(request.Express.Mobile)) {
                request.Express.Mobile=request.Express.Mobile.Decrypt();
            }
            return await _giftMangerService.ExchangeGiftForUser(request);
        }
        /// <summary>
        /// 礼品兑换
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ExchangeResponse> DoExchange_Open(ExchangeRequest request)
        {
            if (request.UID == 0)
            {
                return new ExchangeResponse()
                {
                    Code = 0,
                    Message = "未传入用户Id"
                };
            }
            return await _giftMangerService.ExchangeGift(request);
        }

        /// <summary>
        /// 客服台兑礼
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ExchangeResponse> DoExchangeForMp(ExchangeRequest request)
        {
            return await _giftMangerService.ExchangeGift(request, true);
        }

        ///// <summary>
        ///// 口碑兑礼
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public async Task<ExchangeResponse> DoKouBeiExchange(ExchangeRequest request)
        //{
        //    return await giftMangerService.ExchangeKouBeiGift(request);
        //}
        #endregion

        #region 查询会员信息
        [HttpPost]
        [CheckUserToken]
        public async Task<MallCardGetResponse> GetMallCard(MallCardGetRequest request)
        {
            request.UserID = UID;
            try
            {
                var mallcard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(request);
                return mallcard;
            }
            catch
            {
                return new MallCardGetResponse
                {
                    Code = -909,
                    Message = "系统服务繁忙"
                };
            }
        }
        #endregion

        #region 兑换记录
        /// <summary>
        /// 兑换记录列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ExchangeRecordListResponse> GetExchangeRecordList(ExchangeRecordListRequest request)
        {
            request.UID = UID;
            return await _giftMangerService.GetExchangeRecordList(request);
        }

        /// <summary>
        /// 兑换记录详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ExchangeRecordDetailResponse> GetExchangeRecord(ExchangeRecordDetailRequest request)
        {
            request.UID = UID;
            return await _giftMangerService.GetExchangeRecord(request);
        }


        /// <summary>
        /// 兑换记录列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GiftOrderListResponse> GetGiftOrderList(GiftOrderListRequest request)
        {
            request.UID = UID;
            return await _giftMangerService.GetGiftOrderList(request);
        }

        /// <summary>
        /// 兑换记录列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MallGiftOrderListResponse> GetMallGiftOrderList(MallGiftOrderListRequest request)
        {
            return await _giftMangerService.GetMallGiftOrderList(request);
        }

        /// <summary>
        /// 兑换记录详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GiftOrderDetailResponse> GiftOrderDetail(GiftOrderDetailRequest request)
        {
            request.UID = UID;
            var res = await _giftMangerService.GetGiftOrderDetail(request);
            return res;
        }

        /// <summary>
        /// 兑换记录详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GiftOrderDetailResponse> GiftOrderDetail_Encrypt(GiftOrderDetailRequest request)
        {
            request.UID = UID;
            var res = await _giftMangerService.GetGiftOrderDetail(request);
            if (res.Data!=null&&!string.IsNullOrEmpty(res.Data.ShippingMobile)) {
                res.Data.ShippingMobile = res.Data.ShippingMobile.Encrypt();
            }
            return res;
        }
        #endregion

        #region 到货通知
        [HttpPost]
        [CheckUserToken]
        public async Task<ContractModel.ResponseModel<bool>> ArrivalNotice(ArrivalNoticeRequest request)
        {
            request.UID = UID;
            return await _giftMangerService.ArrivalNotice(request);
        }
        #endregion

        #region 礼品现金支付回调接口
        /// <summary>
        /// 支付中心支付成功回调
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> PayGiftOrderNotifyByPayCenter(AppPayNotify notify)
        {
            Raven.Rpc.IContractModel.ResponseModel<int> result = new Raven.Rpc.IContractModel.ResponseModel<int>() { Code = 1 };
            if (notify == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await _giftMangerService.PayGiftOrderNotify(notify.OrderNo, (double)notify.Amount, notify.TransactionId, notify.PaymentTime,
                notify.PayChannel);
            return result;
        }

        /// <summary>
        /// 支付中心退款成功回调
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> RefundCallBackByPayCenter(AppRefundNotify notify)
        {
            Raven.Rpc.IContractModel.ResponseModel<int> result = new Raven.Rpc.IContractModel.ResponseModel<int>() { Code = 1 };
            if (notify == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await _giftMangerService.RefundCallBackByPayCenter(notify);
            return result;
        }
        #endregion

        #region 支付单详情查询
        [HttpPost]
        [CheckUserToken]
        public async Task<GiftPayOrderResponse> GetGiftPayOrder(GiftPayOrderResquest request)
        {
            request.UID = UID;
            return await _giftMangerService.GetGiftPayOrder(request);
        }
        #endregion


        /// <summary>
        /// 取消订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ContractModel.ResponseModel<bool>> CancelGiftOrder(GiftOrderDetailRequest request)
        {
            request.UID = UID;
            return await _giftMangerService.CancelGiftOrder(request);
        }

        /// <summary>
        /// 是否是龙湖定制
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public ContractModel.ResponseModel<bool> IsLHCustom(CommonModelRequest request)
        {
            #region 龙湖定制开发
            //var configSpec = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new Custom.ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest
            //{
            //    MallID = (Util.Config.EnvironmentType == "2" ? 10534 : 10008),
            //    ConfigKey = "Custom-Gift-MallIDS"
            //});
            //if (configSpec.Code == 1 && !string.IsNullOrEmpty(configSpec.Data?.ConfigValue))
            //{
            //    var mids = configSpec.Data.ConfigValue.Replace("，", ",").Split(',').ToList();
            //    if (mids.Contains(request.MallID.ToString()))
            //    {
            //        return new Service.ContractModel.ResponseModel<bool>
            //        {
            //            Code = 1,
            //            Data = true
            //        };
            //    }
            //}
            return new ContractModel.ResponseModel<bool>
            {
                Code = 1,
                Data = false
            };
            #endregion
        }

        /// <summary>
        /// 是否开通混合支付
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ContractModel.ResponseModel<bool>> IsOpenMixPay(CommonModelRequest request)
        {
            return await _giftMangerService.IsOpenMixPay(request.MallID);
        }


        //#region 口碑接口
        ///// <summary>
        ///// 详情
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public async Task<GiftInfoDetailResponse> GetKouBeiGiftInfoDetail(GiftInfoDetailRequest request)
        //{
        //    return await giftMangerService.GetKouBeiGiftInfoDetail(request);
        //}
        //#endregion
        #region 地址管理
        [HttpPost]
        [CheckUserToken]
        public async Task<ShippingAddressResponse> GetDefaultShippingAddress()
        {
            return await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetDefaultShippingAddresAsync(new ShippingAddressRequest
            {
                UID = UID
            });
        }


        [HttpPost]
        [CheckUserToken]
        public async Task<ShippingAddressResponse> GetDefaultShippingAddress_Encrypt()
        {
            var result=await  GetDefaultShippingAddress();
            if (result.Data!=null&&!string.IsNullOrEmpty(result.Data.Mobile)) {
                result.Data.Mobile = result.Data.Mobile.Encrypt();
            }
            return result;
        }
        #endregion

        //[HttpPost]
        //public async Task<ContractModel.ResponseModel<string>> getCustomCouponList(CommonModelRequest request)
        //{
        //    #region 龙湖定制开发
        //    var configSpec = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new Custom.ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest
        //    {
        //        MallID = request.MallID,
        //        ConfigKey = "Custom-Gift-Coupon-List"
        //    });
        //    if (configSpec.Code == 1 && !string.IsNullOrEmpty(configSpec.Data?.ConfigValue))
        //    {

        //        return new Service.ContractModel.ResponseModel<string>
        //        {
        //            Code = 1,
        //            Data = configSpec.Data.ConfigValue
        //        };
        //    }
        //    return new Service.ContractModel.ResponseModel<string>
        //    {
        //        Code = 0,
        //        Data = ""
        //    };
        //    #endregion
        //}

        /// <summary>
        /// 根据礼品Id集合获取礼品信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GiftInfoListByGiftInfoIdLstResponse> GetGiftInfosByGiftInfoIdLst(GiftInfoListByGiftInfoIdLstRequest request)
        {
            return await _giftMangerService.GetGiftInfosByGiftInfoIdLst(request);
        }

        /// <summary>
        /// 根据订单号和UID查询订单支付金额
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetGiftOrderResponse> GetGiftOrderAmountByOrderNoAsync(GetGiftOrderRequest request)
        {
            return await _giftMangerService.GetGiftOrderAmountByOrderNoAsync(request);
        }
        /// <summary>
        /// 获取分享信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ContractModel.ResponseModel<ShareContentModel>> GetShareContent(BaseMallIDRequest request)
        {
            return await _giftMangerService.GetShareContent(request);
        }
        #region  消息中心2.0
        /// <summary>
        /// 写入订阅授权的Id
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ContractModel.ResponseModel<bool>> AuthApply(AuthApplyRequest request)
        {
            request.UID = UID;
            return await _giftMangerService.AuthApply(request);
        }
        #endregion
        /// <summary>
        /// 根据refID获取礼品订单信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GiftOrderDetailResponse> GiftOrderDetailByRefID(GiftOrderDetailByRefIDRequest request)
        {
            return await _giftMangerService.GiftOrderDetailByRefID(request);
        }

        #region 兑换数量
        /// <summary>
        /// 获取订单数量
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ContractModel.ResponseModel<long>> GetGiftOrderCount(BaseMallIDRequest request)
        {
            return await _giftMangerService.GetGiftOrderCount(request.MallID, UID);
        }

        #endregion

        #region 刷数据
        ///// <summary>
        ///// 更新库存
        ///// </summary>
        ///// <returns></returns>
        //[HttpPost]
        //public async Task<Mc.Gift.ClientApp.Service.ContractModel.ResponseModel<long>> UpdateGift(GiftInfoDetailRequest request) 
        //{
        //    return await giftMangerService.UpdateGift(request);
        //}

        [HttpPost]
        public async Task<ContractModel.ResponseModel<List<long?>>> getMPGiftUseNowMallId(Raven.Rpc.IContractModel.RequestModel request)
        {

            return await _giftMangerService.getMPGiftUseNowMallId(request);
        }
        #endregion

        #region  退款
        /// <summary>
        /// 申请退款
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ContractModel.ResponseModel<BaseRefundOrderModel>> RefundOrder(RefundOrderRequest request)
        {
            return await _giftMangerService.RefundOrder(request, UID);
        }
        /// <summary>
        /// 退单详情
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ContractModel.ResponseModel<RefundOrderModel>> GetRefundOrder(IdRequest request)
        {
            return await _giftMangerService.GetRefundOrder(request, UID);
        }
        /// <summary>
        /// 取消退款
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ContractModel.ResponseModel> CancelRefund(IdRequest request)
        {
            return await _giftMangerService.CancelRefund(request, UID);
        }
        /// <summary>
        /// 重新申请退款单
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ContractModel.ResponseModel<BaseRefundOrderModel>> ReapplyRefundOrder(IdRequest request)
        {
            return await _giftMangerService.ReapplyRefundOrder(request, UID);
        }
        /// <summary>
        /// 审核退款单
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ContractModel.ResponseModel> AuditRefund(AuditRefundRequest request)
        {
            return await _giftMangerService.AuditRefund(request);
        }

        /// <summary>
        /// 随机退JOb
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ContractModel.ResponseModel AutomaticRefundJob()
        {
            return _giftMangerService.AutomaticRefundJob();
        }
        #endregion

        #region  客户端
        /// <summary>
        /// 礼品列表(用于客户端)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>

        [HttpPost]
        public async Task<GiftListResponse> GetGiftList(GiftListRequest request)
        {
            return await _giftMangerService.GetGiftList(request);
        }

        /// <summary>
        /// 礼品详情(用于客户端)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>

        [HttpPost]
        public async Task<GiftDetailResponse> GetGiftDetail(GiftDetailRequest request)
        {
            return await _giftMangerService.GetGiftDetail(request);
        }
        #endregion

        #region 券过期提醒
        /// <summary>
        /// 券过期提醒
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ContractModel.ResponseModel<BaseRefundOrderModel>> CouponExpireNotify(CouponExpireNotify request)
        {
            return await _giftMangerService.CouponExpireNotify(request);
        }
        #endregion

        /// <summary>
        /// 随机退JOb(临时处理)
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ContractModel.ResponseModel<long>> AutomaticRefundJob_Temporary(AutomaticRefundJob_TemporaryRequest request)
        {
            return await _giftMangerService.AutomaticRefundJob_Temporary(request);
        }

        #region 图形验证码
        /// <summary>
        /// 获取图形验证码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ContractModel.ResponseModel<ContractModel.GetVCodeModel>> GetVCode(GetVCodeRequest request)
        {
            return await _giftMangerService.GetVCode(request);
        }
        #endregion

        #region 获取配置
        /// <summary>
        /// 获取礼品基础配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ContractModel.ResponseModel<MallGiftConfigModel>> GetGiftConfig(BaseMallIDRequest request)
        {
            return await _giftMangerService.GetGiftConfig(request);
        }
        #endregion

        #region 获取订单项
        /// <summary>
        /// 获取订单项
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<OrderItemResponse> GetOrderItem(OrderItemRequest request) {
            return await _giftMangerService.GetOrderItem(request, UID);
        }
        #endregion

        #region 刷新订单数据
        /// <summary>
        /// 获取订单项
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Gift.ClientApp.ContractModel.ResponseModel> RefreshOrder(BaseMallIDRequest request)
        {
            return await _giftMangerService.RefreshOrder(request);
        }
        #endregion

        #region
        /// <summary>
        /// 计算退款金额
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ContractModel.ResponseModel<RefundAmontModel>> GetRefundAmont(RefundAmontRequest request)
        {
            return await _giftMangerService.GetRefundAmont(request, UID);
        }
        #endregion

        #region 刷限购数据的MallID

        [HttpGet]
        public async Task<ContractModel.ResponseModel> RefreshMalIIDByExchangeStatistics(long mallId)
        {
            return await _giftMangerService.RefreshMalIIDByExchangeStatistics(mallId);
        }
        #endregion

    }
}
