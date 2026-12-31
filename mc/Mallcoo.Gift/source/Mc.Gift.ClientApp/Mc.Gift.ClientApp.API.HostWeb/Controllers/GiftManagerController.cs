using Mc.ClientUser.Service.ContractModel;
using Mc.Gift.ClientApp.API.HostCore.Filter;
using Mc.Gift.ClientApp.API.HostCore.Util;
using Mc.Gift.ClientApp.Service;
using Mc.Gift.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.PayCenter.Protocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Gift.ClientApp.API.HostCore.Controllers
{
    public class GiftManagerController : BaseApiController
    {
        private static GiftMangerService giftMangerService = new GiftMangerService();

        #region 礼品分类管理
        /// <summary>
        /// 礼品分类列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<GiftCategoryResponse> GetGiftCategoryList(GiftCategoryRequest request)
        {
            return await giftMangerService.GetGiftCategoryList(request);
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
            var res = await giftMangerService.GetFocusPhotoList(request);
            if (res.Code == 1)
            {
                #region 龙湖定制开发
                var configSpec = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new Custom.ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest
                {
                    MallID = (Util.Config.EnvironmentType == "2" ? 10534 : 10008),
                    ConfigKey = "Custom-Gift-MallIDS"
                });
                if (configSpec.Code == 1 && !string.IsNullOrEmpty(configSpec.Data?.ConfigValue))
                {
                    var mids = configSpec.Data.ConfigValue.Replace("，", ",").Split(',').ToList();
                    if (mids.Contains(request.MallID.ToString()))
                    {
                        res.IsCustom = true;
                    }
                }
                #endregion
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
                var configSpec = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new Custom.ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest
                {
                    MallID = request.MallID,
                    ConfigKey = "Custom_GiftList_ComputePrice"
                });
                if (configSpec.Code == 1 && configSpec.Data != null && !string.IsNullOrEmpty(configSpec.Data.ConfigValue) && configSpec.Data.ConfigValue == "1")
                {
                    return await giftMangerService.GetGiftInfoListByComputePrice(request);
                }
            }
            catch (Exception)
            {

            }
            return await giftMangerService.GetGiftInfoList(request);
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
            return await giftMangerService.GetGiftInfoDetail(request);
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
            return await giftMangerService.GetGiftInfoListForScreen(request);
        }

        /// <summary>
        /// 礼品搜索
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GiftAndCouponListResponse> GetGiftAndCouponList(GiftListRequest request)
        {
            return await giftMangerService.GetGiftAndCouponList(request);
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
            return await giftMangerService.GetDiscountPrices(request);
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
        public async Task<Mc.Gift.ClientApp.Service.ContractModel.ResponseModel> CheckForExchangeGift(CheckForExchangeGiftRequest request)
        {
            request.UID = UID;
            return await giftMangerService.CheckForExchangeGift(request);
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

            #region 龙湖定制开发
            var configSpec = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new Custom.ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest
            {
                MallID = (Util.Config.EnvironmentType == "2" ? 10534 : 10008),
                ConfigKey = "Custom-Gift-MallIDS"
            });
            if (configSpec.Code == 1 && !string.IsNullOrEmpty(configSpec.Data?.ConfigValue))
            {
                var mids = configSpec.Data.ConfigValue.Replace("，", ",").Split(',').ToList();
                if (mids.Contains(request.MallID.ToString()))
                {
                    return await giftMangerService.ExchangeGift_LH(request);
                }
            }
            #endregion
            return await giftMangerService.ExchangeGift(request);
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
            return await giftMangerService.ExchangeGift(request);
        }

        /// <summary>
        /// 客服台兑礼
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ExchangeResponse> DoExchangeForMp(ExchangeRequest request)
        {
            return await giftMangerService.ExchangeGift(request,true);
        }

        /// <summary>
        /// 口碑兑礼
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ExchangeResponse> DoKouBeiExchange(ExchangeRequest request)
        {
            return await giftMangerService.ExchangeKouBeiGift(request);
        }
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
            return await giftMangerService.GetExchangeRecordList(request);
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
            return await giftMangerService.GetExchangeRecord(request);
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
            return await giftMangerService.GetGiftOrderList(request);
        }

        /// <summary>
        /// 兑换记录列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MallGiftOrderListResponse> GetMallGiftOrderList(MallGiftOrderListRequest request)
        {
            return await giftMangerService.GetMallGiftOrderList(request);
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
            var res = await giftMangerService.GetGiftOrderDetail(request);
            if (res.Code == 1)
            {
                #region 龙湖定制开发
                var configSpec = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new Custom.ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest
                {
                    MallID = (Util.Config.EnvironmentType == "2" ? 10534 : 10008),
                    ConfigKey = "Custom-Gift-MallIDS"
                });
                if (configSpec.Code == 1 && !string.IsNullOrEmpty(configSpec.Data?.ConfigValue))
                {
                    var mids = configSpec.Data.ConfigValue.Replace("，", ",").Split(',').ToList();
                    if (mids.Contains(request.MallID.ToString()))
                    {
                        res.IsCustom = true;
                    }
                }
                #endregion
            }

            return res;
        }
        #endregion

        #region 到货通知
        [HttpPost]
        [CheckUserToken]
        public async Task<Service.ContractModel.ResponseModel<bool>> ArrivalNotice(ArrivalNoticeRequest request)
        {
            request.UID = UID;
            return await giftMangerService.ArrivalNotice(request);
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

            result = await giftMangerService.PayGiftOrderNotify(notify.OrderNo, (double)notify.Amount, notify.TransactionId, notify.PaymentTime,
                (PayType)notify.PayChannel);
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

            result = await giftMangerService.RefundCallBackByPayCenter(notify);
            return result;
        }
        #endregion

        #region 支付单详情查询
        [HttpPost]
        [CheckUserToken]
        public async Task<GiftPayOrderResponse> GetGiftPayOrder(GiftPayOrderResquest request)
        {
            request.UID = UID;
            return await giftMangerService.GetGiftPayOrder(request);
        }
        #endregion


        /// <summary>
        /// 取消订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Service.ContractModel.ResponseModel<bool>> CancelGiftOrder(GiftOrderDetailRequest request)
        {
            return await giftMangerService.CancelGiftOrder(request);
        }

        /// <summary>
        /// 是否是龙湖定制
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Service.ContractModel.ResponseModel<bool>> IsLHCustom(CommonModelRequest request)
        {
            #region 龙湖定制开发
            var configSpec = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new Custom.ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest
            {
                MallID = (Util.Config.EnvironmentType == "2" ? 10534 : 10008),
                ConfigKey = "Custom-Gift-MallIDS"
            });
            if (configSpec.Code == 1 && !string.IsNullOrEmpty(configSpec.Data?.ConfigValue))
            {
                var mids = configSpec.Data.ConfigValue.Replace("，", ",").Split(',').ToList();
                if (mids.Contains(request.MallID.ToString()))
                {
                    return new Service.ContractModel.ResponseModel<bool>
                    {
                        Code = 1,
                        Data = true
                    };
                }
            }
            return new Service.ContractModel.ResponseModel<bool>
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
        public async Task<Service.ContractModel.ResponseModel<bool>> IsOpenMixPay(CommonModelRequest request)
        {
            return await giftMangerService.IsOpenMixPay(request.MallID);
        }


        #region 口碑接口
        /// <summary>
        /// 详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GiftInfoDetailResponse> GetKouBeiGiftInfoDetail(GiftInfoDetailRequest request)
        {
            return await giftMangerService.GetKouBeiGiftInfoDetail(request);
        }
        #endregion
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
        #endregion

        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel<string>> getCustomCouponList(CommonModelRequest request)
        {
            #region 龙湖定制开发
            var configSpec = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new Custom.ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest
            {
                MallID = request.MallID,
                ConfigKey = "Custom-Gift-Coupon-List"
            });
            if (configSpec.Code == 1 && !string.IsNullOrEmpty(configSpec.Data?.ConfigValue))
            {

                return new Service.ContractModel.ResponseModel<string>
                {
                    Code = 1,
                    Data = configSpec.Data.ConfigValue
                };
            }
            return new Service.ContractModel.ResponseModel<string>
            {
                Code = 0,
                Data = ""
            };
            #endregion
        }

        /// <summary>
        /// 根据礼品Id集合获取礼品信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GiftInfoListByGiftInfoIdLstResponse> GetGiftInfosByGiftInfoIdLst(GiftInfoListByGiftInfoIdLstRequest request)
        {
            return await giftMangerService.GetGiftInfosByGiftInfoIdLst(request);
        }

        /// <summary>
        /// 根据订单号和UID查询订单支付金额
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetGiftOrderResponse> GetGiftOrderAmountByOrderNoAsync(GetGiftOrderRequest request)
        {
            return await giftMangerService.GetGiftOrderAmountByOrderNoAsync(request);
        }
        /// <summary>
        /// 获取分享信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<Mc.Gift.ClientApp.Service.ContractModel.ResponseModel<ShareContentModel>> GetShareContent(BaseMallIDRequest request)
        {
            return await giftMangerService.GetShareContent(request);
        }
        #region  消息中心2.0
        /// <summary>
        /// 写入订阅授权的Id
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Gift.ClientApp.Service.ContractModel.ResponseModel<bool>> AuthApply(AuthApplyRequest request)
        {
            request.UID = UID;
            return await giftMangerService.AuthApply(request);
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
            return await giftMangerService.GiftOrderDetailByRefID(request);
        }

        #region 兑换数量
        /// <summary>
        /// 获取订单数量
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Gift.ClientApp.Service.ContractModel.ResponseModel<long>> GetGiftOrderCount(BaseMallIDRequest request)
        {
            return await giftMangerService.GetGiftOrderCount(request.MallID, UID);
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
        public async Task<Mc.Gift.ClientApp.Service.ContractModel.ResponseModel<List<long?>>> getMPGiftUseNowMallId(Raven.Rpc.IContractModel.RequestModel request)
        {

            return await giftMangerService.getMPGiftUseNowMallId(request);
        }
        #endregion

        #region  退款
        /// <summary>
        /// 申请退款
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Service.ContractModel.ResponseModel<BaseRefundOrderModel>> RefundOrder(RefundOrderRequest request)
        {
            return await giftMangerService.RefundOrder(request, UID);
        }
        /// <summary>
        /// 退单详情
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Service.ContractModel.ResponseModel<RefundOrderModel>> GetRefundOrder(IdRequest request)
        {
            return await giftMangerService.GetRefundOrder(request, UID);
        }
        /// <summary>
        /// 取消退款
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Service.ContractModel.ResponseModel> CancelRefund(IdRequest request)
        {
            return await giftMangerService.CancelRefund(request, UID);
        }
        /// <summary>
        /// 重新申请退款单
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Service.ContractModel.ResponseModel<BaseRefundOrderModel>> ReapplyRefundOrder(IdRequest request)
        {
            return await giftMangerService.ReapplyRefundOrder(request, UID);
        }
        /// <summary>
        /// 审核退款单
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel> AuditRefund(AuditRefundRequest request)
        {
            return await giftMangerService.AuditRefund(request);
        }

        /// <summary>
        /// 随机退JOb
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public Service.ContractModel.ResponseModel AutomaticRefundJob()
        {
            return giftMangerService.AutomaticRefundJob();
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
            return await giftMangerService.GetGiftList(request);
        }

        /// <summary>
        /// 礼品详情(用于客户端)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>

        [HttpPost]
        public async Task<GiftDetailResponse> GetGiftDetail(GiftDetailRequest request)
        {
            return await giftMangerService.GetGiftDetail(request);
        }
        #endregion

        #region 券过期提醒
        /// <summary>
        /// 券过期提醒
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel<BaseRefundOrderModel>> CouponExpireNotify(CouponExpireNotify request)
        {
            return await giftMangerService.CouponExpireNotify(request);
        }
        #endregion

        /// <summary>
        /// 随机退JOb(临时处理)
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<Mc.Gift.ClientApp.Service.ContractModel.ResponseModel<long>> AutomaticRefundJob_Temporary(AutomaticRefundJob_TemporaryRequest request)
        {
            return await giftMangerService.AutomaticRefundJob_Temporary(request);
        }

        #region 图形验证码
        /// <summary>
        /// 获取图形验证码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel<Service.ContractModel.GetVCodeModel>> GetVCode(GetVCodeRequest request)
        {
            return await giftMangerService.GetVCode(request);
        }
        #endregion

        #region 获取配置
        /// <summary>
        /// 获取礼品基础配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel<MallGiftConfigModel>> GetGiftConfig(BaseMallIDRequest request)
        {
            return await giftMangerService.GetGiftConfig(request);
        }
        #endregion
    }
}
