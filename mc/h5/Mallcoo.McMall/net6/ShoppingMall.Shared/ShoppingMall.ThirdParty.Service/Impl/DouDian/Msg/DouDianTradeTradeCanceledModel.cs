using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.DouDian.Msg
{
    /// <summary>
    /// 订单取消
    /// </summary>
    public class DouDianTradeTradeCanceledModel
    {
        /// <summary>
        /// 子订单ID
        /// </summary>
        public List<string> s_ids;

        /// <summary>
        /// 店铺ID，即时零售店铺该字段为即时零售总部id
        /// </summary>
        public long shop_id { get; set; }

        /// <summary>
        /// 父订单状态，订单取消消息的status值为"4"
        /// </summary>
        public int order_status { get; set; }

        /// <summary>
        /// 订单类型： 0: 实物 2: 普通虚拟 4: poi核销 5: 三方核销 6: 服务市场
        /// </summary>
        public int order_type { get; set; }

        /// <summary>
        /// 订单业务类型，表示买家从哪里看到的这个商品、产生了订单: 1: 鲁班广告 2: 联盟 4: 商城 8:自主经营 10: 线索通支付表单 12: 抖音门店 14: 抖+ 15: 穿山甲
        /// </summary>
        public int biz { get; set; }

        /// <summary>
        /// 订单取消时间
        /// </summary>
        public long cancel_time { get; set; }

        /// <summary>
        /// 取消原因
        /// </summary>
        public string cancel_reason { get; set; }

        /// <summary>
        /// 父订单ID
        /// </summary>
        public long p_id { get; set; }
    }
}
