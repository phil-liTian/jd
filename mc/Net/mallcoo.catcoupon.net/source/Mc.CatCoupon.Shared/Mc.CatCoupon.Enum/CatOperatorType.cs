using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.Enum
{
    /// <summary>
    /// 操作类型
    /// </summary>
    [Description("操作类型")]
    public enum CatOperatorType : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 增加投放
        /// </summary>
        [Description("增加投放")]
        AddDelivery = 1,

        /// <summary>
        /// 减少投放
        /// </summary>
        [Description("减少投放")]
        ReduceDelivery = 2,

        /// <summary>
        /// 初始投放
        /// </summary>
        [Description("初始投放")]
        InitDelivery = 3,

        /// <summary>
        /// 添加发券人
        /// </summary>
        [Description("添加发券人")]
        AddUser = 4,

        /// <summary>
        /// 减少发券人
        /// </summary>
        [Description("减少发券人")]
        ReduceUser = 5,

        /// <summary>
        /// 修改每人最多领取
        /// </summary>
        [Description("修改每人最多领取")]
        UpdateEPMax = 6,

        /// <summary>
        /// 修改每人每天最多领取
        /// </summary>
        [Description("修改每人每天最多领取")]
        UpdateEPEDMax = 7,

        /// <summary>
        /// 修改每日最多发放
        /// </summary>
        [Description("修改每日最多发放")]
        UpdateEDMaxSend = 8,

        /// <summary>
        /// 修改券领取限制
        /// </summary>
        [Description("修改券领取限制")]
        UpdateCouponReceiveLimit=9,
    }
}
