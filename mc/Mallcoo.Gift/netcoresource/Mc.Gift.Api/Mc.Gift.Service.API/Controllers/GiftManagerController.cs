using Mc.ClientUser.Service.ContractModel;
using Mc.Gift.ClientApp.ContractModel;
using Mc.Gift.ClientApp.Service;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.Mobile.API.Util.Filters;
using Mc.PayCenter.Protocol.Std;
using Microsoft.AspNetCore.Mvc;
using Mc.Gift.ClientApp;

namespace Mc.Gift.Service.API.Controllers
{
    public class GiftManagerController : BaseApiController
    {
        private GiftMangerService _giftMangerService;

        public GiftManagerController(GiftMangerService giftMangerService) {
           this._giftMangerService = giftMangerService;
        }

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

        #region 礼品展示
        /// <summary>
        /// 礼品列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GiftInfoListResponse> GetGiftInfoList(GiftInfoListRequest request)
        {
            return await _giftMangerService.GetGiftInfoList(request,true);
        }
        /// <summary>
        /// 详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GiftInfoDetailResponse> GetGiftInfoDetail(GiftInfoDetailRequest request)
        {
            return await _giftMangerService.GetGiftInfoDetail(request);
        }
        #endregion

        #region 礼品兑换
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
            return await _giftMangerService.ExchangeGift(request,true);
        }
        #endregion

        #region 兑换记录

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

            result = await _giftMangerService.RefundCallBackByPayCenter(notify);
            return result;
        }
        #endregion
        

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
        /// 根据refID获取礼品订单信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GiftOrderDetailResponse> GiftOrderDetailByRefID(GiftOrderDetailByRefIDRequest request)
        {
            return await _giftMangerService.GiftOrderDetailByRefID(request);
        }

        #region 刷数据

        [HttpPost]
        public async Task<Mc.Gift.ClientApp.ContractModel.ResponseModel<List<long?>>> getMPGiftUseNowMallId(Raven.Rpc.IContractModel.RequestModel request)
        {

            return await _giftMangerService.getMPGiftUseNowMallId(request);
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
        public async Task<Mc.Gift.ClientApp.ContractModel.ResponseModel<BaseRefundOrderModel>> CouponExpireNotify(CouponExpireNotify request)
        {
            return await _giftMangerService.CouponExpireNotify(request);
        }
        #endregion


        /// <summary>
        /// 修改兑换须知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Mc.Gift.ClientApp.ContractModel.ResponseModel<bool>> UpdateGiftExchangeDesc(GiftOrderDetailRequest request)
        {
            return await _giftMangerService.UpdateGiftExchangeDesc(request);
        }


        /// <summary>
        /// 兑换失败，退款库存
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Mc.Gift.ClientApp.ContractModel.ResponseModel<List<long>>> GiftOrderRefundStock(GiftInfoDetailRequest request)
        {
            return await _giftMangerService.GiftOrderRefundStock(request);
        }
        /// <summary>
        /// 审核退款单
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<Mc.Gift.ClientApp.ContractModel.ResponseModel> AuditRefund(AuditRefundRequest request)
        {
            return await _giftMangerService.AuditRefund(request);
        }
    }
}
