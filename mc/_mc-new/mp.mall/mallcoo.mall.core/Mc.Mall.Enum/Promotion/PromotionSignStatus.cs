using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum
{
    /// <summary>
    /// 报名状态
    /// </summary>
    public enum PromotionSignStatus
    {
        /// <summary>
        /// 初始化
        /// </summary>
        [Description("初始化")]
        None=0,

        /// <summary>
        /// 待审核
        /// </summary>
        [Description("待审核")]
        UnAudited =10,

        /// <summary>
        /// 报名成功
        /// </summary>
        [Description("报名成功")]
        SignSuccess =20,

        /// <summary>
        /// 报名失败
        /// </summary>
        [Description("报名失败")]
        SignFaile = 30
    }
}
