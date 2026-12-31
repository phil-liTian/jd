namespace Mc.InvoiceCenter.Client
{
    internal class APIUrl
    {
        /// <summary>
        /// 微信用户插卡授权
        /// </summary>
        internal const string WxAuthUrl = "Weixin/WxAuth";

        /// <summary>
        /// 预下单
        /// </summary>
        internal const string CreateInvoiceOrder = "InvoiceOrder/CreateInvoiceOrder";

        /// <summary>
        /// 开票订单详情
        /// </summary>
        internal const string QueryInvoiceOrder = "InvoiceOrder/QueryInvoiceOrder";

        /// <summary>
        /// 开票订单列表
        /// </summary>
        internal const string QueryInvoiceOrderList = "InvoiceOrder/QueryInvoiceOrderList";

        /// <summary>
        /// 开据发票
        /// </summary>
        internal const string OpenInvoice = "InvoiceOrder/OpenInvoice";

        /// <summary>
        /// 查询开票状态
        /// </summary>
        internal const string QueryInvoiceStatus = "InvoiceOrder/QueryInvoiceStatus";

        /// <summary>
        /// 开票回调(票易通)
        /// </summary>
        internal const string InvoicePYTNotify = "Weixin/InvoicePYTNotify";

        /// <summary>
        /// 开票作废(票易通)
        /// </summary>
        internal const string InvoicePYTCancel = "Weixin/InvoicePYTCancel";

        /// <summary>
        /// O+ 开票通知
        /// </summary>
        internal const string InvoiceOpenBack = "InvoiceOpen/InvoiceOpenBack";
    }
}
