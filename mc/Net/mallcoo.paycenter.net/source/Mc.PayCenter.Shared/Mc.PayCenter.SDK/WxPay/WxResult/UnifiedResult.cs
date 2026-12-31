
using MongoDB.Bson.Serialization.Attributes;

namespace Mc.PayCenter.SDK.WxPay.WxResult
{
    /// <summary>
    /// 统一下单返回结果
    /// </summary>
    [BsonIgnoreExtraElements]
    public class UnifiedResult:WxResult
    {
       /// <summary>
       /// 交易类型
       /// </summary>
       [HttpParam("trade_type")]
        public string TradeType { get; set; }
        /// <summary>
        /// 预支付ID
        /// </summary>
        [HttpParam("prepay_id")]
        public string PrePayId { get; set; }
    }
}