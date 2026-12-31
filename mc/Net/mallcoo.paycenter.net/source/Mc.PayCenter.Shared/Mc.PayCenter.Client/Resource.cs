namespace Mc.PayCenter.Client
{
    /// <summary>
    /// 服务端接口地址
    /// </summary>
    public struct Resource
    {
        #region 资金管理

        /// <summary>
        /// 查询店铺相关资金情况
        /// </summary>
        public const string FundBalanceQuery = "Fund/FundBalanceQuery/";

        /// <summary>
        /// 资金提现
        /// </summary>
        public const string FundWithdraw = "Fund/FundWithdraw/";

        /// <summary>
        /// 提现记录，支持分页
        /// </summary>
        public const string FundWithDrawRecord = "Fund/FundWithDrawRecord/";

        /// <summary>
        /// 查询单次提现的明细数据
        /// </summary>
        public const string FundWithDrawRecordDetail = "Fund/FundWithDrawRecordDetail/";
        /// <summary>
        /// 渠道账号信息查询
        /// </summary>
        public const string ChannelAccountInfoQuery = "Fund/ChannelAccountInfoQuery/";
        /// <summary>
        /// 电商账单获取记录
        /// </summary>
        public const string GetBillAcquireRecord = "Fund/GetBillAcquireRecord/";
        /// <summary>
        /// 创建电商账单导出任务
        /// </summary>
        public const string CreateBillExportTask = "Fund/CreateBillExportTask/";

        /// <summary>
        /// 查询店铺收支详情
        /// </summary>
        public const string QueryFundReceiptExpense = "Fund/FundReceiptExpenseQuery/";

        /// <summary>
        /// 查询商户收款详情--分账业务
        /// </summary>
        public const string QueryShopPaymentDetail = "Fund/ShopPaymentDetailQuery/";

        #endregion

        #region 分账相关接口

        /// <summary>
        /// 分账相关接口
        /// </summary>
        public const string SharingFinishOrder = "Sharing/SharingFinishOrder";


        /// <summary>
        /// 创建异步分账相关接口
        /// </summary>
        public const string AsyncCreateShareOrder = "Sharing/AsyncCreateShareOrder";


        #endregion

        #region MyRegion

        /// <summary>
        /// 提供服务商相关账号数据查询
        /// </summary>
        public const string GetPlatformAccounts = "PayAccount/GetPlatformAccounts";

        #endregion

        /// <summary>
        /// 创建支付单
        /// </summary>
        public const string CreateOrder = "Payment/CreateOrder/";

        /// <summary>
        /// 创建支付单
        /// </summary>
        public const string NewCreateOrder = "Combine/CreateOrder/";
        /// <summary>
        /// 获取支付参数
        /// </summary>
        public const string PayParams = "Payment/GetPayParams/";
        /// <summary>
        /// 查询支付单
        /// </summary>
        public const string OrderQuery = "Payment/OrderQuery/";
        /// <summary>
        /// 创建退款单
        /// </summary>
        public const string CreateRefund = "Refund/CreateRefund/";

        /// <summary>
        /// 创建退款单
        /// </summary>
        public const string NewCreateRefund = "Combine/CreateRefund/";

        /// <summary>
        /// 退款单查询
        /// </summary>
        public const string RefundQuery = "Refund/RefundQuery/";
        /// <summary>
        /// 支付单支付状态查询
        /// </summary>
        public const string OrderStateQuery = "Payment/OrderStateQuery/";

        /// <summary>
        /// 支付单支付状态查询
        /// </summary>
        public const string OrderNewStateQuery = "Combine/OrderStateQuery/";

        /// <summary>
        /// 支付回调
        /// </summary>
        public const string CallBack = "CallBack/PayCallBack/";

        /// <summary>
        /// 支付回调
        /// </summary>
        public const string CmbSignCallBack = "CallBack/CmbUserSignCallBack/";

        /// <summary>
        /// 退款回调
        /// </summary>
        public const string RefundCallBack = "CallBack/RefundCallBack";
        /// <summary>
        /// 获取支持的支付渠道
        /// </summary>
        public const string PayChannels = "PayAccount/GetPayChannel/";
        /// <summary>
        /// 获取支持的支付渠道
        /// </summary>
        public const string PayAccount = "PayAccount/GetPayAccount/";

        /// <summary>
        /// 通过商场ID和应用类型获取账号信息,只提供微信公众号的服务商模式使用
        /// </summary>
        public const string PayAccountWxMp = "PayAccount/GetPayAccountWxMp/";

        /// <summary>
        /// 关闭支付单
        /// </summary>
        public const string CloseOrder = "Payment/CloseOrder/";
        /// <summary>
        /// 获取支付日志
        /// </summary>
        public const string GetOrderInfo = "Payment/GetOrderInfo/";
        /// <summary>
        /// 获取支付日志
        /// </summary>
        public const string GetCombineOrderInfo = "combine/GetOrderInfo/";
        /// <summary>
        /// 获取退款单日志
        /// </summary>
        public const string GetRefundLog = "Refund/GetRefundLog/";
        ///<summary>
        /// 根据支付单获取支持的支付渠道
        /// </summary>
        public const string PayChannelsOrderNo = "PayAccount/GetPayChannelByOrderNo/";
        /// <summary>
        /// 支付宝免密支付
        /// </summary>
        public const string AliNoSecPay = "Payment/AliNoSecPay/";
        /// <summary>
        /// 微信免密支付
        /// </summary>
        public const string WxNoSecPay = "Payment/WxNoSecPay/";
        /// <summary>
        /// 获取支付宝用户ID
        /// </summary>
        public const string GetAliOpenId = "PayAccount/GetAliOpenId/";

        /// <summary>
        /// 获取默认支付宝应用的openid
        /// </summary>
        public const string GetDefaultAliOpenId = "PayAccount/GetDefaultAliOpenId/";

        /// <summary>
        /// 
        /// </summary>
        public const string GetDefaultAliPayAuth = "PayAccount/GetDefaultAliPayAuth";

        /// <summary>
        /// 招商银行签约
        /// </summary>
        public const string CmbUserSign = "UserSign/Sign/";

        /// <summary>
        /// 查询是否已经签约
        /// </summary>
        public const string CmbCheckSign = "UserSign/CmbCheckSign/";

        /// <summary>
        /// 待手动退款订单数量查询，提供给mp后台
        /// </summary>
        public const string GetManualRefundOrder = "Refund/GetManualRefundOrder/";

        /// <summary>
        /// 招行免密支付
        /// </summary>
        public const string CmbNoSecPay = "Payment/CmbNoSecPay/";

        /// <summary>
        /// 通过商场ID和应用类型,支付渠道获取账号信息
        /// </summary>
        public const string PayAccountCommon = "PayAccount/GetPayAccountCommon/";

        /// <summary>
        /// 获取微信商圈商户号信息
        /// </summary>
        public const string GetWxMchPayAccount = "PayAccount/GetWxMchPayAccount/";

        /// <summary>
        /// 京东免密支付
        /// </summary>
        public const string JdNoSecPay = "Payment/JdNoSecPay/";

        /// <summary>
        /// 获取开通渠道账户需要的参数
        /// </summary>
        public const string AccountGetSignParams = "Account/GetSignParams";

        /// <summary>
        /// 签约回调
        /// </summary>
        public const string AccountSignCallback = "Account/SignCallback";

        /// <summary>
        /// 分期试算
        /// </summary>
        public const string WithHoldingPlanCalculate = "WithHolding/PlanCalculate";

        /// <summary>
        /// 标记用户签约
        /// </summary>
        public const string OfflineAccountSignUserAuth = "OfflineAccount/SignUserAuth";

        /// <summary>
        /// 微信支付分免密支付
        /// </summary>
        public const string WxPointNoSecPay = "Payment/WxPointNoSecPay/";

        /// <summary>
        /// 支付宝小程序一键支付
        /// </summary>
        public const string AliMinOneKeyPay = "Payment/AliMinOneKeyPay/";

        /// <summary>
        /// 查询用户授权状态
        /// </summary>
        public const string OfflineAccountQueryUserAuthStatus = "OfflineAccount/QueryUserAuthStatus";
        /// <summary>
        /// 查询用户待提交积分状态
        /// </summary>
        public const string OfflineAccountQueryUserPointCommitStatus = "OfflineAccount/QueryUserPointCommitStatus";
        /// <summary>
        /// 商圈进入
        /// </summary>
        public const string BusinessCircleEntrance = "BusinessCircle/Entrance";


        #region 进件相关

        /// <summary>
        /// 微信二級商戶進件
        /// </summary>
        public const string SumitWxApplyMent = "WxBusiness/CreateApplyMentOrder/";
        /// <summary>
        /// 微信上傳圖片
        /// </summary>
        public const string WxMediaUpload = "WxBusiness/WxMediaUpload/";
        /// <summary>
        /// 修改结算信息
        /// </summary>
        public const string ModifySettlementInfo = "WxBusiness/ModifySettlementInfo/";

        /// <summary>
        /// 获取商户收款账号
        /// </summary>
        public const string GetShopPayAccounts = "PayAccount/GetShopPayAccounts/";

        /// <summary>
        /// 获取基础数据
        /// </summary>
        public const string GetBasicMessage = "BasicMsg/GetBasicMessage/";
        /// <summary>
        /// 验证打款金额
        /// </summary>
        public const string SubmitVerifyAmount = "ApplyBusiness/SubmitVerifyAmount/";

        /// <summary>
        /// 获取商户进件相关信息
        /// </summary>
        public const string GetAccountApplyMessage = "ApplyBusiness/GetAccountApplyMessage/";
        /// <summary>
        /// 添加分账接收方
        /// </summary>
        public const string SubmitAddShareProfitReceiver = "ApplyBusiness/AddShareProfitReceiver/";

        /// <summary>
        /// 附件上传
        /// </summary>
        public const string AttachUploadSubmit = "ApplyBusiness/SubmitAttachUpload/";

        #endregion


        #region  线下消费相关
        /// <summary>
        /// 云闪付交易
        /// </summary>
        public const string YunShanFuTrade = "OffLineCallback/YunShanFuTrade";

        #endregion


        #region 开票相关

        /// <summary>
        /// 创建开票订单
        /// </summary>
        public const string CreateInvoiceOrder = "Invoice/CreateInvoiceOrder/";


        /// <summary>
        /// 查询店铺手续费信息
        /// </summary>
        public const string QueryShopChargeInfo = "Invoice/ShopChargeInfoQuery/";

        #endregion



        #region  上传支付参数结果

        /// <summary>
        /// 上传支付参数结果
        /// </summary>
        public const string UploadPayParamsResult = "Payment/UploadPayParamsResult/";

        #endregion




        #region 支付渠道相关

        /// <summary>
        /// 获取支持的支付渠道列表
        /// </summary>
        public const string PayChannelSupportListAsync = "PayChannel/GetPayChannelSupportList";
        #endregion

        

        #region 获取商户支付账号相关

        /// <summary>
        /// 根据shopIds获取商户支付账号
        /// </summary>
        public const string GetShopPayAccountsByShopIds = "PayAccount/GetShopPayAccountsByShopIds/";


        /// <summary>
        /// 获取平台商场收款账号
        /// </summary>
        public const string GetPlatformMallPayAccounts = "PayAccount/GetPlatformMallPayAccounts/";


        /// <summary>
        /// 获取商场平台支付渠道
        /// </summary>
        public const string GetMallPlatformPayChannel = "PayAccount/GetMallPlatformPayChannel/";


        /// <summary>
        /// 获取分账支付账号路径
        /// </summary>
        public const string GetSharePayAccountUrl = "PayAccount/GetSharePayAccount/";

        #endregion
        #region  统一关闭订单
        /// <summary>
        /// 统一关闭订单
        /// </summary>
        public const string UnifiedClosedOrder = "Combine/UnifiedClosedOrder/";

        #endregion

        #region 报关

        /// <summary>
        /// 报关
        /// </summary>
        public const string CustomDeclareOrder = "CustomDeclare/CustomDeclareOrder";
        /// <summary>
        /// 获取报关单信息
        /// </summary>
        public const string GetCustomDeclareOrderInfo = "CustomDeclare/GetCustomDeclareOrderInfo";


        

        #endregion

        #region 资金出境

        /// <summary>
        /// 资金出境信息完善
        /// </summary>
        public const string OrderFundOverseaMsgComplete = "FundOversea/OrderFundOverseaMsgComplete";
        /// <summary>
        /// 创建支付中心资金出境单
        /// </summary>
        public const string CreatePayFundOverseaOrder = "FundOversea/CreatePayFundOverseaOrder";

        /// <summary>
        /// 获取可出境订单列表
        /// </summary>
        public const string GetShopOrderListCanFundOverSea = "FundOversea/GetShopOrderListCanFundOverSea";


        /// <summary>
        /// 创建临时出境批次单
        /// </summary>
        public const string CreateTempFundOverseaBatch = "FundOversea/CreateTempFundOverseaBatch";

        /// <summary>
        /// 得到临时出境数据
        /// </summary>
        public const string GetTempFundOverseaOrder = "FundOversea/GetTempFundOverseaOrder";
        /// <summary>
        /// 申请资金出境
        /// </summary>
        public const string ApplyFundOversea = "FundOversea/CreateFundOverseaOrderBatch";
        /// <summary>
        /// 查询资金出境申请记录
        /// </summary>
        public const string QueryFundOverseaRecordList = "FundOversea/GetFundOverseaRecordList";
        /// <summary>
        /// 查询商户资金出境详情
        /// </summary>
        public const string QueryShopFundOverseaDetail = "FundOversea/ShopFundOverseaDetailQuery";

        /// <summary>
        /// 资金出境余额查询
        /// </summary>
        public const string QueryFundOverseaPoolAmount = "FundOversea/GetFundOverseaPoolAmount";

        #endregion
    }
}
