using Mc.PayCenter.Entity.CustomDeclare;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;

namespace Mc.PayCenter.SDK.WxPayNew.WxRequest.CustomDeclare
{
    /// <summary>
    /// 微信报关请求参数
    /// </summary>
    public class WxPayNewCustomDeclareOrderRequest: WxPayV2Model
    {

        /// <summary>
        ///商户系统内部订单号，要求32个字符内，只能是数字、大小写字母_-|*@ ，且在同一个商户号下唯一。
        /// </summary>
        [HttpParam("out_trade_no")]
        public string out_trade_no { get; set; }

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
        ///商户海关备案号
        /// </summary>
        [HttpParam("mch_customs_no")]
        public string mch_customs_no  { get; set; }

        /// <summary>
        /// 关税
        /// </summary>
        [HttpParam("duty")]
        public int duty { get; set; }
        /// <summary>
        /// 报关类型
        /// </summary>
        [HttpParam("action_type")]
        public string action_type { get; set; }

        /// <summary>
        ///商户子订单号
        /// </summary>
        [HttpParam("sub_order_no")]
        public string sub_order_no { get; set; }

        /// <summary>
        /// 币种
        /// </summary>
        [HttpParam("fee_type")]
        public string fee_type { get; set; }
        /// <summary>
        /// 应付金额
        /// </summary>
        [HttpParam("order_fee")]
        public int order_fee { get; set; }
        /// <summary>
        ///物流费
        /// </summary>
        [HttpParam("transport_fee")]
        public int transport_fee { get; set; }

        /// <summary>
        /// 商品价格
        /// </summary>
        [HttpParam("product_fee")]
        public int product_fee { get; set; }
        /// <summary>
        /// 证件类型
        /// </summary>
        [HttpParam("cert_type")]
        public string cert_type { get; set; }
        /// <summary>
        ///证件号码
        /// </summary>
        [HttpParam("cert_id")]
        public string cert_id { get; set; }

        /// <summary>
        /// 姓名
        /// </summary>
        [HttpParam("name")]
        public string name { get; set; }
        /// <summary>
        /// 加载数据
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        public WxPayNewCustomDeclareOrderRequest(object order, WxPayNewAccount account)
        {
            CustomDeclareOrder customDeclareOrder = order as CustomDeclareOrder;
            if (customDeclareOrder == null)
                throw new McPayException(ResponseCode.CustomDeclareError, $"应传入{nameof(CustomDeclareOrder)}的实例");
            name = customDeclareOrder.Name;
            cert_id = customDeclareOrder.CertId;
            cert_type = customDeclareOrder.CertType;
            product_fee = customDeclareOrder.ProductFee;
            transport_fee = customDeclareOrder.TransportFee;
            order_fee = customDeclareOrder.OrderFee;
            fee_type = customDeclareOrder.FeeType;
            sub_order_no = customDeclareOrder.CustomDeclareOrderNo;
            action_type = customDeclareOrder.ActionType;
            mch_customs_no = customDeclareOrder.MchCustomNo;
            out_trade_no = customDeclareOrder.PayOrderId;
            transaction_id = customDeclareOrder.TransactionId;
            mch_id = account.GetMchId();
            appid = account.AppId;
            customs = customDeclareOrder.Customs;
            PayKey = account.PayKey;
            sign_type = "MD5";
        }
    }
}
