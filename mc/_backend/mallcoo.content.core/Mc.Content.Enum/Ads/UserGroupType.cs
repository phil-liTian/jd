using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.Enum
{
    /// <summary>
    /// 适用人群
    /// </summary>
    public enum UserGroupType
    {
        /// <summary>
        /// 不限制
        /// </summary>
        [Description("不限制")]
        All = 1,

        /// <summary>
        /// 未登录用户
        /// </summary>
        [Description("未登录用户")]
        LogoutUser = 2,

        /// <summary>
        /// 登录用户
        /// </summary>
        [Description("登录用户")]
        LoginUser = 3,

        /// <summary>
        /// 非会员
        /// </summary>
        [Description("非会员")]
        NotIsMember = 4,

        /// <summary>
        /// 会员
        /// </summary>
        [Description("会员")]
        IsMember = 5,
        /// <summary>
        /// 标签人群
        /// </summary>
        [Description("标签人群")]
        UserLabel = 6,
    }

    public enum RecommendModuleType {
        /// <summary>
        /// 商户详情
        /// </summary>
        ShopDetail =1,
    }
}
