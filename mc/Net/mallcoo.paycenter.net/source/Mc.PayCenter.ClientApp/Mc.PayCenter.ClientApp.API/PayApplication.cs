using Mallcoo.LiteApp.API.Client.Std;
using Mallcoo.LiteApp.Service.ContractModel.Std.DTO;
using Mc.PayCenter.ClientApp.API.ContractModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.OffLineContract.Request;
using Mc.PayCenter.OffLineContract.Response;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Protocol.Responses;
using Mc.PayCenter.Util;
using UserConnect.Protocol;
using UserConnect.Protocol.Request;

namespace Mc.PayCenter.ClientApp.API
{
    public class PayApplication
    {
        //public IPayAccountService PayAccountService { get; set; }

        public IPayServiceProxy PayServiceProxy { get; set; }
        public IWithHoldingServiceProxy withHoldingServiceProxy { get; set; }

        public IOfflineAccountServiceProxy offlineAccountServiceProxy { get; set; }


        public IBusinessCircleServiceProxy businessCircleServiceProxy { get; set; }

        Log _log;

        public PayApplication(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            //PayAccountService = ObjectFactory.GetInstance<IPayAccountService>();
            PayServiceProxy = ObjectFactory.GetInstance<IPayServiceProxy>(_services);
            withHoldingServiceProxy = ObjectFactory.GetInstance<IWithHoldingServiceProxy>(_services);
            offlineAccountServiceProxy = ObjectFactory.GetInstance<IOfflineAccountServiceProxy>(_services);
            businessCircleServiceProxy = ObjectFactory.GetInstance<IBusinessCircleServiceProxy>(_services);  
            _log = new Log(nameof(PayApplication));
        }

        /// <summary>
        /// 获取支付签名
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PaySignResponse> GetPaySign(PaySignRequest request)
        {
            PayRequest r = new PayRequest();
            r.Channel = request.Channel;
            r.SharingChannel = request.SharingChannel;
            r.OrderNo = request.Id;
            r.OpenId = request.Channel == (int)PayChannel.WxMin || request.Channel == (int)PayChannel.UmsMinPay || request.Channel == (int)PayChannel.CCBWxMinPay ? request.Code : request.OpenId;

            //这块代码先这样写,后续所有的小程序openid都换成这种方法
            if (request.Channel == (int)PayChannel.WxPayNew || request.Channel == (int)PayChannel.QmfMinPay || request.Channel == (int)PayChannel.WxBusinessCirclePay || request.Channel == (int)PayChannel.InJoyWxMinPay)
            {
                if (string.IsNullOrEmpty(request.OpenId) || request.OpenId.ToLower() == "undefined")
                {
                    var resultForOpenId = await LiteAppServiceClient.GetInstance.GetWxMiniIdentityAsync(new WxMiniIdentityRequest()
                    {
                        AppId = request.LiteAppId,
                        AuthCode = request.Code,
                        MallId = request.MallId
                    });
                    //成功获取到小程序的openid
                    if (resultForOpenId != null && resultForOpenId.Code == Mallcoo.LiteApp.Code.Std.ApiReponseCode.Success && resultForOpenId.Data != null)
                    {
                        r.OpenId = resultForOpenId.Data.OpenId;
                    }
                }
            }

            r.ReturnUrl = request.ResultUrl;
            r.LiteAppId = request.LiteAppId;
            r.PlanSelect = request.PlanSelect;
            var response = await PayServiceProxy.GetPaySignAsync(r);
            if (response.Code != (int)ResponseCode.Success)
                return new PaySignResponse { Code = response.Code, Message = response.Message };
            PayParams param = response.Data;
            if (param == null)
                return ResponseBuilder.Create<PaySignResponse>(ResponseCode.PayParameterEmpty);
            PaySignResponseModel model = null;
            if (param.CommonPayParams != null)
            {
                model = new PaySignResponseModel();
                model.ExecuteType = param.CommonPayParams.ExecuteType;

                model.PayRedirectUrl = param.CommonPayParams?.RedirectUrl;

                model.appId = param.CommonPayParams?.WxSdkParams?.appId;
                model.nonceStr = param.CommonPayParams?.WxSdkParams?.nonceStr;
                model.timeStamp = param.CommonPayParams?.WxSdkParams?.timeStamp;
                model.packageValue = param.CommonPayParams?.WxSdkParams?.package;
                model.sign = param.CommonPayParams?.WxSdkParams?.paySign;
                model.signType = param.CommonPayParams?.WxSdkParams?.signType;

                model.sn = param.CommonPayParams?.AliSdkParams?.Sn;
                model.no = request.Id;
                model.OrderResultUrl = param.OrderResultUrl;
                model.PayOrderFlowId = param?.PayOrderFlowId;

                return ResponseBuilder.Create<PaySignResponse, PaySignResponseModel>(ResponseCode.Success, model);
            }

            switch (request.Channel)
            {
                case (int)PayChannel.AliAppPay:
                case (int)PayChannel.AliAppPayV1:
                case (int)PayChannel.AliWapPay:
                case (int)PayChannel.AliWapPayV1:
                case (int)PayChannel.AliJsPay:
                case (int)PayChannel.UmsWxPay:
                case (int)PayChannel.UmsAliPay:
                case (int)PayChannel.AliMinPay:
                    if (param.AliParams == null)
                        return ResponseBuilder.Create<PaySignResponse>(ResponseCode.PayParameterEmpty);
                    model = new PaySignResponseModel();
                    model.sn = param.AliParams.Sn;
                    model.no = request.Id;
                    model.OrderResultUrl = param.OrderResultUrl;
                    model.PayOrderFlowId = param?.PayOrderFlowId;
                    break;
                case (int)PayChannel.WxOpenPay:
                case (int)PayChannel.WxMpPay:
                case (int)PayChannel.WftWx:
                case (int)PayChannel.WxMin:
                case (int)PayChannel.UmsMinPay:
                case (int)PayChannel.AllInWxPay:
                case (int)PayChannel.CCBWxMinPay:
                case (int)PayChannel.QmfMinPay:
                case (int)PayChannel.InJoyWxMinPay:
                case (int)PayChannel.QmfWxPay:
                    if (param.WxParams == null)
                        return ResponseBuilder.Create<PaySignResponse>(ResponseCode.PayParameterEmpty);
                    model = new PaySignResponseModel();
                    model.appId = param.WxParams.AppId;
                    model.prepayId = param.WxParams.PrepayId;
                    model.nonceStr = param.WxParams.NoceStr;
                    model.timeStamp = param.WxParams.TimeStamp;
                    model.packageValue = param.WxParams.Package;
                    model.sign = param.WxParams.PaySign;
                    model.signType = param.WxParams.SignType;
                    model.partnerId = param.WxParams.MchId;
                    model.OrderResultUrl = param.OrderResultUrl;
                    model.PayOrderFlowId = param?.PayOrderFlowId;

                    break;

                case (int)PayChannel.WxPayNew:
                case (int)PayChannel.WxBusinessCirclePay:
                    if (param.WxParamsNew == null)
                        return ResponseBuilder.Create<PaySignResponse>(ResponseCode.PayParameterEmpty);
                    model = new PaySignResponseModel();
                    model.appId = param.WxParamsNew.appId;
                    model.nonceStr = param.WxParamsNew.nonceStr;
                    model.timeStamp = param.WxParamsNew.timeStamp;
                    model.packageValue = param.WxParamsNew.package;
                    model.sign = param.WxParamsNew.paySign;
                    model.signType = param.WxParamsNew.signType;
                    model.OrderResultUrl = param.OrderResultUrl;
                    model.PayOrderFlowId = param?.PayOrderFlowId;
                    break;

                case (int)PayChannel.YunShanFuMinPay:
                    if (param.YunShanFuParams == null)
                        return ResponseBuilder.Create<PaySignResponse>(ResponseCode.PayParameterEmpty);
                    model = new PaySignResponseModel();
                    model.sn = param.YunShanFuParams.Tn;
                    model.no = request.Id;
                    model.OrderResultUrl = param.OrderResultUrl;
                    model.PayOrderFlowId = param?.PayOrderFlowId;
                    break;

                case (int)PayChannel.AliNoSec:
                    if (param.AliNoSec == null)
                        return ResponseBuilder.Create<PaySignResponse>(ResponseCode.PayParameterEmpty);
                    if (!param.AliNoSec.Success)
                        return new PaySignResponse { Code = -1, Message = $"{param.AliNoSec.ErrCode}_{param.AliNoSec.Msg},{param.AliNoSec.QueryCode}_{param.AliNoSec.QueryMsg}" };
                    model = new PaySignResponseModel { sn = param.OrderResultUrl ,PayOrderFlowId=param?.PayOrderFlowId};
                    break;
                case (int)PayChannel.WxNoSec:
                    if (param.WxNoSec == null)
                        return ResponseBuilder.Create<PaySignResponse>(ResponseCode.PayParameterEmpty);
                    if (!param.WxNoSec.Success)
                        return new PaySignResponse { Code = -1, Message = $"{param.WxNoSec.ErrorCode}_{param.WxNoSec.ErrorDesc}" };
                    model = new PaySignResponseModel { sn = param.OrderResultUrl, PayOrderFlowId = param?.PayOrderFlowId };
                    break;

                case (int)PayChannel.CmbNoSecPay:
                    if (param.CmbNoSec == null)
                        return ResponseBuilder.Create<PaySignResponse>(ResponseCode.PayParameterEmpty);
                    if (!param.CmbNoSec.Success && !param.CmbNoSec.NoSecAccept)
                        return new PaySignResponse { Code = -1, Message = $"{param.CmbNoSec.ErrorCode}_{param.CmbNoSec.ErrorDesc}" };
                    model = new PaySignResponseModel { sn = param.OrderResultUrl, PayOrderFlowId = param?.PayOrderFlowId };
                    break;
                case (int)PayChannel.JdNoSecPay:
                    if (param.JdNoSec == null)
                        return ResponseBuilder.Create<PaySignResponse>(ResponseCode.PayParameterEmpty);
                    if (!param.JdNoSec.Success && !param.JdNoSec.NoSecAccept)
                        return new PaySignResponse { Code = -1, Message = $"{param.JdNoSec.ErrorDesc}" };
                    model = new PaySignResponseModel { sn = param.OrderResultUrl, PayOrderFlowId = param?.PayOrderFlowId };
                    break;
                case (int)PayChannel.JdaWhiteBill:
                    if (param.JdaWhiteBillResult == null)
                    {
                        return ResponseBuilder.Create<PaySignResponse>(ResponseCode.PayParameterEmpty);
                    }
                    model = new PaySignResponseModel();
                    model.JdaPayUrl = param.JdaWhiteBillResult.ReturnUrl;
                    model.OrderResultUrl = param.OrderResultUrl;
                    model.PayOrderFlowId = param?.PayOrderFlowId;
                    break;
                case (int)PayChannel.JdaWxPay:
                    if (param.JdaWxPayResultResult == null)
                        return ResponseBuilder.Create<PaySignResponse>(ResponseCode.PayParameterEmpty);
                    model = new PaySignResponseModel();
                    model.appId = param.JdaWxPayResultResult.appId;
                    model.nonceStr = param.JdaWxPayResultResult.nonceStr;
                    model.timeStamp = param.JdaWxPayResultResult.timeStamp;
                    model.packageValue = param.JdaWxPayResultResult.package;
                    model.sign = param.JdaWxPayResultResult.paySign;
                    model.signType = param.JdaWxPayResultResult.signType;
                    model.OrderResultUrl = param.OrderResultUrl;
                    model.PayOrderFlowId = param?.PayOrderFlowId;
                    break;
                case (int)PayChannel.JdaAliPay:
                    if (param.JdaAliPayResult == null)
                        return ResponseBuilder.Create<PaySignResponse>(ResponseCode.PayParameterEmpty);
                    model = new PaySignResponseModel();
                    model.sn = param.JdaAliPayResult.Sn;
                    model.no = request.Id;
                    model.OrderResultUrl = param.OrderResultUrl;
                    model.PayOrderFlowId = param?.PayOrderFlowId;
                    break;

                case (int)PayChannel.WxPointNoSec:
                    if (param.WxPointNoSec == null)
                        return ResponseBuilder.Create<PaySignResponse>(ResponseCode.PayParameterEmpty);
                    if (!param.WxPointNoSec.Success)
                        return new PaySignResponse { Code = -1, Message = $"{param.WxPointNoSec.ErrorCode}_{param.WxPointNoSec.ErrorDesc}" };
                    model = new PaySignResponseModel { sn = param.OrderResultUrl, PayOrderFlowId = param?.PayOrderFlowId };
                    break;
                default:
                    throw new NotImplementedException();
            }
            return ResponseBuilder.Create<PaySignResponse, PaySignResponseModel>(ResponseCode.Success, model);
        }
        ///// <summary>
        ///// 查询支付单接口
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //public async Task<GetPayOrderResponse> GetPayOrderAndChannel(GetPayOrderRequest request, long userId)
        //{
        //    var order = await PayServiceProxy.GetPayOrderAsync(request.Id);
        //    if (order == null)
        //        return ResponseBuilder.Create<GetPayOrderResponse>(ResponseCode.PayOrderNotFound);

        //    if (order.UserId != userId)
        //        return ResponseBuilder.Create<GetPayOrderResponse>(ResponseCode.UserIdError);
        //    if (order.MallId != request.MallId)
        //        return ResponseBuilder.Create<GetPayOrderResponse>(ResponseCode.MallIdError);
        //    Task<List<PayChannel>> payChannelTask = null;
        //    if (order.PayOrderState == PayState.Watting || order.PayOrderState == PayState.Paying)
        //        payChannelTask = PayAccountService.GetPayChannelByOrderId(request.MallId, request.Id);

        //    GetPayOrderModel model = new GetPayOrderModel()
        //    {
        //        Id = order.PayOrderId,
        //        AppId = order.PayTarget,
        //        CreateTimestamp = Common.ConvertDateTimeInt(order.StartTime),
        //        DetailUrl = order.ReturnUrl,
        //        ExpireTimestamp = Common.ConvertDateTimeInt(order.ExpireTime),
        //        OrderDes = order.OrderDes,
        //        PayState = order.PayOrderState,
        //        Price = order.PayOrderAmount,
        //        ExtendStr = order.ExtendStr,
        //        DiscountList = order.DiscountList,
        //        ServerTimestamp = Common.ConvertDateTimeInt(DateTime.Now),
        //    };
        //    if (payChannelTask != null)
        //    {
        //        List<PayChannel> payChannels = await payChannelTask;
        //        if (payChannels != null && payChannels.Count > 0)
        //        {
        //            var availableChannels = FilterChannels(request.datasource, payChannels, request.SupportAliOpenPay);
        //            model.Channels = availableChannels.Select(c => (int)c).ToArray();
        //        }
        //    }
        //    return ResponseBuilder.Create<GetPayOrderResponse, GetPayOrderModel>(ResponseCode.Success, model);
        //}
        /// <summary>
        /// 支付回调接口
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<PayResponse<string>> PayCallBack(CallBackRequestModel model)
        {
            var request = new CallBackRequest
            {
                NotifyStr = model.NotifyStr,
                Channel = (int)model.Channel,
            };
            return await PayServiceProxy.PayCallBack(request);
            //_log.Info($"调用服务端支付回调接口结果:code:{result.Code},msg:{result.Message}");
            //if (result.Code == 1)
            //    return GetReturnMessage(model.Channel);
            //return "fail";
        }

        /// <summary>
        /// 招行一网通用户签约成功回调
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<string>> CmbSignCallBack(CmbUserSignCallBackRequest request)
        {
            return await PayServiceProxy.CmbSignCallBack(request);
        }

        /// <summary>
        /// 退款回调接口
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<string> RefundCallBack(CallBackRequestModel model)
        {
            var request = new CallBackRequest
            {
                NotifyStr = model.NotifyStr,
                Channel = (int)model.Channel,
            };
            var result = await PayServiceProxy.RefundCallBack(request);
            _log.Info($"调用服务端支付回调接口结果:code:{result.Code},msg:{result.Message}");
            if (result.Code == 1)
                return GetReturnMessage(model.Channel);
            return "fail";
        }
        public async Task<ResponseModel<PayOrderLogResponse>> GetPayOrderInfo(OrderLogRequest request, bool validateUser = true)
        {
            var result = await PayServiceProxy.GetOrderInfo(request);
            if (result.Code != 1)
            {
                return new ResponseModel<PayOrderLogResponse>
                {
                    Code = result.Code,
                    Message = result.Message,
                };
            }
            if (validateUser && result.Data.UserId > 0 && result.Data.UserId != request.UserId)
                return ResponseBuilder.Create<ResponseModel<PayOrderLogResponse>>(ResponseCode.NotOrderUser);
            if (!validateUser)
            {
                result.Data.TransactionId = GetSubString(result.Data.TransactionId);
                if (result.Data.State != PayState.Watting && result.Data.State != PayState.Paying)
                    result.Data.PayOrderId = GetSubString(result.Data.PayOrderId);
            }
            result.Data.PayChannels = FilterChannels(result.Data.PayChannels,
                request.SupportAliOpenPay);
            return new ResponseModel<PayOrderLogResponse>
            {
                Code = result.Code,
                Data = result.Data,
                Message = result.Message,
            };
        }
        public async Task<ResponseModel<RefundLogResponse>> GetRefundLog(string orderId, long userId, long mallId = 0)
        {
            var request = new OrderLogRequest
            {
                OrderId = orderId,
                UserId = userId,
                MallId = mallId
            };
            var result = await PayServiceProxy.GetRefundLog(request);
            var response = new ResponseModel<RefundLogResponse>
            {
                Code = result.Code,
                Message = result.Message,
            };
            if (result.Code != 1)
                return response;
            //if (result.Data.UserId != userId)
            //    return ResponseBuilder.Create<ResponseModel<RefundLogResponse>>(ResponseCode.NotOrderUser);
            response.Data = result.Data;
            return response;
        }

        public async Task<UserConnectResponse<string>> GetPafServiceUrl(PafUserTokenRequest request)
        {
            return await UserConnect.Client.UserConnectService.Instance.GetServiceUrlAsync(request);
        }

        private string GetReturnMessage(int channel)
        {
            switch (channel)
            {
                case (int)PayChannel.WxMpPay:
                case (int)PayChannel.WxOpenPay:
                    return
                    @"<xml><return_code><![CDATA[SUCCESS]]></return_code><return_msg><![CDATA[OK]]></return_msg></xml>";
                default:
                    return "success";
            }
        }

        List<ChannelInfo> FilterChannels(List<ChannelInfo> payChannels,
            bool supportAliOpenPay)
        {
            var aliapp = payChannels.FirstOrDefault(a => a.Channel == (int)PayChannel.AliAppPayV1);
            var aliwap = payChannels.FirstOrDefault(a => a.Channel == (int)PayChannel.AliWapPayV1);
            var aliappNew = payChannels.FirstOrDefault(a => a.Channel == (int)PayChannel.AliAppPay);
            var aliwapNew = payChannels.FirstOrDefault(a => a.Channel == (int)PayChannel.AliWapPay);
            var aliJs = payChannels.FirstOrDefault(a => a.Channel == (int)PayChannel.AliJsPay);
            //如果不支持新版支付宝支付
            if (!supportAliOpenPay && aliappNew != null)
                payChannels.Remove(aliappNew);
            else if (aliapp != null && aliappNew != null)
                payChannels.Remove(aliapp);
            if (aliwap != null && aliwapNew != null)
                payChannels.Remove(aliwap);
            if (aliJs != null && aliwapNew != null)
                payChannels.Remove(aliwapNew);

            //如果有微信免密支付，将微信免密支付提高到第一位
            if (payChannels.Any(l => l.Channel == (int)PayChannel.WxNoSec))
            {
                var wxNoSec = payChannels.Where(l => l.Channel == (int)PayChannel.WxNoSec).FirstOrDefault();
                payChannels.Remove(wxNoSec);
                payChannels.Insert(0, wxNoSec);
            }

            return payChannels;
        }

        List<PayChannel> FilterChannels(Mall.Enum.DataSource dataSource, List<PayChannel> payChannels, bool supportAliOpenPay)
        {
            List<PayChannel> availableChannels = new List<PayChannel>();
            switch (dataSource)
            {
                case Mall.Enum.DataSource.Android:
                case Mall.Enum.DataSource.IOS:
                    //只能使用支付宝网页+微信开放平台，优先使用支付宝开放平台账号
                    if (payChannels.Contains(PayChannel.AliAppPay) && supportAliOpenPay)
                        availableChannels.Add(PayChannel.AliAppPay);
                    else if (payChannels.Contains(PayChannel.AliAppPayV1))
                        availableChannels.Add(PayChannel.AliAppPayV1);
                    if (payChannels.Contains(PayChannel.WxOpenPay))
                        availableChannels.Add(PayChannel.WxOpenPay);
                    break;
                case Mall.Enum.DataSource.Web:
                    //只能使用支付宝网页，优先使用开放平台账号
                    if (payChannels.Contains(PayChannel.AliWapPay))
                        availableChannels.Add(PayChannel.AliWapPay);
                    else if (payChannels.Contains(PayChannel.AliWapPayV1))
                        availableChannels.Add(PayChannel.AliWapPayV1);
                    break;
                case Mall.Enum.DataSource.Weixin:
                    //只能使用微信公众号
                    if (payChannels.Contains(PayChannel.WxMpPay))
                        availableChannels.Add(PayChannel.WxMpPay);
                    break;
                default:
                    throw new NotImplementedException();
            }
            return availableChannels;
        }

        string GetSubString(string origin)
        {
            if (string.IsNullOrEmpty(origin))
            {
                return origin;
            }
            return origin.Substring(0, 4) + "****" + origin.Substring(origin.Length - 4, 4);
        }


        /// <summary>
        /// 消费回调
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<WxOffLineResponse> ConsumeCallBack(WxTradeCallBackRequest model)
        {
            var request = new WxOffLineOrderRequest
            {
                NotifyStr = model.NotifyStr,
                NonceStr = model.NonceStr,
                SignStr = model.SignStr,
                TimestampStr = model.TimestampStr
            };
            var result = await PayServiceProxy.ConsumeCallBack(request);
            _log.Info($"调用服务端支付回调接口结果:code:{result.Code},msg:{result.Message}");
            if (result.Code == 1)
            {
                return new WxOffLineResponse();
            }
            return new WxOffLineResponse("FAIL",result.Message);
        }


        public async Task<ResponseModel<PayAccountWxMpResponse>> GetWxMchInfo(WxMchIdRequest request)
        {
            var result = await PayServiceProxy.GetWxMchInfo(request);
            if (result.Code != 1)
            {
                return new ResponseModel<PayAccountWxMpResponse>
                {
                    Code = result.Code,
                    Message = result.Message,
                };
            }
            return new ResponseModel<PayAccountWxMpResponse>
            {
                Code = result.Code,
                Data = result.Data,
                Message = result.Message,
            };
        }

        /// <summary>
        /// 查询分期信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<WithHoldingPlanCalculateResponse>> PlanCalculate(WithHoldingPlanCalculateRequest request)
        {
            var result = await withHoldingServiceProxy.PlanCalculate(request);
            if (result.Code != 1)
            {
                return new ResponseModel<WithHoldingPlanCalculateResponse>
                {
                    Code = result.Code,
                    Message = result.Message,
                };
            }
            return new ResponseModel<WithHoldingPlanCalculateResponse>
            {
                Code = result.Code,
                Data = result.Data,
                Message = result.Message,
            };
        }



        /// <summary>
        /// 标记线下渠道用户授权
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<SignUserAuthResponse>> SignOfflineUserAuth(SignUserAuthRequest request)
        {
            var result = await offlineAccountServiceProxy.SignUserAuth(request);
            if (result.Code != 1)
            {
                return new ResponseModel<SignUserAuthResponse>
                {
                    Code = result.Code,
                    Message = result.Message,
                };
            }
            return new ResponseModel<SignUserAuthResponse>
            {
                Code = result.Code,
                Data = result.Data,
                Message = result.Message,
            };
        }


        /// <summary>
        /// 标记线下渠道用户授权
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<QueryUserAuthStatusResponse>> QueryUserAuthStatus(QueryUserAuthStatusRequest request)
        {
            var result = await offlineAccountServiceProxy.QueryUserAuthStatus(request);
            if (result.Code != 1)
            {
                return new ResponseModel<QueryUserAuthStatusResponse>
                {
                    Code = result.Code,
                    Message = result.Message,
                };
            }
            return new ResponseModel<QueryUserAuthStatusResponse>
            {
                Code = result.Code,
                Data = result.Data,
                Message = result.Message,
            };
        }


        /// <summary>
        /// 上传支付参数结果
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<UploadPayParamsResultResponse>> UploadPayParamsResult(UploadPayParamsResultRequest request)
        {
            var result = await PayServiceProxy.UploadPayParamsResult(request);
            if (result.Code != 1)
            {
                return new ResponseModel<UploadPayParamsResultResponse>
                {
                    Code = result.Code,
                    Message = result.Message,
                };
            }
            return new ResponseModel<UploadPayParamsResultResponse>
            {
                Code = result.Code,
                Data = result.Data,
                Message = result.Message,
            };
        }

        /// <summary>
        /// 查询用户积分带提交状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<QueryUserPointCommitStatusResponse>> QueryUserPointCommitStatus(QueryUserPointCommitStatusRequest request)
        {
            var result = await offlineAccountServiceProxy.QueryUserPointCommitStatus(request);
            if (result.Code != 1)
            {
                return new ResponseModel<QueryUserPointCommitStatusResponse>
                {
                    Code = result.Code,
                    Message = result.Message,
                };
            }
            return new ResponseModel<QueryUserPointCommitStatusResponse>
            {
                Code = result.Code,
                Data = result.Data,
                Message = result.Message,
            };
        }


        /// <summary>
        /// 商圈进入
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<BusinessCircleEntranceResponse>> BusinessCircleEntrance(BusinessCircleEntranceRequest request)
        {
            var result = await businessCircleServiceProxy.Entrance(request);
            if (result.Code != 1)
            {
                return new ResponseModel<BusinessCircleEntranceResponse>
                {
                    Code = result.Code,
                    Message = result.Message,
                };
            }
            return new ResponseModel<BusinessCircleEntranceResponse>
            {
                Code = result.Code,
                Data = result.Data,
                Message = result.Message,
            };
        }

        /// <summary>
        /// 统一关闭订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<OrderUnifiedClosedResponse>> UnifiedClosedOrder(OrderUnifiedClosedRequest request)
        {
            var result = await PayServiceProxy.UnifiedClosedOrder(request);
            if (result.Code != 1)
            {
                return new ResponseModel<OrderUnifiedClosedResponse>
                {
                    Code = result.Code,
                    Message = result.Message,
                };
            }
            return new ResponseModel<OrderUnifiedClosedResponse>
            {
                Code = result.Code,
                Data = result.Data,
                Message = result.Message,
            };
        }

    }
}
