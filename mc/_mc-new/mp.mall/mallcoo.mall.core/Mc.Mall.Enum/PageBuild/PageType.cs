using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum.PageBuild
{
    /// <summary>
    /// 页面类型
    /// </summary>
    public enum PageType
    {
        /// <summary>
        /// 没有选择时使用
        /// </summary>
        None = 0,
        /// <summary>
        /// 首页
        /// </summary>
        IndexPage = 1,
        /// <summary>
        /// 个人中心页
        /// </summary>
        UCPage = 2,
        /// <summary>
        /// 微信小程序登陆
        /// </summary>
        WxMiniLogin=3,
        /// <summary>
        /// 自定义
        /// </summary>
        Custom=4,
        /// <summary>
        /// 电商首页
        /// </summary>
        ShoppingIndex=5,
        /// <summary>
        /// 付费会员
        /// </summary>
        VipMember = 6,
        /// <summary>
        /// 会员权益
        /// </summary>
        MemberEquity = 7,

    }
}
