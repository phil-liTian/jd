using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.FundOversea;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.FundOversea;
using Mc.PayCenter.MP.Filters;
using Mc.PayCenter.MP.Models;
using Mc.PayCenter.MP.Models.FundOversea;
using Mc.PayCenter.MP.Util;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Protocol.FundOversea;
using Mc.PayCenter.Service;
using Mc.PayCenter.Service.PayAccountConfig;
using Mc.PayCenter.Util;
using Mc.PayCenter.Util.Const;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.MP.Controllers.Api
{
    /// <summary>
    /// 资金管理相关
    /// </summary>
    [AllowCrossSiteJsonApi]
    public class FundOverseaApiController : BasicApiController
    {
        /// <summary>
        /// 商户支付账号
        /// </summary>
        private ShopPayAccountService _shopPayAccountService = GlobalAppContext.ServiceProvider.GetRequiredService<ShopPayAccountService>();
        /// <summary>
        /// 资金出境单
        /// </summary>
        private FundOverseaService fundOverseaOrderService = GlobalAppContext.ServiceProvider.GetRequiredService<FundOverseaService>();


        private static PaymentOrderService paymentOrderSer = SingleInstance<PaymentOrderService>.Instance;

        /// <summary>
        /// 查询资金出境列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PayCenterPermissionList.FundOverSeaOrderList)]
        public async Task<ResponseModel<Pager<FundOverseaOrderModelDTO>>> GetList(FundOverseaGetListRequest request)
        {
            FundOverseaPayOrder order = ModelUtil.Convert<FundOverseaGetListRequest, FundOverseaPayOrder>(request);
            var orderListPager = await fundOverseaOrderService.GetFundOverseaOrderList(order, request.QueryStatus, request.Pager.PageSize, request.Pager.PageIndex);
            List<PayOrderExtend> orderExtendList = null;
            if (orderListPager != null && orderListPager.TotalCount > 0)
            {
                orderExtendList = await paymentOrderSer.GetOrderExtenList_Async(orderListPager.Data.Select(p => p.PaymentOrderId).Distinct().ToList());
            }
            var result = ModelUtil.Convert<Pager<FundOverseaPayOrder>, Pager<FundOverseaOrderModelDTO>>(orderListPager);
            result.Data.ForEach(l =>
            {
                var orderExtend = orderExtendList.Where(p => p.ID == l.PaymentOrderId).FirstOrDefault();
                var fundOverseaOrder = orderListPager.Data.Where(p => p.ID == l.ID).FirstOrDefault();
                l.StatusDesc = GetFundOverseaOrderStatusDesc(fundOverseaOrder, orderExtend);
                l.ForeignCurrencyDesc = l.ForeignCurrency != CurrencyType.None ? l.ForeignCurrency.ToString() : "";
                l.GoodsName = l.GoodsInfoList != null && l.GoodsInfoList.Count > 0 ? l.GoodsInfoList.FirstOrDefault()?.GoodsName : "--";
                if (l.Status != FundOverseaOrderState.Success)
                {
                    l.FundOverseaRecordId = "";
                    l.ChannelFundOverseaId = "";
                    l.ExchangeRateTimeDesc = "--";
                }
                else
                {
                    l.FeeBearDesc = !string.IsNullOrEmpty(l.ChargeMchNo) && l.MchNo != l.ChargeMchNo ? "服务商" : l.ChargeMchNo;
                    l.ExchangeRateTimeDesc = l.ExchangeRateTime.ToString("yyyy-MM-dd HH:mm:ss");
                }
                if (l.Status == FundOverseaOrderState.Fail && !string.IsNullOrEmpty(l.FailReason))
                {
                    l.ErrMsg = FundOverseaFailReasonConst.GetChannelFailReasonDescByFailCode(l.FailReason, l.PayChannel,true,l.Result) ;
                    l.IsShowErr = true;
                }
                else
                {
                    l.ErrMsg = "";
                    l.IsShowErr = false;
                }
                var foreignCurrencyFaceValue = PayCenter.Util.Const.CurrencyUnitConvertConst.GetCurrencyMaxFaceValue(l.ForeignAmount, l.ForeignCurrency);
                l.ForeignCurrencyFaceValueDesc = foreignCurrencyFaceValue>0? foreignCurrencyFaceValue.ToString():"--";

            });
            return ResponseModel<Pager<FundOverseaOrderModelDTO>>.Success(result);
        }


        /// <summary>
        /// 获取资金出境状态描述
        /// </summary>
        /// <param name="fundOverseaOrder"></param>
        /// <param name="orderExtend"></param>
        /// <returns></returns>
        private string GetFundOverseaOrderStatusDesc(FundOverseaPayOrder fundOverseaOrder, PayOrderExtend orderExtend)
        {
            string statusDesc = "";

            switch (fundOverseaOrder.Status)
            {
                case FundOverseaOrderState.NotApply:


                    bool isAllowEnterNextStep = true;

                    if (orderExtend != null && orderExtend.SharingExtend != null && (orderExtend.SharingExtend.NeedFreeze | orderExtend.SubsidyExtend.NeedSubsidy))
                    {
                        if (fundOverseaOrder.FinishSharingStatus != SharingStatus.FINISHED)
                        {
                            statusDesc = "待解冻";
                            isAllowEnterNextStep = false;
                        }
                    }

                    if (isAllowEnterNextStep)
                    {
                        if (fundOverseaOrder.RefundExpireTime > DateTime.Now)
                        {
                            statusDesc = "未超过退款期限";
                        }
                        else
                        {
                            statusDesc = fundOverseaOrder.Status.Description();
                        }
                    }
                    break;
                case FundOverseaOrderState.Accept:
                case FundOverseaOrderState.Success:
                case FundOverseaOrderState.Fail:
                case FundOverseaOrderState.Apply:
                    statusDesc = fundOverseaOrder.Status.Description();
                    break;


            }
            return statusDesc;
        }


        /// <summary>
        /// 校验出境信息是否齐全
        /// </summary>
        /// <param name="fundOverseaOrder"></param>
        /// <returns></returns>
        private bool CheckFundOverseaInfoComplete(FundOverseaPayOrder fundOverseaOrder)
        {
            //卖家信息
            if (fundOverseaOrder.SellerInfo == null || string.IsNullOrEmpty(fundOverseaOrder.SellerInfo.OverseaBusinessName) || string.IsNullOrEmpty(
                fundOverseaOrder.SellerInfo.OverseaShopName) || string.IsNullOrEmpty(fundOverseaOrder.SellerInfo.SellerId))
            {
                return false;
            }
            //收款人信息
            if (fundOverseaOrder.PayeeInfo == null || string.IsNullOrEmpty(fundOverseaOrder.PayeeInfo.PayeeId))
            {
                return false;
            }
            //物流信息
            if (fundOverseaOrder.ExpressInfo == null || string.IsNullOrEmpty(fundOverseaOrder.ExpressInfo.CourierNumber) || string.IsNullOrEmpty(
                fundOverseaOrder.ExpressInfo.ExpressCompanyName))
            {
                return false;
            }
            return true;
        }



        /// <summary>
        /// 获取资金出境明细
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PayCenterPermissionList.OrdersExport)]
        public async Task<ResponseModel<List<FundOverseaRecordDTO>>> GetRecordList(FundOverseaRecordRequest request)
        {
            var recordList = await fundOverseaOrderService.GetRecordList(request.MallId, request.PayOrderId);
            return ResponseModel<List<FundOverseaRecordDTO>>.Success(ModelUtil.Convert<List<FundOverseaRecord>, List<FundOverseaRecordDTO>>(recordList));
        }

        /// <summary>
        /// 获取可出境订单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermissionWebApi(PayCenterPermissionList.FundWithdraw)]
        public async Task<PayResponse<ShopOrderListCanFundOverSeaResponse>> GetShopOrderListCanFundOverSea(ShopOrderListCanFundOverSeaRequest request)
        {
            PayResponse<ShopOrderListCanFundOverSeaResponse> result = new PayResponse<ShopOrderListCanFundOverSeaResponse>()
            {
                Data = new ShopOrderListCanFundOverSeaResponse()
            };
            //验证参数
            if (request == null || request.PayChannel == (int)PayChannel.None)
            {
                result.Code = (int)ResponseCode.ParameterError;
                result.Message = ResponseCode.OnlyAllowShopUse.Description();
                return result;
            }
            //验证
            var verifyResult = await IsVerify();

            if (verifyResult == ResponseCode.Success)
            {
                request.MallId = Identity.MallID;
                request.ShopId = Identity.ShopID;
                //获取可出境订单列表
                return await Mc.PayCenter.Client.PayService.Instance.GetShopOrderListCanFundOverSeaAsync(request);
            }
            else
            {
                result.Code = (int)verifyResult;
                result.Message = verifyResult.Description();
            }
            return result;
        }



        /// <summary>
        /// 查询商户资金出境详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermissionWebApi(PayCenterPermissionList.FundWithdraw)]
        public async Task<PayResponse<ShopFundOverseaDetailResult>> ShopFundOverseaDetailQuery(ShopFundOverseaDetailRequest request)
        {
            PayResponse<ShopFundOverseaDetailResult> result = new PayResponse<ShopFundOverseaDetailResult>()
            {
                Data = new ShopFundOverseaDetailResult()
            };

            //验证参数
            if (request == null || request.PayChannel == (int)PayChannel.None)
            {
                result.Code = (int)ResponseCode.ParameterError;
                result.Message = ResponseCode.OnlyAllowShopUse.Description();
                return result;
            }
            //验证
            var verifyResult = await IsVerify();

            if (verifyResult == ResponseCode.Success)
            {
                request.MallId = Identity.MallID;
                request.ShopId = Identity.ShopID;
                //查询商户收支详情
                return await Mc.PayCenter.Client.PayService.Instance.ShopFundOverseaDetailQueryAsync(request);
            }
            else
            {
                result.Code = (int)verifyResult;
                result.Message = verifyResult.Description();
            }
            return result;
        }


        /// <summary>
        /// 创建临时出境批次单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermissionWebApi(PayCenterPermissionList.FundWithdraw)]
        public async Task<PayResponse<TempFundOverseaBatchResponse>> CreateTempFundOverseaBatch(TempFundOverseaBatchRequest request)
        {
            PayResponse<TempFundOverseaBatchResponse> result = new PayResponse<TempFundOverseaBatchResponse>()
            {
                Data = new TempFundOverseaBatchResponse()
            };

            //验证参数
            if (request == null)
            {
                result.Code = (int)ResponseCode.ParameterError;
                result.Message = ResponseCode.OnlyAllowShopUse.Description();
                return result;
            }
            //验证
            var verifyResult = await IsVerify();

            if (verifyResult == ResponseCode.Success)
            {
                request.MallId = Identity.MallID;
                request.ShopId = Identity.ShopID;
                request.UserId = Identity.CMSUser.ID;
                //创建临时出境批次单
                return await Mc.PayCenter.Client.PayService.Instance.CreateTempFundOverseaBatchAsync(request);
            }
            else
            {
                result.Code = (int)verifyResult;
                result.Message = verifyResult.Description();
            }
            return result;
        }


        /// <summary>
        /// 获取临时出境数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermissionWebApi(PayCenterPermissionList.FundWithdraw)]
        public async Task<PayResponse<GetTempFundOverseaResponse>> GetTempFundOverseaOrder(GetTempFundOverseaRequest request)
        {
            PayResponse<GetTempFundOverseaResponse> result = new PayResponse<GetTempFundOverseaResponse>()
            {
                Data = new GetTempFundOverseaResponse()
            };

            //验证参数
            if (request == null)
            {
                result.Code = (int)ResponseCode.ParameterError;
                result.Message = ResponseCode.OnlyAllowShopUse.Description();
                return result;
            }
            //验证
            var verifyResult = await IsVerify();

            if (verifyResult == ResponseCode.Success)
            {
                request.MallId = Identity.MallID;
                request.UserId = Identity.CMSUser.ID;
                //获取临时出境数据
                return await Mc.PayCenter.Client.PayService.Instance.GetTempFundOverseaOrderAsync(request);
            }
            else
            {
                result.Code = (int)verifyResult;
                result.Message = verifyResult.Description();
            }
            return result;
        }


        /// <summary>
        /// 申请资金出境
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermissionWebApi(PayCenterPermissionList.FundWithdraw)]
        public async Task<PayResponse<FundOverseaOrderBatchResponse>> CreateFundOverseaOrderBatch(FundOverseaOrderBatchRequest request)
        {
            PayResponse<FundOverseaOrderBatchResponse> result = new PayResponse<FundOverseaOrderBatchResponse>()
            {
                Data = new FundOverseaOrderBatchResponse()
            };

            //验证参数
            if (request == null)
            {
                result.Code = (int)ResponseCode.ParameterError;
                result.Message = ResponseCode.OnlyAllowShopUse.Description();
                return result;
            }
            //验证
            var verifyResult = await IsVerify();

            if (verifyResult == ResponseCode.Success)
            {
                request.MallId = Identity.MallID;
                request.ShopId = Identity.ShopID;
                //申请资金出境
                return await Mc.PayCenter.Client.PayService.Instance.CreateFundOverseaOrderBatchAsync(request);
            }
            else
            {
                result.Code = (int)verifyResult;
                result.Message = verifyResult.Description();
            }
            return result;
        }

        /// <summary>
        ///资金出境余额查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermissionWebApi(PayCenterPermissionList.FundWithdraw)]
        public async Task<PayResponse<FundOverseaPoolAmountResponse>> GetFundOverseaPoolAmount(FundOverseaPoolAmountRequest request)
        {
            PayResponse<FundOverseaPoolAmountResponse> result = new PayResponse<FundOverseaPoolAmountResponse>()
            {
                Data = new FundOverseaPoolAmountResponse()
            };

            //验证参数
            if (request == null || request.PayChannel == (int)PayChannel.None)
            {
                result.Code = (int)ResponseCode.ParameterError;
                result.Message = ResponseCode.OnlyAllowShopUse.Description();
                return result;
            }
            //验证
            var verifyResult = await IsVerify();

            if (verifyResult == ResponseCode.Success)
            {
                request.MallId = Identity.MallID;
                request.ShopId = Identity.ShopID;
                //查询商户收支详情
                return await Mc.PayCenter.Client.PayService.Instance.GetFundOverseaPoolAmountAsync(request);
            }
            else
            {
                result.Code = (int)verifyResult;
                result.Message = verifyResult.Description();
            }
            return result;
        }

        /// <summary>
        ///查询资金出境申请记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermissionWebApi(PayCenterPermissionList.FundOverSeaApplyRecord)]
        public async Task<PayResponse<GetFundOverseaRecordListResponse>> GetFundOverseaRecordList(GetFundOverseaRecordListRequest request)
        {
            PayResponse<GetFundOverseaRecordListResponse> result = new PayResponse<GetFundOverseaRecordListResponse>()
            {
                Data = new GetFundOverseaRecordListResponse()
            };

            //验证参数
            if (request == null || request.PayChannel == (int)PayChannel.None)
            {
                result.Code = (int)ResponseCode.ParameterError;
                result.Message = ResponseCode.OnlyAllowShopUse.Description();
                return result;
            }
            //验证
            var verifyResult = await IsVerify();

            if (verifyResult == ResponseCode.Success)
            {
                request.MallId = Identity.MallID;
                request.ShopId = Identity.ShopID;
                //查询资金出境申请记录
                return await Mc.PayCenter.Client.PayService.Instance.GetFundOverseaRecordListAsync(request);
            }
            else
            {
                result.Code = (int)verifyResult;
                result.Message = verifyResult.Description();
            }
            return result;
        }

        /// <summary>
        /// 验证
        /// </summary>
        /// <returns></returns>
        private async Task<ResponseCode> IsVerify()
        {
            ResponseCode code = ResponseCode.Success;

            //验证是否登录
            if (Identity == null || Identity.CMSUser == null)
            {
                return ResponseCode.MallStewardIsNotLogin;
            }
            if (Identity.CMSUser.IdentityType != Mc.MPUserIdentity.Enum.CMSUserType.ShopUser || Identity.ShopID <= 0)
            {
                return ResponseCode.OnlyAllowShopUse;
            }
            //根据商户ID获取商场支付账号
            var shopAccount = await _shopPayAccountService.MallGetNormalShopAccountByShopId(Identity.ShopID);

            if (shopAccount == null || shopAccount.ID <= 0)
            {
                return ResponseCode.ShopPayAccountIsNotExist;
            }
            if (shopAccount.MallId <= 0 || shopAccount.MallId != Identity.MallID)
            {
                return ResponseCode.MallIdError;
            }
            return code;
        }
    }
}