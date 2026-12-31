/**
 * 接口地址配置
 */
var config = {
    OrderInfoUrl: $SiteDomain_API + "pay/getorderinfo",
    RefundLogUrl: $SiteDomain_API + "pay/GetOrderLog",
    OrderInfoWithOutLogin: $SiteDomain_API + "pay/GetOrderInfoWithOutLogin",
    GetPafServiceUrl: $SiteDomain_API + "pay/GetPafServiceUrl"
};
/**
 * 支付状态
 */
var payState = {
    /**
     * 待支付
     */
    Watting: 1,
    /**
     * 支付中
     */
    Paying: 2,
    /**
     * 支付成功
     */
    Success: 3,
    /**
     * 交易关闭
     */
    Closed: 4,
    /**
    * 免密提交成功
    */
    Success: 5,
    /**
     * 免密扣款失败
     */
    NoSecFail: 6
};

var processOrderNo = function (orderno) {
    if (orderno.length <= 28)
        return orderno;
    orderno = orderno.substring(0, 12) + '....' + orderno.substring(orderno.length - 12, orderno.length);
    return orderno;
};
/**
 * 数据来源
 */
var dataSource = {
    /**
     * 安卓
     */
    Android: '1',
    /**
     * IOS
     */
    IOS: '2',
    /**
     * 浏览器
     */
    Web: '3',
    /**
     * 微信
     */
    Wechat: '5'
};
