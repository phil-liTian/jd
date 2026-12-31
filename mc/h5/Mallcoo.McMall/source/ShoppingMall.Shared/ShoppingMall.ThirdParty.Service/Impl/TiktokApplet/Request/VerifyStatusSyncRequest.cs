using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Request
{
    /// <summary>
    /// 推送核销状态
    /// </summary>
    public class VerifyStatusSyncRequest
    {

        /// <summary>
        /// 开发者系统内的交易单号，称为外部单号。
        /// </summary>
        [JsonProperty("out_order_no")]
        public string OutOrderNo { get; set; }

        [JsonProperty("item_order_list")]
        public List<ItemOrder> ItemOrderList { get; set; }

        /// <summary>
        /// 是否将整个订单核销。此参数设为 true 则将此订单的所有子单核销。 use_all 和 item_order_list 必须有一个有效值，要么指定 use_all=true 整单核销，
        /// 要么使用 item_order_list 指定特定的商品单 id 核销。 
        /// 注意：此参数设为 true 时只有 out_order_no 的所有商品单都为待使用状态才能成功核销。
        /// </summary>
        [JsonProperty("use_all")]
        public bool UseAll { get; set; }

        /// <summary>
        /// 核销的商铺 POI 信息，最多 1024 个字节。 注意：此字段为 string 类型，按下面结构填入所需字段后序列化成 string。
        /// "{\"shop_name\":\"xx门店\",\"ext_valid_shop_id\":\"x0001\",\"valid_poi_id_str\":\"6601136930455291912\"}"
        /// https://developer.open-douyin.com/docs/resource/zh-CN/mini-app/develop/server/trade-system/agency-trade-system/fulfillment/third-code/push-delivery
        /// </summary>
        [JsonProperty("poi_info")]
        public string PoiInfo { get; set; }


    }

    /// <summary>
    /// 核销的子单
    /// </summary>
    public class ItemOrder
    {
        /// <summary>
        /// 需要核销的商品单 id
        /// </summary>
        [JsonProperty("item_order_id")]
        public string ItemOrderId { get; set; }
    }
}
