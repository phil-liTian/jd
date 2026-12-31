using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum
{
    /// <summary>
    /// 首页模板样式
    /// </summary>
    public enum PageTemplateStyle
    {
        /// <summary>
        /// 默认
        /// </summary>
        Normal = 1,
        /// <summary>
        /// 侧边栏
        /// </summary>
        SideBar = 2,
        /// <summary>
        /// 全屏滚屏
        /// </summary>
        FullScreen = 3,
        
        /// <summary>
        /// 第三方首页
        /// </summary>
        ThirdIndex = 9,

        #region 小程序首页新模板
        /// <summary>
        /// 小程序首页新模板1
        /// </summary>
        NewTemplate1 = 11,
        /// <summary>
        /// 小程序首页新模板2
        /// </summary>
        NewTemplate2 = 12,
        /// <summary>
        /// 小程序首页新模板3
        /// </summary>
        NewTemplate3 = 13,
        /// <summary>
        /// 小程序首页新模板4
        /// </summary>
        NewTemplate4 = 14,
        #endregion

        #region 个人中心模板
        Uc1 = 101,
        Uc2 = 102,
        Uc3 = 103,
        Uc4 = 104,
        Uc5 = 105,
        /// <summary>
        /// 第三方个人中心
        /// </summary>
        UcThirdIndex = 109,
        #endregion

        #region 电商首页
        /// <summary>
        /// 电商首页模板1
        /// </summary>
        ShoppingIndexTemplate1=121,
        #endregion

        #region 付费会员首页
        /// <summary>
        /// 付费会员首页模板1
        /// </summary>
        VipMemberTemplate1 = 122,
        /// <summary>
        /// 付费会员首页模板2
        /// </summary>
        VipMemberTemplate2 = 123,
        #endregion

        #region 会员权益模板
        /// <summary>
        /// 会员权益模板
        /// </summary>
        MemberEquityTemplate1 = 133
        #endregion
    }
}
