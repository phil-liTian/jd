using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Request
{
    /// <summary>
    /// 退款
    /// </summary>
    public class CreateRefundRequest
    {
        /// <summary>
        /// 开发者侧订单号，长度 <= 64 byte
        /// </summary>
        [JsonProperty("out_order_no")]
        public string OutOrderNo { get; set; }

        /// <summary>
        /// 开发者侧退款单号，长度 <= 64 byte
        /// </summary>
        [JsonProperty("out_refund_no")]
        public string OutRefundNo { get; set; }

        /// <summary>
        /// 开发者自定义透传字段，不支持二进制，长度 <= 2048 byte
        /// </summary>
        [JsonProperty("cp_extra")]
        public string CpExtra { get; set; }

        /// <summary>
        /// 退款单的跳转的 schema
        /// </summary>
        [JsonProperty("order_entry_schema")]
        public EntrySchema OrderEntrySchema { get; set; }

        /// <summary>
        /// 退款结果通知地址。此地址在接入流程-行业模版使用指南-消息通知中设置。长度 <=512byte
        /// </summary>
        [JsonProperty("notify_url")]
        public string NotifyUrl { get;set; }

        /// <summary>
        /// 需要发起退款的商品单信息，数组长度<100
        /// </summary>
        [JsonProperty("item_order_detail")]
        public List<ItemOrderModel> ItemOrderDetail { get;set; }

    }

    public class EntrySchema {

        /// <summary>
        /// 订单详情页路径，没有前导的/，该字段不能为空，长度 <= 512byte
        /// </summary>
        [JsonProperty("path")]
        public string Path { get; set; }

        /// <summary>
        /// 路径参数，自定义的 json 结构，长度 <= 512byte，{\"id\":\"xxx\"}
        /// </summary>
        [JsonProperty("params")]
        public string Params { get; set; }


    }

    public class ItemOrderModel {

        /// <summary>
        /// 商品单号，参见通用参数-重要 ID 字段说明
        /// </summary>
        [JsonProperty("item_order_id")]
        public string ItemOrderId { get; set; }
    }
}
