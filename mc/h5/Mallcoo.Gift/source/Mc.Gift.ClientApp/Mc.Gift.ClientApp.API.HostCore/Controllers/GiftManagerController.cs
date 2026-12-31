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
            return await giftMangerService.GetGiftInfoList(request);
        }

        /// <summary>
        /// 详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GiftInfoDetailResponse> GetGiftInfoDetail(GiftInfoDetailRequest request)
        {
            return await giftMangerService.GetGiftInfoDetail(request);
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
        /// 客服台兑礼
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ExchangeResponse> DoExchangeForMp(ExchangeRequest request)
        {
            return await giftMangerService.ExchangeGift(request);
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
            return await giftMangerService.GetGiftOrderList(request);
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
            request.UID = UID;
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
           return await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetDefaultShippingAddresAsync(new ShippingAddressRequest {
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

        
    }
}
