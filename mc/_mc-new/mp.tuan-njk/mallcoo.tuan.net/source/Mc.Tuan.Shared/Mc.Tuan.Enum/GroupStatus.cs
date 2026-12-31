using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Enum
{

    /// <summary>
    /// 拼团状态
    /// </summary>
    public enum GroupStatus
    {
        /// <summary>
        /// 空
        /// </summary>
        [Description("空")]
        None = 0,
        /// <summary>
        /// 待开团
        /// </summary>
        [Description("待开团")]
        WaitOpen = 10,
        /// <summary>
        ///待拼单
        /// </summary>
        [Description("待拼单")]
        Spelling = 20,
        /// <summary>
        ///拼单失败
        /// </summary>
        [Description("拼单失败")]
        SpellFailed = 30,
        /// <summary>
        /// 拼单成功
        /// </summary>
        [Description("拼单成功")]
        SpellSuccess = 40,
    }
}
