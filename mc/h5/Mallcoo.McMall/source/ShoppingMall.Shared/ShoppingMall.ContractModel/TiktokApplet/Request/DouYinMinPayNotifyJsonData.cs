using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.TiktokApplet.Request
{
    /// <summary>
    /// 支付通知data
    /// </summary>
    public class DouYinMinPayNotifyJsonData
    {
        /// <summary>
        /// 小程序 app_id
        /// </summary>

        public string app_id { get; set; }
        /// <summary>
        ///  支付结果状态，目前有两种状态： "SUCCESS" （支付成功 ） "CANCEL" （支付取消）
        /// </summary>
        public string status { get; set; }

        /// <summary>
        ///  发者系统生成的订单号，与抖音开平交易单号 order_id 唯一关联
        /// </summary>
        public string out_order_no { get; set; }

        /// <summary>
        ///  抖音开平侧订单id
        /// </summary>
        public string order_id { get; set; }


        /// <summary>
        ///  订单总金额，单位分
        /// </summary>
        public long total_amount { get; set; }

        /// <summary>
        ///  订单优惠金额，单位分，接入营销时请关注这个字段
        /// </summary>
        public long discount_amount { get; set; }

        /// <summary>
        ///  支付渠道枚举  1：微信，2：支付宝  3：银行卡  10：抖音支付
        /// </summary>
        public string pay_channel { get; set; }

        /// <summary>
        ///  渠道支付单号，如微信的支付单号
        /// </summary>
        public string channel_pay_id { get; set; }
        /// <summary>
        ///  预下单时开发者定义的透传信息
        /// </summary>
        public string cp_extra { get; set; }
        /// <summary>
        ///  订单来源视频对应视频 id
        /// </summary>
        public string item_id { get; set; }

        /// <summary>
        ///  卖家商户号 id
        /// </summary>
        public string seller_uid { get; set; }

        /// <summary>
        ///  用户支付成功/支付取消时间戳，单位为毫秒
        /// </summary>
        public long event_time { get; set; }

        /// <summary>
        ///  该笔交易取消原因，如： "USER_CANCEL"：用户取消 ，"TIME_OUT"：超时取消
        /// </summary>
        public string message { get; set; }
        /// <summary>
        ///  订单核销类型：0: 三方码（非闭环核销）,1: 抖音码（闭环核销）
        /// </summary>
        public long delivery_type { get; set; }
    }
}
