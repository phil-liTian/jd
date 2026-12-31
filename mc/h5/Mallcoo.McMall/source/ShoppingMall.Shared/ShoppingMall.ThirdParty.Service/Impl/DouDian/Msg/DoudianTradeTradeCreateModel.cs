using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.DouDian.Msg
{
    /// <summary>
    /// 订单创建消息
    /// </summary>
    public class DouDianTradeTradeCreateModel
    {
        /// <summary>
        /// 父订单 ID
        /// </summary>
        public long p_id { get; set; }

        /// <summary>
        /// 子订单ID列表
        /// </summary>
        public List<long> s_ids { get; set; }

        /// <summary>
        /// 店铺ID，即时零售店铺该字段为即时零售总部id
        /// </summary>
        public long shop_id { get; set; }

        /// <summary>
        /// 父订单状态，订单创建消息的order_status值为"1"
        /// </summary>
        public long order_status { get; set; }

        /// <summary>
        /// 订单类型： 0: 实物 2: 普通虚拟 4: poi核销 5: 三方核销 6: 服务市场
        /// </summary>
        public long order_type { get; set; }

        /// <summary>
        /// 订单创建时间
        /// </summary>
        public long create_time { get; set; }

        /// <summary>
        /// Int64 【业务来源】 1、鲁班 2、小店 3、好好学习
        /// </summary>
        public long biz { get; set; }
    }

}
