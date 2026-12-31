using Org.BouncyCastle.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Model
{
    /// <summary>
    /// 查询订单信息
    /// </summary>
    public class QueryOrderModel : TiktokAppletBaseModel
    {
        /// <summary>
        /// 返回业务代码
        /// </summary>
        public string error_code { get; set; }
        /// <summary>
        /// 返回业务代码描述
        /// </summary>
        public string description { get; set; }

        /// <summary>
        ///  抖音开平侧订单号
        /// </summary>
        public string order_id { get; set; }

        /// <summary>
        ///  开发者侧订单号，与 order_id 一一对应
        /// </summary>
        public string out_order_no { get; set; }


        /// <summary>
        ///  优已退款金额，单位分
        /// </summary>
        public long refund_amount { get; set; }

        /// <summary>
        ///  已分账金额，单位分
        /// </summary>
        public long settle_amount { get; set; }

        /// <summary>
        ///  订单实际支付金额，单位[分]
        /// </summary>
        public long total_fee { get; set; }

        /// <summary>
        ///  订单支付状态,INIT： 初始状态,PROCESS： 订单处理中,SUCCESS：成功,FAIL：失败,TIMEOUT：用户超时未支付
        /// </summary>
        public string order_status { get; set; }

        /// <summary>
        ///  支付时间，格式：2021-12-12 00:00:00
        /// </summary>
        public string pay_time { get; set; }


        /// <summary>
        ///  支付渠道枚举  1：微信，2：支付宝  10：抖音支付
        /// </summary>
        public string pay_channel { get; set; }

        /// <summary>
        ///  渠道支付单号，如微信的支付单号
        /// </summary>
        public string channel_pay_id { get; set; }

        /// <summary>
        /// 
        ///  卖家商户号 id
        /// </summary>
        public string seller_uid { get; set; }

        /// <summary>
        ///  视频id
        /// </summary>
        public string item_id { get; set; }

        /// <summary>
        ///  预下单时开发者定义的透传信息
        /// </summary>
        public string cp_extra { get; set; }

        /// <summary>
        ///  结果描述信息，如失败原因
        /// </summary>
        public string message { get; set; }

        /// <summary>
        ///  担保支付单 id
        /// </summary>
        public string payment_order_id { get; set; }


        /// <summary>
        ///  订单核销类型：0: 三方码（非闭环核销）,1: 抖音码（闭环核销）
        /// </summary>
        public long delivery_type { get; set; }
    }
}
