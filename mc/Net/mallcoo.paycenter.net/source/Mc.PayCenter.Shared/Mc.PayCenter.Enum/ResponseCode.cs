using System.ComponentModel;

namespace Mc.PayCenter.Enum
{
    public enum ResponseCode
    {
        /// <summary>
        /// 未知异常
        /// </summary>
        [Description("系统异常，请稍后再试")]
        Error = -1,
        /// <summary>
        /// 失败
        /// </summary>
        [Description("失败")]
        Fail = 0,
        /// <summary>
        /// 成功
        /// </summary>
        [Description("成功")]
        Success = 1,

        /// <summary>
        /// 系统繁忙，请稍后再试
        /// </summary>
        [Description("系统繁忙，请稍后再试")]
        SystemBusy = 2,

        /// <summary>
        /// DB异常，请稍后再试
        /// </summary>
        [Description("DB异常，请稍后再试")]
        DBError = 3,

        #region 通用 4001-4100
        /// <summary>
        /// 用户无效
        /// </summary>
        [Description("用户无效")]
        UserIdError = 4001,
        /// <summary>
        /// 商场无效
        /// </summary>
        [Description("商场无效")]
        MallIdError = 4002,
        /// <summary>
        /// 私钥配置错误
        /// </summary>
        [Description("支付私钥配置错误")]
        PrivateKeyError = 4003,
        /// <summary>
        /// 资源忙碌
        /// </summary>
        [Description("资源忙碌")]
        ResourceBusy = 4004,
        /// <summary>
        /// 远程调用超时
        /// </summary>
        [Description("远程调用超时")]
        TimeOut = 4005,
        /// <summary>
        /// 远程调用超时
        /// </summary>
        [Description("远程调用超时")]
        ExternalTimeOut = 4006,
        #endregion

        #region 支付 4101-4200
        /// <summary>
        /// 支付单不存在
        /// </summary>
        [Description("支付单不存在")]
        PayOrderNotFound = 4101,
        /// <summary>
        /// 未找到支付账户
        /// </summary>
        [Description("未找到支付账户")]
        PayAccountNotFound = 4102,
        /// <summary>
        /// 支付参数为空
        /// </summary>
        [Description("支付参数为空")]
        PayParameterEmpty = 4103,
        /// <summary>
        /// 支付单已存在
        /// </summary>
        [Description("支付单已存在")]
        PayOrderExisted = 4104,
        /// <summary>
        /// 支付单状态错误
        /// </summary>
        [Description("支付单状态错误")]
        PayOrderStateError = 4105,
        /// <summary>
        /// 支付应用未找到
        /// </summary>
        [Description("支付应用未找到")]
        PayAppNotFound = 4106,
        /// <summary>
        /// 支付配置未找到
        /// </summary>
        [Description("支付配置未找到")]
        ConfigNotFound = 4107,
        /// <summary>
        /// 支付配置已禁用
        /// </summary>
        [Description("支付配置已禁用")]
        ConfigDisabled = 4108,
        /// <summary>
        /// 支付渠道不可用
        /// </summary>
        [Description("支付渠道不可用")]
        PayChannelInavailable = 4109,
        /// <summary>
        /// 统一下单失败
        /// </summary>
        [Description("统一下单失败：{0}")]
        UnifiedOrderFaild = 4110,
        /// <summary>
        /// 支付单号与应用ID不匹配
        /// </summary>
        [Description("支付单号与应用ID不匹配")]
        OrderAppIdCompareFailed = 4111,
        /// <summary>
        /// 非用户支付单
        /// </summary>
        [Description("用户发生变更，请重新下单")]
        NotOrderUser = 4112,
        /// <summary>
        /// 更新支付单失败
        /// </summary>
        [Description("更新支付单失败")]
        OrderUpdateFailed = 4113,

        /// <summary>
        /// 支付中心下单失败
        /// </summary>
        [Description("支付中心下单失败")]
        OrderCreateError = 4114,

        /// <summary>
        /// 未找到服务商账户
        /// </summary>
        [Description("未找到服务商账户")]
        ServicePayAccountNotFound = 4115,

        /// <summary>
        /// 渠道接口异常，请稍后再试
        /// </summary>
        [Description("渠道接口异常，请稍后再试")]
        ChannelServiceError = 4116,

        /// <summary>
        /// 账号配置异常
        /// </summary>
        [Description("账号配置异常")]
        AccountRouteSettingError = 4117,
        /// <summary>
        /// 渠道支付失败通知
        /// </summary>
        [Description("渠道支付失败通知")]
        ChannelPayFailCallback = 4118,

        /// <summary>
        /// 支付宝支付异常
        /// </summary>
        [Description("支付宝支付异常")]
        AliPayPayFail = 4119,

        /// <summary>
        /// 支付通知业务失败
        /// </summary>
        [Description("支付通知业务失败")]
        PayNotifyAppFail = 4120,

        /// <summary>
        /// 支付通知业务失败:超过重试次数
        /// </summary>
        [Description("支付通知业务失败:超过重试次数")]
        PayNotifyAppOutOfRetryCount = 4121,

        /// <summary>
        /// 查询订单创建时间间隔不能超过一年
        /// </summary>
        [Description("查询订单创建时间间隔不能超过一年")]
        CreateTimeNoMoreOneYear = 4122,

        /// <summary>
        /// 订单创建时间不能为空
        /// </summary>
        [Description("订单创建时间不能为空")]
        CreateTimeCannotNull = 4123,

        /// <summary>
        /// 查询订单创建时间间隔不能超过三个月
        /// </summary>
        [Description("查询订单创建时间间隔不能超过三个月")]
        CreateTimeNoMoreThreeMonths = 4124,

        #endregion

        #region 退款 4201-4300

        /// <summary>
        /// 超出可退金额
        /// </summary>
        [Description("超出可退金额")]
        OutOfRefundableAmount = 4201,
        /// <summary>
        /// 未找到退款单
        /// </summary>
        [Description("未找到退款单")]
        RefundOrderNotFound = 4202,
        /// <summary>
        /// 创建退款单失败
        /// </summary>
        [Description("创建退款单失败")]
        RefundOrderCreateFailed = 4203,
        /// <summary>
        /// 支付超时
        /// </summary>
        [Description("支付超时")]
        PayOutOfTime = 4204,
        /// <summary>
        /// 重复支付
        /// </summary>
        [Description("重复支付")]
        RepeatPay = 4205,
        /// <summary>
        /// 未找到退款账户
        /// </summary>
        [Description("未找到退款账户")]
        RefundAccountNotFound = 4206,
        /// <summary>
        /// 退款证书未配置
        /// </summary>
        [Description("退款证书未配置")]
        NoRefundCert = 4207,
        /// <summary>
        /// 支付账号配置变更
        /// </summary>
        [Description("支付账户变更")]
        AccountChanged = 4208,
        /// <summary>
        /// 非用户退款单
        /// </summary>
        [Description("非用户退款单")]
        NotRefundUser = 4209,

        /// <summary>
        /// 免密支付自动退款
        /// </summary>
        [Description("免密支付自动退款")]
        NoSecRefund = 4210,

        /// <summary>
        /// 免密支付必须全额退款
        /// </summary>
        [Description("免密支付必须全额退款")]
        NoSecRefundAmountFailed = 4211,

        /// <summary>
        /// 退款相关参数未配置
        /// </summary>
        [Description("退款相关参数未配置")]
        RefundArgsNotConfig = 4212,

        /// <summary>
        /// 该应用不支持退款
        /// </summary>
        [Description("该应用不支持退款")]
        RefundIsNotAllowed = 4213,

        /// <summary>
        /// 预下单超时，请稍后重试！
        /// </summary>
        [Description("接口超时，请稍后重试")]
        UnifiedOrderTimeout = 4214,

        /// <summary>
        /// 超过设定值退款期限
        /// </summary>
        [Description("超过设定值退款期限")]
        RefundPeriodOverConfig = 4215,

        /// <summary>
        /// 已经分账完成，不允许再发起退款
        /// </summary>
        [Description("已经分账完成，不允许再发起退款")]
        SharedRefundIsNotAllowed = 4216,

        #endregion

        #region 线下交易
        /// <summary>
        /// 外部订单号已存在
        /// </summary>
        [Description("外部订单号已存在")]
        OutOrderExistsed = 4401,
        /// <summary>
        /// 订单不存在
        /// </summary>
        [Description("订单不存在")]
        OrderNotExists = 4402,
        /// <summary>
        /// 订单已同步
        /// </summary>
        [Description("订单已同步")]
        OrderStateError = 4403,
        /// <summary>
        /// 不能同时为空
        /// </summary>
        [Description("{0}与{1}不能同时为空")]
        NotAllNull = 4404,
        /// <summary>
        /// 交易时间不能同时为空
        /// </summary>
        [Description("交易时间不能为空")]
        PayTimeNull = 4405,

        /// <summary>
        /// 获取用户ID失败
        /// </summary>
        [Description("获取用户ID失败:{0}")]
        GetUserIdFail = 4406,

        /// <summary>
        /// 未找到用户
        /// </summary>
        [Description("未找到用户")]
        OffLineUserNotExists = 4407,
        /// <summary>
        /// 未查询到该笔订单
        /// </summary>
        [Description("未查询到该笔订单")]
        OfflineOrderNotExists = 4408,

        /// <summary>
        /// 已存在此笔退款单
        /// </summary>
        [Description("已存在此笔退款单")]
        OfflineRefundOrderIsExists = 4409,

        /// <summary>
        /// 订单号不存在
        /// </summary>
        [Description("订单号不存在")]
        OfflineOrderIdNotExists = 4410,

        /// <summary>
        /// 取消失败，订单已支付或已退款
        /// </summary>
        [Description("取消失败，订单已支付或已退款")]
        OffLineCancelOrderFail = 4411,

        /// <summary>
        /// 未找到退款单
        /// </summary>
        [Description("未找到退款单")]
        OffLineRefundOrderNotFund = 4412,

        /// <summary>
        /// 未找到商户
        /// </summary>
        [Description("未找到商户")]
        OffLineShopNotExists = 4413,
        /// <summary>
        /// 交易通知为空
        /// </summary>
        [Description("交易通知为空")]
        OfflineNotifyIsNull = 4414,

        /// <summary>
        /// 验签失败
        /// </summary>
        [Description("验签失败")]
        OfflineValidateSignFailed = 4415,
        /// <summary>
        /// 品牌配置不存在
        /// </summary>
        [Description("品牌配置不存在")]
        BrandConfigNotExist = 4416,
        /// <summary>
        /// 查询交易时间间隔不能超过90天
        /// </summary>
        [Description("查询交易时间间隔不能超过90天")]
        OfflineTradeTimeNoMoreThreeMonths = 4417,

        /// <summary>
        /// 交易时间不能为空
        /// </summary>
        [Description("交易时间不能为空")]
        OfflineTradeTimeCannotNull = 4418,
        /// <summary>
        /// 交易时间格式有误
        /// </summary>
        [Description("交易时间格式有误")]
        OfflineTradeTimeFormatError = 4419,
        /// <summary>
        /// 未配置商户号
        /// </summary>
        [Description("未配置商户号")]
        BusinessCircleMchNotExist = 4420,
        /// <summary>
        /// 没有微信公众号openId
        /// </summary>
        [Description("没有微信公众号openId")]
        BusinessCircleWxOpenIdNotExist = 4421,
        /// <summary>
        /// 品牌Id异常
        /// </summary>
        [Description("品牌Id异常")]
        BrandIdError = 4422,
        /// <summary>
        /// 执行失败
        /// </summary>
        [Description("执行失败:{0}")]
        ExecuteFailed = 4423,
        /// <summary>
        /// 商场未开启自动入场
        /// </summary>
        [Description("商场未开启自动入场")]
        NotOpenAdmission = 4424,
        /// <summary>
        /// 商场未开启补录积分提醒
        /// </summary>
        [Description("商场未开启补录积分提醒")]
        NotOpenBonusRemind = 4425,
        /// <summary>
        /// 页面不支持补录积分提醒
        /// </summary>
        [Description("页面不支持补录积分提醒")]
        PageNotAllowBonusRemind = 4426,
        /// <summary>
        /// 线下消费订单正在导出中
        /// </summary>
        [Description("线下消费订单正在导出中")]
        OfflineTradeIsExport = 4427,
        #endregion

        #region 其他 4301-4400
        /// <summary>
        /// 参数错误
        /// </summary>
        [Description("{0}参数错误")]
        InvalidParam = 4301,

        /// <summary>
        /// 进件信息不存在
        /// </summary>
        [Description("进件信息不存在")]
        ApplyMentInfoNotFound = 4302,

        /// <summary>
        /// 进件工单不存在
        /// </summary>
        [Description("进件工单不存在")]
        ApplyMentOrderNotFound = 4303,
        /// <summary>
        /// 商户证书不合法
        /// </summary>
        [Description("商户证书不合法")]
        MerchantCertIsIllegal = 4304,
        /// <summary>
        /// 电商平台账号未绑定该商场
        /// </summary>
        [Description("电商平台账号未绑定该商场")]
        MallIsNotBind = 4305,
        /// <summary>
        /// 商户支付账号不存在
        /// </summary>
        [Description("商户支付账号不存在")]
        ShopPayAccountIsNotExist = 4306,
        /// <summary>
        /// 电商平台账号绑定支付账号有误
        /// </summary>
        [Description("电商平台账号绑定支付账号有误")]
        PlatformAccountBindIsError = 4307,

        /// <summary>
        /// 修改结算信息失败
        /// </summary>
        [Description("修改结算信息失败：{0}")]
        UpdateSettleMentFaild = 4308,

        /// <summary>
        /// 猫管家未登录
        /// </summary>
        [Description("猫管家未登录")]
        MallStewardIsNotLogin = 4309,
        /// <summary>
        /// 本功能暂仅支持商户使用
        /// </summary>
        [Description("本功能暂仅支持商户使用")]
        OnlyAllowShopUse = 4310,

        /// <summary>
        /// 当前商户已完成签约
        /// </summary>
        [Description("当前商户已完成签约")]
        ShopIsSigned = 4311,

        /// <summary>
        /// 进件状态异常
        /// </summary>
        [Description("进件状态异常")]
        ApplyMentOrderStateIsError = 4312,



        /// <summary>
        /// 进件申请中，无法编辑
        /// </summary>
        [Description("进件申请中，无法编辑")]
        ApplyMentOrderStateIsApplying = 4313,

        /// <summary>
        /// 申请进件工单失败
        /// </summary>
        [Description("申请进件工单失败：{0}")]
        CreateApplyMentOrderFaild = 4314,

        /// <summary>
        /// 商场尚未开通进件功能，请联系项目服务人员
        /// </summary>
        [Description("商场尚未开通进件功能，请联系项目服务人员")]
        MallIsNotOpenApplyMent = 4315,

        /// <summary>
        /// 没有此权限
        /// </summary>
        [Description("没有此权限")]
        NotHasAuthorization = 4316,
        /// <summary>
        /// 账号未登录
        /// </summary>
        [Description("账号未登录")]
        AccountIsNotLogin = 4317,
        /// <summary>
        /// 账号未登录
        /// </summary>
        [Description("用户身份不匹配")]
        UserIdentitiesIsNotMatch = 4318,

        /// <summary>
        /// 商户所属商场有误
        /// </summary>
        [Description("商户所属商场有误")]
        ShopIsNotMatchMall = 4319,
        /// <summary>
        /// 证书和证书密码不匹配
        /// </summary>
        [Description("证书和证书密码不匹配")]
        CertificateAndPasswordIsNotMatch = 4320,

        /// <summary>
        /// 进件类型错误
        /// </summary>
        [Description("进件类型错误")]
        ApplyMentTypeIsError = 4321,

        /// <summary>
        /// 进件信息错误
        /// </summary>
        [Description("进件信息错误")]
        ApplyMentInfoIsError = 4322,

        /// <summary>
        /// 该进件信息已变更，请刷新页面
        /// </summary>
        [Description("该进件信息已变更，请刷新页面")]
        ApplyMentInfoIsChangedPleaseRefresh = 4323,

        /// <summary>
        /// 未找到服务商账号
        /// </summary>
        [Description("未找到服务商账号")]
        ServiceAccountNotFound = 4324,

        /// <summary>
        /// 未找到小程序服务商账号
        /// </summary>
        [Description("未找到小程序服务商账号")]
        MinServiceAccountNotFound = 4325,

        /// <summary>
        /// 账号类型错误
        /// </summary>
        [Description("账号类型错误")]
        ShopPayAccountTypeIsError = 4326,

        /// <summary>
        /// 电商平台账号未绑定支付账号
        /// </summary>
        [Description("电商平台账号未绑定支付账号")]
        PlatformAccountIsNotBindShopPayAccount = 4327,
        /// <summary>
        /// 参数错误
        /// </summary>
        [Description("参数错误")]
        ParameterError = 4328,

        /// <summary>
        /// 商户支付账号异常
        /// </summary>
        [Description("商户支付账号异常")]
        ShopPayAccountIsError = 4329,

        /// <summary>
        /// 验签失败
        /// </summary>
        [Description("验签失败")]
        VerifySignFaild = 4330,

        /// <summary>
        /// 已存在已完结进件工单，无法编辑
        /// </summary>
        [Description("存在已完结进件工单，无法编辑")]
        IsExistFinishedApplyMentOrder = 4331,

        /// <summary>
        /// 该渠道进件工单未完结，无法增开其他渠道
        /// </summary>
        [Description("该渠道进件工单未完结，无法增开其他渠道")]
        IsNotExistFinishedApplyMentOrder = 4332,
        /// <summary>
        /// 已存在已完结进件工单，无法编辑
        /// </summary>
        [Description("存在已完结进件工单，无法关联商户")]
        IsFinishedCannotRelationed = 4333,

        /// <summary>
        /// 关联商户不存在已完结工单，无法关联
        /// </summary>
        [Description("关联商户不存在已完结工单，无法关联")]
        RelateShopIsNotFinished = 4334,

        /// <summary>
        /// 关联商户进件信息不存在，无法关联
        /// </summary>
        [Description("关联商户进件信息不存在，无法关联")]
        RelateShopInfoIsNotExist = 4335,

        /// <summary>
        /// 商户账号不存在
        /// </summary>
        [Description("商户账号不存在")]
        ShopAccountIsNotExist = 4336,
        /// <summary>
        /// 配置关联关系不存在
        /// </summary>
        [Description("商户配置关联关系不存在")]
        ApplyConfigRelationNotExist = 4337,

        /// <summary>
        /// 商户配置信息不存在
        /// </summary>
        [Description("商户配置信息不存在")]
        ApplyAccoutConfigNotExist = 4338,

        /// <summary>
        /// 请使用关联主账号进行增开
        /// </summary>
        [Description("请使用关联主账号进行增开")]
        RelateAccountIsNotAllowAddtionalOpen = 4339,

        /// <summary>
        /// 绑定收款账号失败
        /// </summary>
        [Description("绑定收款账号失败：{0}")]
        MaintainProfitShareRelationFaild = 4340,

        /// <summary>
        /// 附件上传失败
        /// </summary>
        [Description("进件附件上传失败：{0}")]
        AttachUploadFaild = 4341,
        /// <summary>
        /// 同一个账号只能进件一种微信渠道
        /// </summary>
        [Description("同一个账号只能进件一种微信渠道")]
        SameAccountOnlyAllowApplyOneChannel = 4342,

        /// <summary>
        /// 商场支付渠道配置未设置
        /// </summary>
        [Description("商场支付渠道配置未设置")]
        MallPayChannelConfigIsNotSet = 4343,

        /// <summary>
        /// 开票参数未配置
        /// </summary>
        [Description("开票参数未配置")]
        InvoiceParameterIsNotExist = 4344,

        /// <summary>
        /// 开票失败
        /// </summary>
        [Description("开票失败：{0}")]
        InvoiceFailed = 4345,

        /// <summary>
        /// 开票状态有误
        /// </summary>
        [Description("开票状态有误")]
        InvoiceStatusIsError = 4346,

        /// <summary>
        /// 添加商户支付账号失败
        /// </summary>
        [Description("添加商户支付账号失败")]
        AddShopAccountFail = 4347,

        /// <summary>
        /// 商户不存在
        /// </summary>
        [Description("商户不存在")]
        ShopIsNotExist = 4348,
        /// <summary>
        /// 支付账号不存在
        /// </summary>
        [Description("支付账号不存在")]
        PayAccountIsNotExist = 4349,
        #endregion

        #region 微信提现异常 4501-4700

        /// <summary>
        /// 当前支付渠道不支持此功能
        /// </summary>
        [Description("当前支付渠道不支持此功能")]
        ChannelNotSupportFund = 4501,

        /// <summary>
        /// 提现数据找不到
        /// </summary>
        [Description("提现数据找不到")]
        FundWithdrawNotFound = 4502,

        /// <summary>
        /// 提现失败
        /// </summary>
        [Description("提现失败:{0}")]
        FundWithdrawFail = 4503,

        /// <summary>
        /// 查询账户余额失败
        /// </summary>
        [Description("查询账户余额失败")]
        FundBalanceQueryFail = 4504,

        /// <summary>
        /// 资金账户不存在
        /// </summary>
        [Description("资金账户不存在")]
        FundAccountNotFound = 4505,

        /// <summary>
        /// 超过约定可提现金额进行提现
        /// </summary>
        [Description("超过约定可提现金额进行提现")]
        FundAmountOverFlow = 4506,

        /// <summary>
        /// 当前商户未开通或未完成进件流程
        /// </summary>
        [Description("当前商户尚未完成进件，请进件成功后重试")]
        CurrentShopAccountNotFoundOrComplete = 4507,

        /// <summary>
        /// 提现时间间隔需大于15秒
        /// </summary>
        [Description("提现时间间隔需大于15秒")]
        FundWithdrawTimeSpan = 4508,

        /// <summary>
        /// 完结分账失败，原因:{0}
        /// </summary>
        [Description("完结分账失败，原因:{0}")]
        FinishOrderSharingFail = 4509,

        /// <summary>
        /// 查询分账状态失败，原因：{0}
        /// </summary>
        [Description("查询分账状态失败，原因：{0}")]
        SharingOrderQueryFail = 4510,

        #endregion

        #region 支付分账相关接口 4701-4900

        /// <summary>
        /// 超出分账可退金额
        /// </summary>
        [Description("超出分账可退金额")]
        OutOfShareRefundableAmount = 4701,

        /// <summary>
        /// 退回失败重试中
        /// </summary>
        [Description("退回失败重试中")]
        RetryShareReturning = 4702,
        /// <summary>
        /// 分账异常
        /// </summary>
        [Description("分账异常:{0}")]
        ShareError = 4703,

        /// <summary>
        /// 分账基础数据异常
        /// </summary>
        [Description("分账基础数据异常:{0}")]
        ShareBaseDataError = 4704,

        /// <summary>
        /// 分账接收方账号不存在
        /// </summary>
        [Description("分账接收方账号不存在")]
        ShareReceiverAccountIsNotExist = 4705,
        /// <summary>
        /// 分账接收方账号不存在
        /// </summary>
        [Description("商户分账接收方关系已存在，不能重复添加")]
        ShareReceiverAccountIsExist = 4706,


        /// <summary>
        /// 激活分账接收方账号失败
        /// </summary>
        [Description("激活分账接收方账号失败：{0}")]
        ActiveShareReceiverFaild = 4707,

        /// <summary>
        /// 添加分账接收方账号失败
        /// </summary>
        [Description("添加分账接收方账号失败：{0}")]
        AddShareReceiverAccountFaild = 4708,

        /// <summary>
        /// 分账订单不存在
        /// </summary>
        [Description("分账订单不存在")]
        ShareOrderNotExist = 4709,
        /// <summary>
        /// 重试状态异常
        /// </summary>
        [Description("重试状态异常")]
        RetryShareStatusError = 4710,

        /// <summary>
        /// 超过分账最短期限
        /// </summary>
        [Description("需超过支付分账最短期限")]
        ExceedShortestShopPaymentSharingPeriod = 4711,

        /// <summary>
        /// 超过分账最短期限
        /// </summary>
        [Description("需超过抽佣分账最短期限")]
        ExceedShortestCommissionSharingPeriod = 4712,

        /// <summary>
        /// 资金解冻类型异常
        /// </summary>
        [Description("资金解冻类型异常")]
        UnfreezeTypeError = 4713,

        /// <summary>
        /// 分账资金解冻
        /// </summary>
        [Description("分账资金未解冻")]
        SharingUnfreeze = 4714,

        /// <summary>
        /// 分账付款账户未配置
        /// </summary>
        [Description("分账付款账户未配置")]
        SharingPayAccountIsNotExist = 4715,

        /// <summary>
        /// 分账接收方账号已禁用
        /// </summary>
        [Description("分账接收方账号已禁用")]
        SharingReceiverAccountIsDelete = 4716,

        /// <summary>
        /// 分账手续费配置异常
        /// </summary>
        [Description("分账手续费配置异常")]
        SharingChargeRateIsError = 4717,

        /// <summary>
        /// 超出分账可分配金额
        /// </summary>
        [Description("超出分账可分配金额")]
        OutOfShareAmount = 4718,

        /// <summary>
        /// 未配置分账商户号
        /// </summary>
        [Description("未配置分账商户号")]
        SharingMchNotFound = 4719,

        #endregion

        #region 补差相关异常接口 4901-5100

        /// <summary>
        /// 补差回退金额不足
        /// </summary>
        [Description("补差回退金额不足")]
        OutOfSubsidyRefundableAmount = 4901,

        /// <summary>
        /// 超过补差最短期限
        /// </summary>
        [Description("需超过补差最短期限")]
        ExceedShortestSubsidyPeriod = 4902,

        /// <summary>
        /// 补差资金解冻
        /// </summary>
        [Description("补差资金未解冻")]
        SubsidyUnfreeze = 4903,

        /// <summary>
        /// 补差付款账户未配置
        /// </summary>
        [Description("补差付款账户未配置")]
        SubsidyPayAccountIsNotExist = 4904,

        /// <summary>
        /// 补差接收方账号不存在
        /// </summary>
        [Description("补差接收方账号不存在")]
        SubsidyReceiverAccountIsNotExist = 4905,

        /// <summary>
        /// 补差接收方账号已禁用
        /// </summary>
        [Description("补差接收方账号已禁用")]
        SubsidyReceiverAccountIsDelete = 4906,

        #endregion

        #region 基础信息获取异常 5101-5200

        /// <summary>
        /// 基础信息获取网络异常
        /// </summary>
        [Description("基础信息获取网络异常")]
        BasicMessageNetError = 5101,

        /// <summary>
        /// 基础信息不支持
        /// </summary>
        [Description("基础信息不支持")]
        BasicMessageNotSupport = 5102,
        /// <summary>
        /// 基础信息参数转换异常
        /// </summary>
        [Description("基础信息参数转换异常")]
        BasicMessageDeserializeError = 5103,

        /// <summary>
        /// 支付渠道网络调用异常
        /// </summary>
        [Description("支付渠道网络调用异常")]
        ChannelNetWorkError = 5104,

        #endregion

        #region 用户签约 5201-5400

        /// <summary>
        /// 签约记录找不到
        /// </summary>
        [Description("签约记录找不到")]
        SignRequestNotFound = 5201,

        /// <summary>
        /// 查询用户授权失败
        /// </summary>
        [Description("查询用户授权失败")]
        QueryUserAuthFailed = 5202,
        #endregion

        #region 账号相关5401-5500

        /// <summary>
        /// 资金池余额查询失败
        /// </summary>
        [Description("资金池余额查询失败")]
        CashPoolGetException = 5401,

        #endregion


        #region 报单相关5501-5600

        /// <summary>
        /// 报单失败
        /// </summary>
        [Description("报单失败：{0}")]
        CustomDeclareError = 5501,
        /// <summary>
        /// 报关单状态错误
        /// </summary>
        [Description("报关单状态错误")]
        CustomDeclareStateError = 5502,

        /// <summary>
        /// 报关单不存在
        /// </summary>
        [Description("报关单不存在")]
        CustomDeclareOrderNotFound = 5503,
        #endregion

        #region 出境单相关5601-5700
        /// <summary>
        /// 出境单不存在
        /// </summary>
        [Description("出境单不存在")]
        FundOverseaPayOrderNotFound = 5601,

        /// <summary>
        /// 资金出境失败
        /// </summary>
        [Description("资金出境失败：{0}")]
        FundOverseaError = 5602,

        /// <summary>
        /// 部分订单处于不可出境状态，请重试
        /// </summary>
        [Description("部分订单处于不可出境状态，请重试")]
        OrderStatusChanged = 5603,
        /// <summary>
        /// 当前商场或商户未启用资金出境功能,请联系商场管理员
        /// </summary>
        [Description("当前商场或商户未启用资金出境功能,请联系商场管理员")]
        ShopNotSetFundOversea = 5604,
        /// <summary>
        /// 当前商场或商户未启用资金出境功能,请联系商场管理员
        /// </summary>
        [Description("当前商场或商户未启用资金出境功能,请联系商场管理员")]
        NotAllowFundOversea = 5605,
        /// <summary>
        /// 临时出境单不存在
        /// </summary>
        [Description("临时出境单不存在")]
        FundOverseaOrderNotExist = 5606,
        /// <summary>
        /// 临时出境单已经被使用
        /// </summary>
        [Description("出境失效，请重新选择可出境订单")]
        FundOverseaOrderInUse = 5607,
        /// <summary>
        /// 订单数据错误
        /// </summary>
        [Description("订单数据错误")]
        FundOverseaOrderDataError = 5608,
        /// <summary>
        /// 非用户订单
        /// </summary>
        [Description("非用户订单")]
        NotUsersOrder = 5609,
        /// <summary>
        /// 资金出境单状态错误
        /// </summary>
        [Description("资金出境单状态错误")]
        FundOverseaStateError = 5610,

        /// <summary>
        /// 超出可出境金额
        /// </summary>
        [Description("超出可出境金额")]
        OutOfFundOverseaAmount = 5611,

        #endregion

        #region 微信特有相关5701-5800
        /// <summary>
        /// 商场没有授权公众号
        /// </summary>
        [Description("商场没有授权公众号")]
        MallNotAuthOfficialAccount = 5701,
        #endregion

    }
}
