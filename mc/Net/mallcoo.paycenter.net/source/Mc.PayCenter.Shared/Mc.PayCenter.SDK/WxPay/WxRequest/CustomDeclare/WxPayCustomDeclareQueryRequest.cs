using Mc.PayCenter.Entity.CustomDeclare;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;

namespace Mc.PayCenter.SDK.WxPay.WxRequest
{
    /// <summary>
    /// 报关查询请求参数
    /// </summary>
    public class WxPayCustomDeclareQueryRequest : WxPayModel
    {
        /// <summary>
        ///商户系统内部订单号，要求32个字符内，只能是数字、大小写字母_-|*@ ，且在同一个商户号下唯一。
        /// </summary>
        [HttpParam("out_order_no")]
        public string out_order_no { get; set; }
        /// <summary>
        ///商户子订单号
        /// </summary>
        [HttpParam("sub_order_no")]
        public string sub_order_no { get; set; }

        /// <summary>
        ///微信子订单号
        /// </summary>
        [HttpParam("sub_order_id")]
        public string sub_order_id { get; set; }

        /// <summary>
        /// 微信支付订单号
        /// </summary>
        [HttpParam("transaction_id")]
        public string transaction_id { get; set; }

        /// <summary>
        /// 海关
        /// </summary>
        [HttpParam("customs")]
        public string customs { get; set; }

        /// <summary>
        /// 加载数据
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="order"></param>
        public WxPayCustomDeclareQueryRequest(object order, WxPayAccount account)
        {
            CustomDeclareOrder customDeclareOrder = order as CustomDeclareOrder;
            if (customDeclareOrder == null)
                throw new McPayException(ResponseCode.CustomDeclareError, $"应传入{nameof(CustomDeclareOrder)}的实例");
            sub_order_no = customDeclareOrder.CustomDeclareOrderNo;
            transaction_id = customDeclareOrder.TransactionId;
            MchId = account.GetMchId();
            AppId = account.AppId;
            customs = customDeclareOrder.Customs;
            PayKey = account.PayKey;
            SignType = "MD5";
        }
    }
}
