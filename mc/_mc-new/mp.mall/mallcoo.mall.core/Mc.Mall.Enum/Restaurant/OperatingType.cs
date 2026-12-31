using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum
{
    /// <summary>
    /// 营业时间类型
    /// </summary>
    public enum OperatingType
    {
        /// <summary>
        /// 休息
        /// </summary>
        [Description("休息")]
        Rest,
        /// <summary>
        /// 全天
        /// </summary>
        [Description("全天")]
        AllDay,
        /// <summary>
        /// 时段
        /// </summary>
        [Description("时段")]
        TimeInterval
    }

    /// <summary>
    /// 
    /// </summary>
    public enum FoodBusinessType
    {
        /// <summary>
        /// 排号
        /// </summary>
        [Description("排号")]
        Queue,
        /// <summary>
        /// 订座
        /// </summary>
        [Description("订座")]
        Book,
    }
}
