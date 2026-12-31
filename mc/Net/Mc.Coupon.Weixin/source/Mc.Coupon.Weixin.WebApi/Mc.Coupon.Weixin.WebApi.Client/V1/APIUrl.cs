namespace Mc.Coupon.Weixin.WebApi.Client.V1
{
    internal class APIUrl
    {
        /// <summary>
        /// 接口测试
        /// </summary>
        internal const string TestInvoke = "Test/Invoke";

        /// <summary>
        /// 发券接口
        /// </summary>
        internal const string SendCoupon = "Coupon/Operating/v1/Send";

        /// <summary>
        /// 券详情
        /// </summary>
        internal const string CouponDataSync = "Coupon/Operating/v1/CouponDataSync";

        /// <summary>
        /// 券领取
        /// </summary>
        internal const string Receive = "Coupon/Operating/v1/Receive/ByVCode";

        /// <summary>
        /// 券合并
        /// </summary>
        internal const string Merge = "Coupon/Operating/v1/Receive/Merge";

        /// <summary>
        /// 清结算反查
        /// </summary>
        internal const string SettlementCheck = "Settlement/Check";

        /// <summary>
        /// 券规则列表
        /// </summary>
        internal const string GetRules = "Coupon/Query/V1/GetRules";
        /// <summary>
        /// 券规则列表（ID查询）
        /// </summary>
        internal const string GetRuleListByIDs = "Coupon/Query/V1/GetRuleList/ByIDs";

        /// <summary>
        /// 券规则同步
        /// </summary>
        internal const string AsyncStockList = "Stock/Option/V1/AsyncStockList";

        /// <summary>
        /// 券可用商户同步
        /// </summary>
        internal const string AsyncStockJoinShop = "Stock/Option/V1/AsyncStockJoinShop";

        /// <summary>
        /// 下载微信券明细文件接口地址
        /// </summary>
        internal const string DownLoadStockFlow = "Stock/Option/V1/DownLoadStockFlow";


        /// <summary>
        /// 更新最近微信新建的券
        /// </summary>
        internal const string AsyncStockByRecently = "Stock/Option/V1/AsyncStockByRecently";


        /// <summary>
        /// 更新指定商场的所有券模板
        /// </summary>
        internal const string AsyncStockByMall = "Stock/Option/V1/AsyncStockByMall";
    }
}