using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Enum.Member
{
    /// <summary>
    /// 付费会员配置 个人中心付费会员入口 未开通用户跳转链接类型
    /// </summary>
    public enum ConfigDescType : int
    {
        /// <summary>
        /// 无 | 0
        /// </summary>
        None = 0,

        /// <summary>
        /// 付费会员首页（默认） | 1
        /// </summary>
        HomePage = 1,

        /// <summary>
        /// 自定义链接 | 2
        /// </summary>
        CustomLinks = 2,
    }
}
