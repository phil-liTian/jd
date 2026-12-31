using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using MongoDB.Bson.Serialization.Attributes;
using Newtonsoft.Json;

namespace Mc.PayCenter.SDK.WxPayNew.WxRequest
{
    /// <summary>
    /// 统一下单参数
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CombineOrderRequestModel
    {
        /// <summary>
        /// 合单发起方的appid
        /// </summary>
        [HttpParam("combine_appid")]
        public string combine_appid { get; set; }

        /// <summary>
        /// 合单发起方商户号
        /// </summary>
        [HttpParam("combine_mchid")]
        public string combine_mchid { get; set; }

        /// <summary>
        /// 合单支付总订单号，要求32个字符内，只能是数字、大小写字母_-|*@ ，且在同一个商户号下唯一
        /// </summary>
        [HttpParam("combine_out_trade_no")]
        public string combine_out_trade_no { get; set; }

        /// <summary>
        /// 支付场景信息描述
        /// </summary>
        public scene_info scene_info { get; set; }

        /// <summary>
        /// 最多支持子单条数：50 
        /// </summary>
        public List<sub_orders> sub_orders { get; set; }

        /// <summary>
        /// 支付者信息
        /// </summary>
        public combine_payer_info combine_payer_info { get; set; }

        /// <summary>
        /// 订单生成时间 2019-12-31T15:59:60+08:00
        /// </summary>
        public string time_start { get; set; }

        /// <summary>
        /// 交易结束时间 2019-12-31T15:59:60+08:00
        /// </summary>
        public string time_expire { get; set; }

        /// <summary>
        /// 接收微信支付异步通知回调地址，通知url必须为直接可访问的URL，不能携带参数
        /// </summary>
        public string notify_url { get; set; }



        public CombineOrderRequestModel()
        {
            //Url = WxPayConfig.UnifiedOrder;
        }

        protected void SetOrderData(CombinePaymentOrder order)
        {

        }

        public void FromOrder(CombinePaymentOrder order, WxPayNewAccount account)
        {
            SetOrderData(order);
        }
    }

    /// <summary>
    /// 支付者信息
    /// </summary>
    public class combine_payer_info
    {
        public string openid { get; set; }

        [JsonIgnore]
        public combine_identity_payer_info identity { get; set; }
    }

    /// <summary>
    /// 实名支付信息
    /// </summary>
    public class combine_identity_payer_info
    {
        /// <summary>
        /// 证件类型，IDCARD：身份证，目前只支持身份证。
        /// </summary>
        public string type { get; set; }

        /// <summary>
        /// 加密后的证件号
        /// </summary>
        public string number { get; set; }
        /// <summary>
        /// 加密后的姓名
        /// </summary>
        public string name { get; set; }
    }





    public class scene_info
    {
        /// <summary>
        /// 终端设备号（门店号或收银设备ID）
        /// </summary>
        public string device_id { get; set; }

        /// <summary>
        /// 用户端实际ip
        /// </summary>
        public string payer_client_ip { get; set; }
    }

    public class sub_orders
    {
        /// <summary>
        /// 子单发起方商户号，必须与发起方appid有绑定关系
        /// 这边有问题
        /// </summary>
        public string mchid { get; set; }

        /// <summary>
        /// 附加数据，在查询API和支付通知中原样返回，可作为自定义参数使用
        /// </summary>
        public string attach { get; set; }

        public amount amount { get; set; }

        /// <summary>
        /// 商户系统内部订单号，要求32个字符内，只能是数字、大小写字母_-|*@ ，且在同一个商户号下唯一
        /// </summary>
        public string out_trade_no { get; set; }

        /// <summary>
        /// 二级商户商户号，由微信支付生成并下发
        /// </summary>
        public string sub_mchid { get; set; }

        /// <summary>
        /// 商品详细描述（商品列表)
        /// </summary>
        public string detail { get; set; }

        /// <summary>
        /// 是否指定分账 true：是 false：否
        /// </summary>
        public bool profit_sharing { get; set; }

        /// <summary>
        /// 商品简单描述。需传入应用市场上的APP名字-实际商品名称，例如：天天爱消除-游戏充值
        /// </summary>
        public string description { get; set; }

        /// <summary>
        /// 结算信息
        /// </summary>
        public settle_info settle_info { get; set; }
    }

    public class settle_info
    {
        /// <summary>
        /// 是否分账，与外层profit_sharing同时存在时，以本字段为准。true：是 false：否
        /// </summary>
        public bool profit_sharing { get; set; }

        /// <summary>
        /// 补差金额,SettleInfo.profit_sharing为true时，该金额才生效
        /// </summary>
        public long subsidy_amount { get; set; }
    }

    public class amount
    {
        /// <summary>
        /// 子单金额，单位为分
        /// </summary>
        public long total_amount { get; set; }

        /// <summary>
        /// 符合ISO 4217标准的三位字母代码，人民币：CNY
        /// </summary>
        public string currency { get; set; }
    }



}