using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Enum
{
    /// <summary>
    /// 条形二维码显示方式
    /// </summary>
    public enum CodeDisplayMode
    {
        /// <summary>
        /// 卡号
        /// </summary>
        CardNo=1,
        /// <summary>
        /// 动态会员码
        /// </summary>
        DynamicMemberNo=2,
        /// <summary>
        /// 自定义
        /// </summary>
        Diy = 3,
    }
}
