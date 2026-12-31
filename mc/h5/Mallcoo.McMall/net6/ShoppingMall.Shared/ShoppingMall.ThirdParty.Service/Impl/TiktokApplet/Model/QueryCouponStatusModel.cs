using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Model
{
    /// <summary>
    /// 查询券状态信息
    /// </summary>
    public class QueryCouponStatusModel:TiktokAppletBaseModel
    {

        /// <summary>
        /// 用来标识一类订单的来源，比如：fulfillment_tool = 核销工具类订单
        /// </summary>
        [JsonProperty("order_source")]
        public string OrderSource { get; set; }

        /// <summary>
        /// item_order信息列表
        /// </summary>
        [JsonProperty("item_list")]
        public List<ItemOrderModel> ItemList { get; set; }
    }

    public class ItemOrderModel {

        /// <summary>
        /// 商品单的核销时间，毫秒级的Unix时间戳
        /// </summary>
        [JsonProperty("delivery_time")]
        public string DeliveryTime { get; set; }

        /// <summary>
        /// 抖音开平侧商品单id
        /// </summary>
        [JsonProperty("item_order_id")]
        public string ItemOrderId { get; set; }

        /// <summary>
        /// 商品单的状态：
        /// •0：无效值•1：待支付•2：待使用•3：已核销•4：订单关闭•10：待预约•11：核销中•20：退款中•21：已退款
        /// </summary>

        [JsonProperty("item_order_status")]
        public int ItemOrderStatus { get; set; }

        /// <summary>
        /// 商品单的有效截止时间，毫秒级的 Unix 时间戳
        /// </summary>
        [JsonProperty("valid_end_time")]
        public int ValidEndTime { get; set; }

        /// <summary>
        /// 商品单的有效开始时间，毫秒级的Unix时间戳
        /// </summary>
        [JsonProperty("valid_start_time")]
        public int ValidStartTime { get; set; }


    }
}
