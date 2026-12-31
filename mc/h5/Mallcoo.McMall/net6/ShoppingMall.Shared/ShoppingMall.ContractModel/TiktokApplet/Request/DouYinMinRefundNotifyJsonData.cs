using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.TiktokApplet.Request
{
    /// <summary>
    /// 退款通知data
    /// </summary>
    public class DouYinMinRefundNotifyJsonData
    {
        /// <summary>
        ///小程序 app_id
        /// </summary>
        public string app_id { get; set; }
        /// <summary>
        ///退款状态，目前有两种状态： "SUCCESS" （退款成功） "FAIL" （退款失败）
        /// </summary>
        public string status { get; set; }

        /// <summary>
        ///抖音开平侧订单id
        /// </summary>
        public string order_id { get; set; }
        /// <summary>
        ///系统退款单号，开放平台生成的退款单号
        /// </summary>
        public string refund_id { get; set; }
        /// <summary>
        ///退款商品单信息
        /// </summary>
        public DouYinMinRefundItemDetail refund_item_detail { get; set; }
        /// <summary>
        ///开发者系统生成的退款单号，与抖音开平退款单号 refund_id 唯一关联
        /// </summary>
        public string out_refund_no { get; set; }
        /// <summary>
        ///退款时开发者传入字段
        /// </summary>
        public string cp_extra { get; set; }
        /// <summary>
        ///退款金额，单位[分]
        /// </summary>
        public long refund_total_amount { get; set; }

        /// <summary>
        ///是否为分账后退款
        /// </summary>
        public Boolean is_all_settled { get; set; }

        /// <summary>
        ///退款时间戳，单位为毫秒
        /// </summary>
        public long event_time { get; set; }

        /// <summary>
        ///结果描述信息，如失败原因
        /// </summary>
        public string message { get; set; }
        /// <summary>
        ///退款来源类型
        /// </summary>
        public long refund_type { get; set; }
    }

    public class DouYinMinRefundItemDetail
    {

        /// <summary>
        /// 用户退款商品单数量
        /// </summary>
        public long item_order_quantity { get; set; }


        /// <summary>
        /// 本次退款的商品单
        /// </summary>
        public List<DouYinMinItemOrderDetail> item_order_detail { get; set; }
    }

    public class DouYinMinItemOrderDetail
    {

        /// <summary>
        /// 抖音开平侧的商品单号
        /// </summary>
        public string item_order_id { get; set; }


        /// <summary>
        /// 该商品单退款金额，单位[分]
        /// </summary>
        public string refund_amount { get; set; }

    }
}
