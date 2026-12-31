using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 分账数据状态
    /// </summary>
    public enum ShareDataStatus:int
    {
        /// <summary>
        /// 尚未开始分账
        /// </summary>
        [Description("尚未开始分账")]
        None = 0,

        /// <summary>
        /// 等待分账信息填入
        /// </summary>
        [Description("等待分账信息填入")]
        WaitData = 1,

        /// <summary>
        /// 数据准备完成
        /// </summary>
        [Description("数据准备完成")]
        DataComplete = 2,

        /// <summary>
        /// 分账中
        /// </summary>
        [Description("分账中")]
        Processing = 3,

        /// <summary>
        /// 分账完成
        /// </summary>
        [Description("分账完成")]
        Complete = 4,
    }
}
