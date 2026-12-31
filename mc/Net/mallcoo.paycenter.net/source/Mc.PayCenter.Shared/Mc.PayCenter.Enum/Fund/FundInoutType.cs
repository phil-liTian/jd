using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 资金收支类型
    /// </summary>
    public enum FundInoutType
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,
        /// <summary>
        /// 收入
        /// </summary>
        [Description("收入")]
        Income = 1,
        /// <summary>
        /// 支出
        /// </summary>
        [Description("支出")]
        Outlay = 2,
        /// <summary>
        /// 待定
        /// </summary>
        [Description("待定")]
        Undetermined = 3
    }
}
