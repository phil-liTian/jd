using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 京东聚合支付经营类型
    /// </summary>
    public enum JdAMicroBizType
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 门店场所
        /// </summary>
        [Description("门店场所")]
        MICRO_TYPE_STORE = 1,

        /// <summary>
        /// 流动经营/便民服务
        /// </summary>
        [Description("流动经营/便民服务")]
        MICRO_TYPE_MOBILE = 2,

        /// <summary>
        /// 线上商品/服务交易
        /// </summary>
        [Description("线上商品/服务交易")]
        MICRO_TYPE_ONLINE = 4,
    }
}
