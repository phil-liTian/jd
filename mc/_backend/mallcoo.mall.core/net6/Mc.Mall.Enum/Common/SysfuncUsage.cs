using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum
{
    /// <summary>
    /// 系统功能资源用途，如首页滚屏首页菜单、侧边栏等
    /// </summary>
    public enum SysfuncUsage
    {

        #region 首页配置相关
        IndexNavigator = 1,
        FocusPhoto = 2,
        IndexMenu = 3,

        /// <summary>
        /// 通用行组件
        /// </summary>
        Row = 8,

        /// <summary>
        /// 个人中心
        /// </summary>
        UserCenter = 9,
        #endregion



        #region 微信底部菜音
        WeixinMenu = 11,
        #endregion

        /// <summary>
        /// APP闪屏广告
        /// </summary>
        AppAdvertisement = 21,
    }
}
