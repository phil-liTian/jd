using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Request
{
    /// <summary>
    /// 查询券状态信息
    /// </summary>
    public class QueryCouponStatusRequest
    {

        /// <summary>
        /// 抖音开平内部交易订单号，通过预下单回调传给开发者服务
        /// </summary>
        [JsonProperty("order_id")]
        public string OrderId { get; set; }

        /// <summary>
        /// 交易系统订单号下的商品单号列表。最多支持 20 个商品单传入，超过将报错。如不传，将返回此订单下的所有子单。
        /// </summary>
        [JsonProperty("item_order_id_list")]
        public List<string> ItemOrderIdList { get; set; }

    }
}
