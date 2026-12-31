using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.DouDian.Msg
{
    /// <summary>
    /// 订单支付消息
    /// </summary>
    public class DouDianTradeTradePaidModel
    {
        /// <summary>
        /// 订单实付金额
        /// </summary>
        public long pay_amount { get; set; }

        /// <summary>
        /// 子订单ID列表
        /// </summary>
        public List<long> s_ids { get; set; }

        /// <summary>
        /// 父订单状态，订单支付消息的status值为"2"
        /// </summary>
        public long order_status { get; set; }

        /// <summary>
        /// 订单类型： 0: 实物 2: 普通虚拟 4: poi核销 5: 三方核销 6: 服务市场
        /// </summary>
        public long order_type { get; set; }

        /// <summary>
        /// 1: 在线订单支付时间 2: 货到付款订单确认时间
        /// </summary>
        public long pay_time { get; set; }

        /// <summary>
        /// 父订单ID
        /// </summary>
        public long p_id { get; set; }

        /// <summary>
        /// 店铺ID，即时零售店铺该字段为即时零售总部id
        /// </summary>
        public long shop_id { get; set; }

        /// <summary>
        /// 订单支付方式： 0: 货到付款 1: 微信 2: 支付宝
        /// </summary>
        public long pay_type { get; set; }

        /// <summary>
        /// 订单业务类型，表示买家从哪里看到的这个商品、产生了订单: 1: 鲁班广告 2: 联盟 4: 商城 8:自主经营 10: 线索通支付表单 12: 抖音门店 14: 抖+ 15: 穿山甲
        /// </summary>
        public long biz { get; set; }
    }
}
