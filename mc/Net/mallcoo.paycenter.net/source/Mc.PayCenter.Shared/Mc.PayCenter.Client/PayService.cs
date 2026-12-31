using Mc.PayCenter.Protocol;
using Mc.PayCenter.Protocol.Responses;
using Raven.Rpc.HttpProtocol;
using System;
using System.Threading.Tasks;

namespace Mc.PayCenter.Client
{
    /// <summary>
    /// MallCoo支付服务
    /// </summary>
    public partial class PayService
    {

        private static RpcHttpClient _client;
        /// <summary>
        /// 初始化支付中心
        /// </summary>
        public static void Init(RpcHttpClient client)
        {
            _instance = new PayService(client);
        }

        private PayService(RpcHttpClient client)
        {
            _client = client;
        }

        private static PayService _instance;
        /// <summary>
        /// 单例
        /// </summary>
        public static PayService Instance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行PayService.Init()初始化");
                }
                return _instance;
            }
        }

        #region 异步接口
        /// <summary>
        /// 生成支付单接口
        /// </summary>
        /// <param name="order">订单数据</param>
        /// <returns>支付单ID</returns>
        public async Task<PayResponse<PayOrderResponse>> CreatePayOrderAsync(PayOrderRequest order)
        {
            return await _client.PostAsync<PayOrderRequest, PayResponse<PayOrderResponse>>(Resource.CreateOrder, order);
        }

        /// <summary>
        /// 生成支付单接口
        /// </summary>
        /// <param name="order">订单数据</param>
        /// <returns>支付单ID</returns>
        public async Task<PayResponse<CombinePayOrderResponse>> CreatePayOrderAsync(CombineOrderRequest order)
        {
            return await _client.PostAsync<CombineOrderRequest, PayResponse<CombinePayOrderResponse>>(Resource.NewCreateOrder, order);
        }

        /// <summary>
        /// 发起支付，返回支付需要的参数
        /// </summary>
        /// <returns></returns>
        public async Task<PayResponse<PayParams>> PayInvokeAsync(PayRequest request)
        {
            return await _client.PostAsync<PayRequest, PayResponse<PayParams>>(Resource.PayParams, request);
        }
        /// <summary>
        /// 查询支付单
        /// </summary>
        /// <param name="request"></param>
        /// <returns>返回支付单支付信息</returns>
        public async Task<PayResponse<PayOrderResponse>> OrderQueryAsync(OrderQueryRequest request)
        {
            return await _client.PostAsync<OrderQueryRequest, PayResponse<PayOrderResponse>>(Resource.OrderQuery, request);
        }
        /// <summary>
        /// 查询支付单状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<PayOrderStatus>> OrderStateQueryAsync(OrderQueryRequest request)
        {
            return await _client.PostAsync<OrderQueryRequest, PayResponse<PayOrderStatus>>(Resource.OrderStateQuery, request);
        }

        /// <summary>
        /// 查询支付单状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<NewPayOrderStatus>> OrderNewStateQueryAsync(OrderQueryRequest request)
        {
            return await _client.PostAsync<OrderQueryRequest, PayResponse<NewPayOrderStatus>>(Resource.OrderNewStateQuery, request);
        }

        /// <summary>
        /// 退款请求接口
        /// </summary>
        /// <returns></returns>
        public async Task<PayResponse<RefundResponse>> RefundAsync(RefundRequest request)
        {
            return await _client.PostAsync<RefundRequest, PayResponse<RefundResponse>>(Resource.CreateRefund, request);
        }

        /// <summary>
        /// 退款请求接口
        /// </summary>
        /// <returns></returns>
        public async Task<PayResponse<RefundResponse>> RefundAsync(NewRefundRequest request)
        {
            return await _client.PostAsync<NewRefundRequest, PayResponse<RefundResponse>>(Resource.NewCreateRefund, request);
        }

        /// <summary>
        /// 退款查询接口
        /// </summary>
        /// <param name="request">退款单号</param>
        /// <returns></returns>
        public async Task<PayResponse<RefundResponse>> RefundQueryAsync(OrderQueryRequest request)
        {
            return
                await _client.PostAsync<OrderQueryRequest, PayResponse<RefundResponse>>(Resource.RefundQuery, request);
        }
        /// <summary>
        /// 支付回调
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<string>> CallBackAsync(CallBackRequest request)
        {
            return await _client.PostAsync<CallBackRequest, PayResponse<string>>(Resource.CallBack, request);
        }

        /// <summary>
        /// 招商银行签名成功回调
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<string>> CmbSignCallBack(CmbUserSignCallBackRequest request)
        {
            return await _client.PostAsync<CmbUserSignCallBackRequest, PayResponse<string>>(Resource.CmbSignCallBack, request);
        }

        /// <summary>
        /// 支付回调
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse> RefundCallBackAsync(CallBackRequest request)
        {
            return await _client.PostAsync<CallBackRequest, PayResponse>(Resource.RefundCallBack, request);
        }
        ///// <summary>
        ///// 获取支持的支付单号
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //public async Task<PayResponse<List<PayChannel>>> GetPayChannelsAsync(PayChannelRequest request)
        //{
        //    return await _client.PostAsync<PayChannelRequest, PayResponse<List<PayChannel>>>(Resource.PayChannels, request);
        //}
        ///// <summary>
        ///// 根据支付单号获取支持的支付单号
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //public async Task<PayResponse<List<PayChannel>>> GetPayChannelsByOrderNoAsync(OrderQueryRequest request)
        //{
        //    return  await _client.PostAsync<OrderQueryRequest, PayResponse<List<PayChannel>>>(Resource.PayChannelsOrderNo, request);
        //}
        /// <summary>
        /// 获取支付账户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<PayAccountResponse>> GetPayAccountAsync(PayAccountRequest request)
        {
            return
                await _client.PostAsync<PayAccountRequest, PayResponse<PayAccountResponse>>(Resource.PayAccount, request);
        }
        ///// <summary>
        ///// 关闭支付单
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //public async Task<PayResponse> CloseOrderAsync(OrderQueryRequest request)
        //{
        //    return
        //        await _client.PostAsync<OrderQueryRequest, PayResponse>(Resource.CloseOrder, request);
        //}
        /// <summary>
        /// 获取订单日志
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<PayOrderLogResponse>> GetOrderInfoAsync(OrderLogRequest request)
        {
            if (request.OrderId.StartsWith("CO"))
            {
                return await _client.PostAsync<OrderLogRequest, PayResponse<PayOrderLogResponse>>(Resource.GetCombineOrderInfo, request);
            }
            return await _client.PostAsync<OrderLogRequest, PayResponse<PayOrderLogResponse>>(Resource.GetOrderInfo, request);
        }
        /// <summary>
        /// 获取退款单日志
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<RefundLogResponse>> GetRefundLogsAsync(OrderLogRequest request)
        {
            return
                await _client.PostAsync<OrderLogRequest, PayResponse<RefundLogResponse>>(Resource.GetRefundLog, request);
        }
        /// <summary>
        /// 支付宝免密支付
        /// </summary>
        /// <param name="order">订单数据</param>
        /// <returns>支付单ID</returns>
        public async Task<PayResponse<AliNoSecResult>> AliNoSecPayAsync(PayOrderRequest order)
        {
            return await _client.PostAsync<PayOrderRequest, PayResponse<AliNoSecResult>>(Resource.AliNoSecPay, order);
        }
        /// <summary>
        /// 微信免密支付
        /// </summary>
        /// <param name="order">订单数据</param>
        /// <returns>支付单ID</returns>
        public Task<PayResponse<WxNoSecResult>> WxNoSecPayAsync(PayOrderRequest order)
        {
            return _client.PostAsync<PayOrderRequest, PayResponse<WxNoSecResult>>(Resource.WxNoSecPay, order);
        }
        /// <summary>
        /// 获取支付宝用户ID
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<string>> GetAliOpenIdAsync(AliUidRequest request)
        {
            return await _client.PostAsync<AliUidRequest, PayResponse<string>>(Resource.GetAliOpenId, request);
        }



        /// <summary>
        /// 通过商场ID和应用类型获取账号信息,只提供微信公众号的服务商模式使用
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<PayAccountWxMpResponse>> GetPayAccountWxMpAsync(PayAccountWxMpRequest request)
        {
            return await _client.PostAsync<PayAccountWxMpRequest, PayResponse<PayAccountWxMpResponse>>(Resource.PayAccountWxMp, request);
        }

        /// <summary>
        /// 招商银行一网通签约
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<UserSignResponse>> CmbUserSignAsync(UserSignRequest request)
        {
            return await _client.PostAsync<UserSignRequest, PayResponse<UserSignResponse>>(Resource.CmbUserSign, request);
        }

        /// <summary>
        /// 查询是否已经签约招行一网通
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<CmbCheckSignResponse>> CmbCheckSignAsync(CmbCheckSignRequest request)
        {
            return await _client.PostAsync<CmbCheckSignRequest, PayResponse<CmbCheckSignResponse>>(Resource.CmbCheckSign, request);
        }

        /// <summary>
        /// 待手动退款订单数量查询，提供给mp后台
        /// </summary>
        /// <returns></returns>
        public async Task<PayResponse<ManualRefundOrderResponse>> GetManualRefundOrderAsync(ManualRefundOrderRequest request)
        {
            return await _client.PostAsync<ManualRefundOrderRequest, PayResponse<ManualRefundOrderResponse>>(Resource.GetManualRefundOrder, request);
        }
        /// <summary>
        /// 招行免密支付
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task<PayResponse<CmbNoSecResult>> CmbNoSecPayAsync(PayOrderRequest order)
        {
            return await _client.PostAsync<PayOrderRequest, PayResponse<CmbNoSecResult>>(Resource.CmbNoSecPay, order);
        }
        /// <summary>
        /// 通过商场ID和应用类型,支付渠道获取账号信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<PayAccountCommonResponse>> GetPayAccountCommonAsync(PayAccountCommonRequest request)
        {
            return await _client.PostAsync<PayAccountCommonRequest, PayResponse<PayAccountCommonResponse>>(Resource.PayAccountCommon, request);
        }


        /// <summary>
        /// 获取微信商圈支付账号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<PayAccountWxMpResponse>> GetWxMchPayAccountAsync(WxMchIdRequest request)
        {
            return await _client.PostAsync<WxMchIdRequest, PayResponse<PayAccountWxMpResponse>>(Resource.GetWxMchPayAccount, request);
        }
        /// <summary>
        /// /提交微信二级商户进件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<ApplyMentOrderResponse>> SumitWxApplyMentAsync(ApplyMentOrderRequest request)
        {
            return await _client.PostAsync<ApplyMentOrderRequest, PayResponse<ApplyMentOrderResponse>>(Resource.SumitWxApplyMent, request);
        }

        /// <summary>
        /// 微信上传图片获取Media
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<MediaUploadResponse>> WxMediaUploadAsync(MediaUploadRequest request)
        {
            return await _client.PostAsync<MediaUploadRequest, PayResponse<MediaUploadResponse>>(Resource.WxMediaUpload, request);
        }

        /// <summary>
        /// 微信收付通修改结算信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<ModifySettleMentResponse>> ModifySettlementInfoAsync(ModifySettleMentRequest request)
        {
            return await _client.PostAsync<ModifySettleMentRequest, PayResponse<ModifySettleMentResponse>>(Resource.ModifySettlementInfo, request);
        }

        /// <summary>
        /// 京东免密支付
        /// </summary>
        /// <param name="order">订单数据</param>
        /// <returns>支付单ID</returns>
        public Task<PayResponse<JdNoSecResult>> JdNoSecPayAsync(PayOrderRequest order)
        {
            return _client.PostAsync<PayOrderRequest, PayResponse<JdNoSecResult>>(Resource.JdNoSecPay, order);
        }

        /// <summary>
        /// 京东免密支付
        /// </summary>
        /// <param name="order">订单数据</param>
        /// <returns>支付单ID</returns>
        public Task<PayResponse<WxPointNoSecResult>> WxPointNoSecPayAsync(PayOrderRequest order)
        {
            return _client.PostAsync<PayOrderRequest, PayResponse<WxPointNoSecResult>>(Resource.WxPointNoSecPay, order);
        }
        #endregion 异步接口

        #region 同步接口
        /// <summary>
        /// 生成支付单接口
        /// </summary>
        /// <param name="order">订单数据</param>
        /// <returns>支付单ID</returns>
        public PayResponse<PayOrderResponse> CreatePayOrder(PayOrderRequest order)
        {
            return _client.Post<PayOrderRequest, PayResponse<PayOrderResponse>>(Resource.CreateOrder, order);
        }

        /// <summary>
        /// 生成支付单接口
        /// </summary>
        /// <param name="order">订单数据</param>
        /// <returns>支付单ID</returns>
        public PayResponse<CombinePayOrderResponse> CreatePayOrder(CombineOrderRequest order)
        {
            return _client.Post<CombineOrderRequest, PayResponse<CombinePayOrderResponse>>(Resource.NewCreateOrder, order);
        }

        /// <summary>
        /// 发起支付，返回支付需要的参数
        /// </summary>
        /// <returns></returns>
        public PayResponse<PayParams> PayInvoke(PayRequest request)
        {
            return _client.Post<PayRequest, PayResponse<PayParams>>(Resource.PayParams, request);
        }
        /// <summary>
        /// 查询支付单
        /// </summary>
        /// <param name="request"></param>
        /// <returns>返回支付单支付信息</returns>
        public PayResponse<PayOrderResponse> OrderQuery(OrderQueryRequest request)
        {
            return _client.Post<OrderQueryRequest, PayResponse<PayOrderResponse>>(Resource.OrderQuery, request);
        }
        /// <summary>
        /// 查询支付单状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<PayOrderStatus> OrderStateQuery(OrderQueryRequest request)
        {
            return _client.Post<OrderQueryRequest, PayResponse<PayOrderStatus>>(Resource.OrderStateQuery, request);
        }

        /// <summary>
        /// 查询支付单状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<NewPayOrderStatus> OrderNewStateQuery(OrderQueryRequest request)
        {
            return _client.Post<OrderQueryRequest, PayResponse<NewPayOrderStatus>>(Resource.OrderNewStateQuery, request);
        }

        /// <summary>
        /// 退款请求接口
        /// </summary>
        /// <returns></returns>
        public PayResponse<RefundResponse> Refund(NewRefundRequest request)
        {
            return _client.Post<NewRefundRequest, PayResponse<RefundResponse>>(Resource.NewCreateRefund, request);
        }

        /// <summary>
        /// 退款请求接口
        /// </summary>
        /// <returns></returns>
        public PayResponse<RefundResponse> Refund(RefundRequest request)
        {
            return _client.Post<RefundRequest, PayResponse<RefundResponse>>(Resource.CreateRefund, request);
        }


        /// <summary>
        /// 退款查询接口
        /// </summary>
        /// <param name="request">退款单号</param>
        /// <returns></returns>
        public PayResponse<RefundResponse> RefundQuery(OrderQueryRequest request)
        {
            return
                 _client.Post<OrderQueryRequest, PayResponse<RefundResponse>>(Resource.RefundQuery, request);
        }
        /// <summary>
        /// 支付回调
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<string> CallBack(CallBackRequest request)
        {
            return _client.Post<CallBackRequest, PayResponse<string>>(Resource.CallBack, request);
        }
        ///// <summary>
        ///// 获取支持的支付渠道
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //public  PayResponse<List<PayChannel>> GetPayChannels(PayChannelRequest request)
        //{
        //    return  _client.Post<PayChannelRequest, PayResponse<List<PayChannel>>>(Resource.PayChannels, request);
        //}
        ///// <summary>
        ///// 根据支付单号获取支持的支付单号
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //public PayResponse<List<PayChannel>> GetPayChannelsByOrderNo(OrderQueryRequest request)
        //{
        //    return _client.Post<OrderQueryRequest, PayResponse<List<PayChannel>>>(Resource.PayChannelsOrderNo, request);
        //}
        /// <summary>
        /// 获取支付账户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<PayAccountResponse> GetPayAccount(PayAccountRequest request)
        {
            return
                 _client.Post<PayAccountRequest, PayResponse<PayAccountResponse>>(Resource.PayAccount, request);
        }
        ///// <summary>
        ///// 关闭支付单
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //public PayResponse CloseOrder(OrderQueryRequest request)
        //{
        //    return
        //         _client.Post<OrderQueryRequest, PayResponse>(Resource.CloseOrder, request);
        //}
        /// <summary>
        /// 获取订单日志
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<PayOrderLogResponse> GetOrderInfo(OrderLogRequest request)
        {
            if (request.OrderId.StartsWith("CO"))
            {
                return _client.Post<OrderLogRequest, PayResponse<PayOrderLogResponse>>(Resource.GetCombineOrderInfo, request);
            }
            return _client.Post<OrderLogRequest, PayResponse<PayOrderLogResponse>>(Resource.GetOrderInfo, request);
        }

        /// <summary>
        /// 获取退款单日志
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<RefundLogResponse> GetRefundLogs(OrderLogRequest request)
        {
            return
                 _client.Post<OrderLogRequest, PayResponse<RefundLogResponse>>(Resource.GetRefundLog, request);
        }
        /// <summary>
        /// 支付宝免密支付
        /// </summary>
        /// <param name="order">订单数据</param>
        /// <returns>支付单ID</returns>
        public PayResponse<AliNoSecResult> AliNoSecPay(PayOrderRequest order)
        {
            return _client.Post<PayOrderRequest, PayResponse<AliNoSecResult>>(Resource.AliNoSecPay, order);
        }
        /// <summary>
        /// 微信免密支付
        /// </summary>
        /// <param name="order">订单数据</param>
        /// <returns>支付单ID</returns>
        public PayResponse<WxNoSecResult> WxNoSecPay(PayOrderRequest order)
        {
            return _client.Post<PayOrderRequest, PayResponse<WxNoSecResult>>(Resource.WxNoSecPay, order);
        }

        /// <summary>
        /// 通过商场ID和应用类型获取账号信息,只提供微信公众号的服务商模式使用
        /// </summary>
        /// <param name="order">订单数据</param>
        /// <returns>支付单ID</returns>
        public PayResponse<PayAccountWxMpResponse> GetPayAccountWxMp(PayAccountWxMpRequest order)
        {
            return _client.Post<PayAccountWxMpRequest, PayResponse<PayAccountWxMpResponse>>(Resource.PayAccountWxMp, order);
        }

        /// <summary>
        /// 招商银行一网通签约
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<UserSignResponse> CmbUserSign(UserSignRequest request)
        {
            return _client.Post<UserSignRequest, PayResponse<UserSignResponse>>(Resource.CmbUserSign, request);
        }

        /// <summary>
        /// 查询是否已经签约招行一网通
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<CmbCheckSignResponse> CmbCheckSign(CmbCheckSignRequest request)
        {
            return _client.Post<CmbCheckSignRequest, PayResponse<CmbCheckSignResponse>>(Resource.CmbCheckSign, request);
        }

        /// <summary>
        /// 待手动退款订单数量查询，提供给mp后台
        /// </summary>
        /// <returns></returns>
        public PayResponse<ManualRefundOrderResponse> GetManualRefundOrder(ManualRefundOrderRequest request)
        {
            return _client.Post<ManualRefundOrderRequest, PayResponse<ManualRefundOrderResponse>>(Resource.GetManualRefundOrder, request);
        }


        /// <summary>
        /// 招行免密支付
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public PayResponse<CmbNoSecResult> CmbNoSecPay(PayOrderRequest order)
        {
            return _client.Post<PayOrderRequest, PayResponse<CmbNoSecResult>>(Resource.CmbNoSecPay, order);
        }
        /// <summary>
        /// 通过商场ID和应用类型,支付渠道获取账号信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<PayAccountCommonResponse> GetPayAccountCommon(PayAccountCommonRequest request)
        {
            return _client.Post<PayAccountCommonRequest, PayResponse<PayAccountCommonResponse>>(Resource.PayAccountCommon, request);
        }
        /// <summary>
        /// 获取微信商圈支付账号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<PayAccountWxMpResponse> GetWxMchPayAccount(WxMchIdRequest request)
        {
            return _client.Post<WxMchIdRequest, PayResponse<PayAccountWxMpResponse>>(Resource.GetWxMchPayAccount, request);
        }

        /// <summary>
        /// 提交微信二级商户进件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<ApplyMentOrderResponse> SumitWxApplyMent(ApplyMentOrderRequest request)
        {
            return _client.Post<ApplyMentOrderRequest, PayResponse<ApplyMentOrderResponse>>(Resource.SumitWxApplyMent, request);
        }
        /// <summary>
        /// 微信上传图片获取Media
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<MediaUploadResponse> WxMediaUpload(MediaUploadRequest request)
        {
            return _client.Post<MediaUploadRequest, PayResponse<MediaUploadResponse>>(Resource.WxMediaUpload, request);
        }

        /// <summary>
        /// 微信收付通修改结算信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<ModifySettleMentResponse> ModifySettlementInfo(ModifySettleMentRequest request)
        {
            return _client.Post<ModifySettleMentRequest, PayResponse<ModifySettleMentResponse>>(Resource.ModifySettlementInfo, request);
        }

        /// <summary>
        /// 京东免密支付
        /// </summary>
        /// <param name="order">订单数据</param>
        /// <returns>支付单ID</returns>
        public PayResponse<JdNoSecResult> JdNoSecPay(PayOrderRequest order)
        {
            return _client.Post<PayOrderRequest, PayResponse<JdNoSecResult>>(Resource.JdNoSecPay, order);
        }

        /// <summary>
        /// 微信支付分免密支付
        /// </summary>
        /// <param name="order">订单数据</param>
        /// <returns>支付单ID</returns>
        public PayResponse<WxPointNoSecResult> WxPointNoSecPay(PayOrderRequest order)
        {
            return _client.Post<PayOrderRequest, PayResponse<WxPointNoSecResult>>(Resource.WxPointNoSecPay, order);
        }

        /// <summary>
        /// 支付宝小程序一键支付
        /// </summary>
        /// <param name="order">订单数据</param>
        /// <returns>支付单及支付宝小程序预下单结果</returns>
        public PayResponse<AliMinOneKeyPayResponse> AliMinOneKeyPay(AliMinOneKeyPayRequest order)
        {
            return _client.Post<AliMinOneKeyPayRequest, PayResponse<AliMinOneKeyPayResponse>>(Resource.AliMinOneKeyPay, order);
        }

        #endregion 同步接口

        #region 资金管理相关接口

        #region 查询店铺相关资金情况

        /// <summary>
        /// 查询店铺相关资金情况
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<FundBalanceQueryResult>> FundBalanceQueryAsync(FundBalanceQueryRequest request)
        {
            return await _client.PostAsync<FundBalanceQueryRequest, PayResponse<FundBalanceQueryResult>>(Resource.FundBalanceQuery, request);
        }

        /// <summary>
        /// 查询店铺相关资金情况
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<FundBalanceQueryResult> FundBalanceQuery(FundBalanceQueryRequest request)
        {
            return _client.Post<FundBalanceQueryRequest, PayResponse<FundBalanceQueryResult>>(Resource.FundBalanceQuery, request);
        }

        #endregion

        #region 资金提现

        /// <summary>
        /// 资金提现
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<FundWithdrawResult>> FundWithdrawAsync(FundWithdrawRequest request)
        {
            return await _client.PostAsync<FundWithdrawRequest, PayResponse<FundWithdrawResult>>(Resource.FundWithdraw, request);
        }

        /// <summary>
        /// 资金提现
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<FundWithdrawResult> FundWithdraw(FundWithdrawRequest request)
        {
            return _client.Post<FundWithdrawRequest, PayResponse<FundWithdrawResult>>(Resource.FundWithdraw, request);
        }

        #endregion

        #region 提现记录，支持分页

        /// <summary>
        /// 提现记录，支持分页
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<FundWithDrawRecordResult>> FundWithDrawRecordAsync(FundWithDrawRecordRequest request)
        {
            return await _client.PostAsync<FundWithDrawRecordRequest, PayResponse<FundWithDrawRecordResult>>(Resource.FundWithDrawRecord, request);
        }

        /// <summary>
        /// 提现记录，支持分页
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<FundWithDrawRecordResult> FundWithDrawRecord(FundWithDrawRecordRequest request)
        {
            return _client.Post<FundWithDrawRecordRequest, PayResponse<FundWithDrawRecordResult>>(Resource.FundWithDrawRecord, request);
        }

        #endregion

        #region 查询单次提现的明细数据

        /// <summary>
        /// 查询单次提现的明细数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<FundWithDrawRecordDetailResult>> FundWithDrawRecordDetailAsync(FundWithDrawRecordDetailRequest request)
        {
            return await _client.PostAsync<FundWithDrawRecordDetailRequest, PayResponse<FundWithDrawRecordDetailResult>>(Resource.FundWithDrawRecordDetail, request);
        }

        /// <summary>
        /// 查询单次提现的明细数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<FundWithDrawRecordDetailResult> FundWithDrawRecordDetail(FundWithDrawRecordDetailRequest request)
        {
            return _client.Post<FundWithDrawRecordDetailRequest, PayResponse<FundWithDrawRecordDetailResult>>(Resource.FundWithDrawRecordDetail, request);
        }

        #endregion


        #region 电商账单获取记录
        /// <summary>
        /// 电商账单获取记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<BillAcquireRecordResult>> GetBillAcquireRecordAsync(BillRecordRequest request)
        {
            return await _client.PostAsync<BillRecordRequest, PayResponse<BillAcquireRecordResult>>(Resource.GetBillAcquireRecord, request);
        }

        /// <summary>
        /// 电商账单获取记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<BillAcquireRecordResult> GetBillAcquireRecord(BillRecordRequest request)
        {
            return _client.Post<BillRecordRequest, PayResponse<BillAcquireRecordResult>>(Resource.GetBillAcquireRecord, request);
        }
        #endregion

        #region 创建账单导出任务

        /// <summary>
        /// 创建电商账单导出任务
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<bool>> CreateBillExportTaskAsync(BillExportRequest request)
        {
            return await _client.PostAsync<BillExportRequest, PayResponse<bool>>(Resource.CreateBillExportTask, request);
        }

        /// <summary>
        /// 创建电商账单导出任务
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<bool> CreateBillExportTask(BillExportRequest request)
        {
            return _client.Post<BillExportRequest, PayResponse<bool>>(Resource.CreateBillExportTask, request);
        }
        #endregion

        #region 渠道账号信息查询

        /// <summary>
        /// 渠道账号信息查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<ChannelAccountInfoResult>> ChannelAccountInfoQueryAsync(ChannelAccountInfoRequest request)
        {
            return await _client.PostAsync<ChannelAccountInfoRequest, PayResponse<ChannelAccountInfoResult>>(Resource.ChannelAccountInfoQuery, request);
        }

        /// <summary>
        /// 渠道账号信息查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<ChannelAccountInfoResult> ChannelAccountInfoQuery(ChannelAccountInfoRequest request)
        {
            return _client.Post<ChannelAccountInfoRequest, PayResponse<ChannelAccountInfoResult>>(Resource.ChannelAccountInfoQuery, request);
        }
        #endregion


        #region 查询店铺收支详情

        /// <summary>
        /// 查询店铺收支详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<FundReceiptExpenseQueryResult>> FundReceiptExpenseQueryAsync(FundReceiptExpenseQueryRequest request)
        {
            return await _client.PostAsync<FundReceiptExpenseQueryRequest, PayResponse<FundReceiptExpenseQueryResult>>(Resource.QueryFundReceiptExpense, request);
        }

        /// <summary>
        /// 查询店铺收支详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<FundReceiptExpenseQueryResult> FundReceiptExpenseQuery(FundReceiptExpenseQueryRequest request)
        {
            return _client.Post<FundReceiptExpenseQueryRequest, PayResponse<FundReceiptExpenseQueryResult>>(Resource.QueryFundReceiptExpense, request);
        }
        #endregion



        #region 查询店铺收款详情（分账相关）

        /// <summary>
        /// 查询店铺收款详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<ShopPaymentDetailResult>> GetShopPaymentDetailAsync(ShopPaymentDetailRequest request)
        {
            return await _client.PostAsync<ShopPaymentDetailRequest, PayResponse<ShopPaymentDetailResult>>(Resource.QueryShopPaymentDetail, request);
        }

        /// <summary>
        /// 查询店铺收款详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<ShopPaymentDetailResult> GetShopPaymentDetail(ShopPaymentDetailRequest request)
        {
            return _client.Post<ShopPaymentDetailRequest, PayResponse<ShopPaymentDetailResult>>(Resource.QueryShopPaymentDetail, request);
        }
        #endregion


        #endregion

        #region 分账相关接口


        #region 完结分账接口

        /// <summary>
        /// 查询单次提现的明细数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<SharingFinishOrderResult>> SharingFinishOrderAsync(SharingFinishOrderRequest request)
        {
            return await _client.PostAsync<SharingFinishOrderRequest, PayResponse<SharingFinishOrderResult>>(Resource.SharingFinishOrder, request);
        }

        /// <summary>
        /// 查询单次提现的明细数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<SharingFinishOrderResult> SharingFinishOrder(SharingFinishOrderRequest request)
        {
            return _client.Post<SharingFinishOrderRequest, PayResponse<SharingFinishOrderResult>>(Resource.SharingFinishOrder, request);
        }


        #endregion

        #endregion

        #region 商户支付账号相关接口

        /// <summary>
        /// 查询商户收款账号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<ShopPayAccountQueryResult>> GetShopPayAccountsAsync(ShopPayAccountQueryRequest request)
        {
            return await _client.PostAsync<ShopPayAccountQueryRequest, PayResponse<ShopPayAccountQueryResult>>(Resource.GetShopPayAccounts, request);
        }

        /// <summary>
        /// 查询商户收款账号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<ShopPayAccountQueryResult> GetShopPayAccounts(ShopPayAccountQueryRequest request)
        {
            return _client.Post<ShopPayAccountQueryRequest, PayResponse<ShopPayAccountQueryResult>>(Resource.GetShopPayAccounts, request);
        }
        #endregion

        #region 账号相关接口

        /// <summary>
        /// 提供服务商相关账号数据查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<PlatformAccountResult>> GetPlatformAccountsAsync(PlatformAccountRequest request)
        {
            return await _client.PostAsync<PlatformAccountRequest, PayResponse<PlatformAccountResult>>(Resource.GetPlatformAccounts, request);
        }

        /// <summary>
        /// 提供服务商相关账号数据查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<PlatformAccountResult> GetPlatformAccounts(PlatformAccountRequest request)
        {
            return _client.Post<PlatformAccountRequest, PayResponse<PlatformAccountResult>>(Resource.GetPlatformAccounts, request);
        }

        #endregion

        #region 进件业务


        /// <summary>
        /// 获取基础数据查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<string>> GetBasicMessageAsync(GetBasicMessageRequest request)
        {
            return await _client.PostAsync<GetBasicMessageRequest, PayResponse<string>>(Resource.GetBasicMessage, request);
        }

        /// <summary>
        /// 获取基础数据查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<string> GetBasicMessage(GetBasicMessageRequest request)
        {
            return _client.Post<GetBasicMessageRequest, PayResponse<string>>(Resource.GetBasicMessage, request);
        }

        /// <summary>
        /// 提交打款验证
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<bool>> SubmitVerifyAmountAsync(ApplyMentVerifyAmountRequest request)
        {
            return await _client.PostAsync<ApplyMentVerifyAmountRequest, PayResponse<bool>>(Resource.SubmitVerifyAmount, request);
        }

        /// <summary>
        /// 提交打款验证
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<bool> SubmitVerifyAmount(ApplyMentVerifyAmountRequest request)
        {
            return _client.Post<ApplyMentVerifyAmountRequest, PayResponse<bool>>(Resource.SubmitVerifyAmount, request);
        }

        /// <summary>
        /// 获取商户进件相关信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<GetAccountApplyMessageResponse>> GetAccountApplyMessageAsync(GetAccountApplyMessageRequest request)
        {
            return await _client.PostAsync<GetAccountApplyMessageRequest, PayResponse<GetAccountApplyMessageResponse>>(Resource.GetAccountApplyMessage, request);
        }

        /// <summary>
        /// 获取商户进件相关信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<GetAccountApplyMessageResponse> GetAccountApplyMessage(GetAccountApplyMessageRequest request)
        {
            return _client.Post<GetAccountApplyMessageRequest, PayResponse<GetAccountApplyMessageResponse>>(Resource.GetAccountApplyMessage, request);
        }

        /// <summary>
        /// 添加分账接收方异步
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<ProfitShareRelationMaintainResponse>> SubmitAddShareProfitReceiverAsync(ProfitShareRelationMaintainRequest request)
        {
            return await _client.PostAsync<ProfitShareRelationMaintainRequest, PayResponse<ProfitShareRelationMaintainResponse>>(Resource.SubmitAddShareProfitReceiver, request);
        }

        /// <summary>
        /// 添加分账接收方
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<ProfitShareRelationMaintainResponse> SubmitAddShareProfitReceiver(ProfitShareRelationMaintainRequest request)
        {
            return _client.Post<ProfitShareRelationMaintainRequest, PayResponse<ProfitShareRelationMaintainResponse>>(Resource.SubmitAddShareProfitReceiver, request);
        }

        /// <summary>
        /// 附件上传
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<SubmitAttachUploadResult>> SubmitAttachUploadAsync(SubmitAttachUploadRequest request)
        {
            return await _client.PostAsync<SubmitAttachUploadRequest, PayResponse<SubmitAttachUploadResult>>(Resource.AttachUploadSubmit, request);
        }

        /// <summary>
        /// 附件上传
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<SubmitAttachUploadResult> SubmitAttachUpload(SubmitAttachUploadRequest request)
        {
            return _client.Post<SubmitAttachUploadRequest, PayResponse<SubmitAttachUploadResult>>(Resource.AttachUploadSubmit, request);
        }


        #endregion


        #region 开票相关

        /// <summary>
        /// 查询店铺手续费信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<ShopChargeInfoQueryResult>> ShopChargeInfoQueryAsync(ShopChargeInfoRequest request)
        {
            return await _client.PostAsync<ShopChargeInfoRequest, PayResponse<ShopChargeInfoQueryResult>>(Resource.QueryShopChargeInfo, request);
        }


        /// <summary>
        /// 查询店铺手续费信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<ShopChargeInfoQueryResult> ShopChargeInfoQuery(ShopChargeInfoRequest request)
        {
            return _client.Post<ShopChargeInfoRequest, PayResponse<ShopChargeInfoQueryResult>>(Resource.QueryShopChargeInfo, request);
        }

        /// <summary>
        /// 创建开票订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<CreateInvoiceOrderResult>> CreateInvoiceOrderAsync(CreateInvoiceOrderRequest request)
        {
            return await _client.PostAsync<CreateInvoiceOrderRequest, PayResponse<CreateInvoiceOrderResult>>(Resource.CreateInvoiceOrder, request);
        }

        /// <summary>
        /// 创建开票订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<CreateInvoiceOrderResult> CreateInvoiceOrder(CreateInvoiceOrderRequest request)
        {
            return _client.Post<CreateInvoiceOrderRequest, PayResponse<CreateInvoiceOrderResult>>(Resource.QueryShopChargeInfo, request);
        }

        #endregion



        #region 上传支付参数结果


        /// <summary>
        /// 获取微信商圈支付账号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<UploadPayParamsResultResponse>> UploadPayParamsResultAsync(UploadPayParamsResultRequest request)
        {
            return await _client.PostAsync<UploadPayParamsResultRequest, PayResponse<UploadPayParamsResultResponse>>(Resource.UploadPayParamsResult, request);
        }


        /// <summary>
        /// 查询店铺手续费信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<UploadPayParamsResultResponse> UploadPayParamsResult(UploadPayParamsResultRequest request)
        {
            return _client.Post<UploadPayParamsResultRequest, PayResponse<UploadPayParamsResultResponse>>(Resource.UploadPayParamsResult, request);
        }


        #endregion


        #region 统一关闭订单


        /// <summary>
        /// 统一关闭订单异步接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<OrderUnifiedClosedResponse>> UnifiedClosedOrderAsync(OrderUnifiedClosedRequest request)
        {
            return await _client.PostAsync<OrderUnifiedClosedRequest, PayResponse<OrderUnifiedClosedResponse>>(Resource.UnifiedClosedOrder, request);
        }


        /// <summary>
        /// 统一关闭订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PayResponse<OrderUnifiedClosedResponse> UnifiedClosedOrder(OrderUnifiedClosedRequest request)
        {
            return _client.Post<OrderUnifiedClosedRequest, PayResponse<OrderUnifiedClosedResponse>>(Resource.UnifiedClosedOrder, request);
        }


        #endregion

    }
}
