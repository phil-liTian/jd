using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Enum
{
    /// <summary>
    /// 积分审核状态
    /// </summary>
    [Description("积分审核状态")]
    public enum BonusVerifyStatus
    {
        /// <summary>
        /// 已关闭|-1
        /// </summary>
        [Description("已关闭")]
        Closed = -1,
        /// <summary>
        /// 正常积分|0
        /// </summary>
        [Description("正常积分")]
        Normal = 0,
        /// <summary>
        /// 已通过|1
        /// </summary>
        [Description("已通过")]
        Verified = 1,
        /// <summary>
        /// 待审核|2
        /// </summary>
        [Description("待审核")]
        WaitVerify = 2,
        /// <summary>
        /// 已作废|3
        /// </summary>
        [Description("已作废")]
        Invalid = 3
    }
}
