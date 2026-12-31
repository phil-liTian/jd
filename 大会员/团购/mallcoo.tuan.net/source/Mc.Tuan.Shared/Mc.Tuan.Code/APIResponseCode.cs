using System.ComponentModel;

namespace Mc.Tuan.Code
{
    public enum APIResponseCode
    {
        /// <summary>
        /// 成功
        /// </summary>
        [Description("成功")]
        Success = 1,
        /// <summary>
        /// 失败
        /// </summary>
        [Description("失败")]
        Fail = 0,
        /// <summary>
        /// 未知异常
        /// </summary>
        [Description("未知异常")]
        Error = -1,

        /// <summary>
        /// 参数错误
        /// </summary>
        [Description("参数错误")]
        ParamsError = 2,

        #region 通用  1401-1500
        /// <summary>
        /// 用户Id为空
        /// </summary>
        [Description("用户Id为空")]
        UserIdEmpty = 1401,
        /// <summary>
        /// 用户未找到
        /// </summary>
        [Description("用户未找到")]
        UserNotFound = 1402,
        /// <summary>
        /// 用户数据错误
        /// </summary>
        [Description("用户数据错误")]
        UserDataError = 1403,
        /// <summary>
        /// 用户错误
        /// </summary>
        [Description("用户错误")]
        UserIdError = 1404,
        /// <summary>
        /// 用户没有手机号
        /// </summary>
        [Description("用户没有手机号")]
        UserMobileEmpty = 1405,
        /// <summary>
        /// 商场Id为空
        /// </summary>
        [Description("商场Id为空")]
        MallIdEmpty = 1406,
        /// <summary>
        /// 数据库操作异常
        /// </summary>
        [Description("请稍后重试")]
        DBError = 1407,
        /// <summary>
        /// 添加任务失败
        /// </summary>
        [Description("添加任务失败")]
        AddTaskFailed = 1408,
        /// <summary>
        /// 资源忙碌
        /// </summary>
        [Description("资源忙碌")]
        ResourceBusy = 1409,
        /// <summary>
        /// 会员卡未找到
        /// </summary>
        [Description("会员卡未找到")]
        MallCardNotFound = 1410,
        /// <summary>
        /// 会员卡类型错误
        /// </summary>
        [Description("会员卡类型错误")]
        MallCardTypeError = 1411,

        /// <summary>
        /// 会员优惠类型不匹配
        /// </summary>
        [Description("会员优惠类型不匹配")]
        MallCardDiscountTypeNotMatch = 1412,

        /// <summary>
        /// 当前环境不支持此业务
        /// </summary>
        [Description("当前环境不支持此业务")]
        SourceForbidden=1413,

        #endregion

        #region 订单 1501-1600
        /// <summary>
        /// 团购价格变化
        /// </summary>
        [Description("团购价格变化")]
        TuanPriceChanged = 1501,
        /// <summary>
        /// 库存不多了
        /// </summary>
        [Description("库存不多了")]
        TuanStockNotEnough = 1502,
        /// <summary>
        /// 购买数量为0
        /// </summary>
        [Description("购买数量为0")]
        BuyCountEmpty = 1503,
        /// <summary>
        /// 团购价为空
        /// </summary>
        [Description("团购价为空")]
        TuanPriceEmpty = 1504,
        /// <summary>
        /// 购买数量过多
        /// </summary>
        [Description("购买数量过多")]
        BuyCountTooLarge = 1505,
        /// <summary>
        /// 无商品可买
        /// </summary>
        [Description("无商品可买")]
        NoGoodsInfos = 1506,
        /// <summary>
        /// 超出购买数量限制
        /// </summary>
        [Description("超出购买数量限制")]
        BuyLimit = 1507,
        /// <summary>
        /// 商场编号错误
        /// </summary>
        [Description("商场编号错误")]
        ErrorMall = 1508,
        /// <summary>
        /// 支付渠道未提供
        /// </summary>
        [Description("支付渠道未提供")]
        ChannelEmpty = 1509,
        /// <summary>
        /// 第三方支付单号为空
        /// </summary>
        [Description("第三方支付单号为空")]
        PayNumberEmpty = 1510,
        /// <summary>
        /// 支付费用非法
        /// </summary>
        [Description("支付费用非法")]
        FeeInvalid = 1511,
        /// <summary>
        /// 支付时间为空
        /// </summary>
        [Description("支付时间为空")]
        PayTimeEmpty = 1512,
        /// <summary>
        /// 增加发券任务失败
        /// </summary>
        [Description("增加发券任务失败")]
        AddDeliveryCouponTaskFailed = 1513,
        /// <summary>
        /// 订单请求为空
        /// </summary>
        [Description("订单请求为空")]
        OrderCreateRequestEmpty = 1514,
        /// <summary>
        /// 发券部分成功
        /// </summary>
        [Description("发券部分成功")]
        DeliveryPartSuccess = 1515,
        /// <summary>
        /// 订单未创建成功
        /// </summary>
        [Description("订单未创建成功")]
        OrderNotCreated = 1516,
        /// <summary>
        /// 不支持跨平台支付
        /// </summary>
        [Description("请回创建订单平台进行支付")]
        CrossDataSourcePayNotSupported = 1517,
        /// <summary>
        /// 获取支付票据失败
        /// </summary>
        [Description("获取支付票据失败")]
        MallAPIResponseEmpty = 1518,
        /// <summary>
        /// 获取支付票据异常
        /// </summary>
        [Description("获取支付票据异常")]
        MallAPIException = 1519,
        /// <summary>
        /// 团购已修改
        /// </summary>
        [Description("团购已修改")]
        TuanVersionChanged = 1520,
        /// <summary>
        /// 团购版本为空
        /// </summary>
        [Description("团购版本为空")]
        TuanVersionEmpty = 1521,
        /// <summary>
        /// 请在App中进行支付
        /// </summary>
        [Description("请在App中进行支付")]
        GoToAppPay = 1522,
        /// <summary>
        /// 请在可以使用支付宝的浏览器上进行支付
        /// </summary>
        [Description("请在可以使用支付宝的浏览器上进行支付")]
        GoToWebPay = 1523,
        /// <summary>
        /// 请在微信中打开进行支付
        /// </summary>
        [Description("请在微信中打开进行支付")]
        GoToWeixinPay = 1524,
        /// <summary>
        /// 订单无法支付
        /// </summary>
        [Description("订单无法支付")]
        OrderCannotPay = 1525,
        /// <summary>
        /// 重复扣库存
        /// </summary>
        [Description("请稍后重试")]
        StockDecred = 1526,
        /// <summary>
        /// 创建支付单请求为空
        /// </summary>
        [Description("请求为空")]
        CreatePayOrderRequestEmpty = 1527,
        /// <summary>
        /// 订单状态无效
        /// </summary>
        [Description("订单状态无效")]
        InvalidOrderStatus = 1528,
        /// <summary>
        /// 请输入验证码
        /// </summary>
        [Description("请输入验证码")]
        NeedCaptch = 1529,
        /// <summary>
        /// 验证码错误
        /// </summary>
        [Description("验证码错误")]
        InvalidCaptch = 1530,
        /// <summary>
        /// 验证码请求为空
        /// </summary>
        [Description("验证码请求为空")]
        CaptchRequestEmpty = 1531,

        /// <summary>
        /// 积分不足
        /// </summary>
        [Description("积分不足")]
        ScoreNotEnough = 1532,

        /// <summary>
        /// 积分抵扣失败
        /// </summary>
        [Description("积分抵扣失败")]
        ScoreDeductFailed = 1533,
        /// <summary>
        /// 全局配置异常
        /// </summary>
        [Description("全局配置异常")]
        GlobalConfigNotFound = 1534,

        /// <summary>
        /// 当前下单人数过多，请稍后再试
        /// </summary>
        [Description("当前下单人数过多，请稍后再试")]
        CreateOrderLimited = 1535,

        /// <summary>
        /// 营销活动下单失败
        /// </summary>
        [Description("营销活动下单失败：{0}")]
        ActivityOrderNotCreated = 1536,

        /// <summary>
        /// 营销活动接口异常
        /// </summary>
        [Description("营销活动接口异常：{0}")]
        MarketingServiceError = 1537,

        /// <summary>
        /// 您当前使用的账户存在安全风险，暂被禁止下单，如有疑问请咨询平台服务商
        /// </summary>
        [Description("您当前使用的账户存在安全风险，暂被禁止下单，如有疑问请咨询平台服务商")]
        UserRiskReach = 1538,


        #endregion

        #region 团购    1601-1700
        /// <summary>
        /// 团购未找到
        /// </summary>
        [Description("团购未找到")]
        TuanNotFound = 1601,
        /// <summary>
        /// 团购已冻结
        /// </summary>
        [Description("团购已冻结")]
        TuanFrozen = 1602,
        /// <summary>
        /// 团购未开始
        /// </summary>
        [Description("团购未开始")]
        TuanNotStarted = 1603,
        /// <summary>
        /// 团购已结束
        /// </summary>
        [Description("团购已结束")]
        TuanStopped = 1604,
        /// <summary>
        /// 团购已卖光
        /// </summary>
        [Description("团购已卖光")]
        TuanSaleout = 1605,
        /// <summary>
        /// 团购Id为空
        /// </summary>
        [Description("团购Id为空")]
        TuanIdEmpty = 1606,
        /// <summary>
        /// 团购券未找到
        /// </summary>
        [Description("团购券未找到")]
        TuanCouponNotFound = 1607,
        /// <summary>
        /// 团购已下架
        /// </summary>
        [Description("团购已下架")]
        TuanShelfOff = 1608,
        /// <summary>
        /// 团购版本未找到
        /// </summary>
        [Description("团购版本未找到")]
        TuanVersionNotFound = 1609,
        /// <summary>
        /// 团购版本错误
        /// </summary>
        [Description("团购版本错误")]
        TuanVersionError = 1610,
        /// <summary>
        /// 买家留言超出长度
        /// </summary>
        [Description("{0}信息不能超过2000字符")]
        BuyerMsgOutOfLength = 1611,
        /// <summary>
        /// 买家留言为空
        /// </summary>
        [Description("请填写{0}信息")]
        BuyerMsgEmpty = 1612,
        /// <summary>
        /// 起购数量限制
        /// </summary>
        [Description("必须购买最少{0}份")]
        BuyMinLimit = 1613,

        /// <summary>
        /// 团购商品未找到
        /// </summary>
        [Description("团购商品未找到")]
        TuanGoodsInfoNotFound = 1614,


        /// <summary>
        /// 当前库存不足,无法开团
        /// </summary>
        [Description("当前库存不足,无法开团")]
        StockNotEnough = 1615,

        /// <summary>
        /// 抱歉,该拼团已结束
        /// </summary>
        [Description("抱歉,该拼团已结束")]
        GroupIsOver = 1616,
        /// <summary>
        /// 抱歉,拼团已满
        /// </summary>
        [Description("拼团已满")]
        GroupIsFull = 1617,
        /// <summary>
        /// 拼单不存在
        /// </summary>
        [Description("拼单不存在")]
        GroupIsNotExist = 1618,

        /// <summary>
        /// 拼团价格变化
        /// </summary>
        [Description("拼团价格变化")]
        GroupPriceChanged = 1619,

        /// <summary>
        /// 抵扣金额计算错误
        /// </summary>
        [Description("抵扣金额计算错误")]
        ScorePriceNotRight = 1620,

        /// <summary>
        /// 不支持积分支付
        /// </summary>
        [Description("不支持积分支付")]
        NotAllowMixPay = 1621,

        /// <summary>
        ///数据库操作异常
        /// </summary>
        [Description("请稍后重试")]
        GroupDBError = 1622,

        /// <summary>
        /// 商场不支持积分支付
        /// </summary>
        [Description("商场不支持积分支付")]
        MarketNotAllowMixPay = 1623,

        /// <summary>
        /// 增加拼团参团任务失败
        /// </summary>
        [Description("增加拼团参团任务失败")]
        AddOfferedGroupTaskFailed = 1624,

        /// <summary>
        /// 参团记录不存在
        /// </summary>
        [Description("参团记录不存在")]
        GroupItemIsNotExist = 1625,

        /// <summary>
        /// 增加到期成团任务失败
        /// </summary>
        [Description("增加到期成团任务失败")]
        AddAutoFoundGroupTaskFailed = 1626,

        /// <summary>
        /// 开团有效期已过
        /// </summary>
        [Description("开团有效期已过")]
        OpenGroupIsOverDue = 1627,

        /// <summary>
        /// 开团有效期已过
        /// </summary>
        [Description("您已参加过该拼团，请勿重复操作")]
        RepeatJoinGroupRequest = 1628,

        /// <summary>
        /// 抱歉，此功能只可在小程序中使用
        /// </summary>
        [Description("抱歉，此功能仅支持最新版小程序")]
        CanOnlyBeUsedInWxMin = 1629,
        /// <summary>
        /// 查询数量达到上限
        /// </summary>
        [Description("查询数量达到上限")]
        QueryNOReachedMaximum = 1630,
        /// <summary>
        ///【{0}】活动商品，您最多可选购{1}种
        /// </summary>
        [Description("【{0}】活动商品，您最多可选购{1}种")]
        MarketBuyLimit = 1631,

        /// <summary>
        /// 订单提交失败，请联系商场解决(小程序版本过低）
        /// </summary>
        [Description("订单提交失败，请联系商场解决(小程序版本过低）")]
        GroupVersionIsTooLow = 1632,

        /// <summary>
        ///【{0}】活动商品，您最多可选购{1}件
        /// </summary>
        [Description("【{0}】活动商品，您最多可选购{1}件")]
        MarketBuyChanceLimit = 1633,

        /// <summary>
        /// 营销活动已被删除或下架
        /// </summary>
        [Description("营销活动已被删除或下架")]
        ActivityIsNotExist = 1634,

        /// <summary>
        /// 您已增加过该交易购买机会，请勿重复操作
        /// </summary>
        [Description("您已增加过该交易购买机会，请勿重复操作")]
        RepeatedAddBuyChance = 1635,
        /// <summary>
        ///{0}】限购{1}件
        /// </summary>
        [Description("{0}限购{1}件")]
        CyclicBuyLimit = 1636,
        /// <summary>
        /// 提交订单失败，请升级最新版小程序
        /// </summary>
        [Description("提交订单失败，请升级最新版小程序")]
        NeedTheNewestVersion = 1637,

        #endregion

        #region 退单  1701-1800
        /// <summary>
        /// 退款原因空
        /// </summary>
        [Description("退款原因空")]
        RefundReasonEmpty = 1701,
        /// <summary>
        /// 订单号空
        /// </summary>
        [Description("订单号为空")]
        OrderIdEmpty = 1702,
        /// <summary>
        /// 订单详情号为空
        /// </summary>
        [Description("订单详情号为空")]
        OrderItemIdEmpty = 1703,
        /// <summary>
        /// 订单未找到
        /// </summary>
        [Description("订单未找到")]
        OrderNotFound = 1704,
        /// <summary>
        /// 订单未支付
        /// </summary>
        [Description("订单未支付")]
        OrderNotPayed = 1705,
        /// <summary>
        /// 订单详情未找到
        /// </summary>
        [Description("订单详情未找到")]
        OrderItemNotFound = 1706,
        /// <summary>
        /// 订单详情未完成
        /// </summary>
        [Description("订单详情未完成")]
        OrderItemNotDeliveried = 1707,
        /// <summary>
        /// 订单详情已退款完成
        /// </summary>
        [Description("订单详情已退款完成")]
        OrderItemRefunded = 1708,
        /// <summary>
        /// 订单详情正在退款
        /// </summary>
        [Description("订单详情正在退款")]
        OrderItemRefunding = 1709,
        /// <summary>
        /// 退款原因太长
        /// </summary>
        [Description("退款原因不能大于{0}字符")]
        RefundReasonTooLong = 1710,
        /// <summary>
        /// 超过最长可退款时间
        /// </summary>
        [Description("超过最长可退款时间")]
        RefundAvailableTimeExpire = 1711,
        /// <summary>
        /// 券已使用
        /// </summary>
        [Description("券已使用")]
        CouponUsed = 1712,
        /// <summary>
        /// 未申请退款
        /// </summary>
        [Description("未申请退款")]
        OrderItemNotRefund = 1713,
        /// <summary>
        /// 卡券正在恢复中
        /// </summary>
        [Description("卡券正在恢复中")]
        CouponStatusUnknow = 1714,
        /// <summary>
        /// 冻结卡券失败
        /// </summary>
        [Description("冻结卡券失败")]
        FreezeCouponFailed = 1715,
        /// <summary>
        /// 退款不在审核中
        /// </summary>
        [Description("退款不在审核中")]
        RefundOrderNotAuditing = 1716,
        /// <summary>
        /// 退款单号不存在
        /// </summary>
        [Description("退款单号不存在")]
        RefundOrderIdEmpty = 1717,
        /// <summary>
        /// 退款单不存在
        /// </summary>
        [Description("退款单不存在")]
        RefundOrderNotFound = 1718,
        /// <summary>
        /// 解冻卡券失败
        /// </summary>
        [Description("解冻卡券失败")]
        UnFreezeCouponFailed = 1719,
        /// <summary>
        /// 退款单状态错误
        /// </summary>
        [Description("退款单状态错误")]
        InvalidRefundOrderStatus = 1720,
        /// <summary>
        /// 未能删除券
        /// </summary>
        [Description("未能删除券")]
        DeleteCouponFailed = 1721,
        /// <summary>
        /// 退款单号为空
        /// </summary>
        [Description("退款单号为空")]
        RefundNumberEmpty = 1722,
        /// <summary>
        /// 退款单号长度超过64
        /// </summary>
        [Description("退款单号长度超过64")]
        RefundNumberTooLong = 1723,

        /// <summary>
        /// 退款数量
        /// </summary>
        [Description("退款数量要大于0")]
        RefundNumLargerZero = 1724,

        /// <summary>
        /// 可退款数量不足
        /// </summary>
        [Description("可退款数量不足")]
        RefundNumNotEnough = 1725,
        #endregion

        #region 分账   1801-1900

        /// <summary>
        /// 分账异常
        /// </summary>
        [Description("分账异常")]
        ShareFailed = 1801,

        /// <summary>
        /// 券没有全部使用
        /// </summary>
        [Description("券没有全部使用")]
        CouponNotAllUsed = 1802,


        /// <summary>
        /// 支付渠道不支持分账
        /// </summary>
        [Description("支付渠道不支持分账")]
        ChannelNotSupportShare = 1803,

        /// <summary>
        /// 不是分账最终状态
        /// </summary>
        [Description("不是分账最终状态")]
        NotShareFinalState = 1804,

        #endregion
    }
}
