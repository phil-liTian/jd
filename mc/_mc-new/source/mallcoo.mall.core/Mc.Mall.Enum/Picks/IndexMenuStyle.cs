using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum
{
    /// <summary>
    /// 首页菜单样式
    /// </summary>
    public enum IndexMenuStyle
    {
        /// <summary>
        /// 每行3个菜单
        /// </summary>
        Three = 3,
        /// <summary>
        /// 每行4个菜单
        /// </summary>
        Four = 4,
        /// <summary>
        /// 每行5个菜单
        /// </summary>
        Five = 5,

        #region 个人中心
        /// <summary>
        /// 一级 多行结构
        /// </summary>
        OneLevel_NRows = 101,
        /// <summary>
        /// 两级 左右结构 （第二级是多行结构）
        /// </summary>
        TwoLevel_LeftRight = 102,
        /// <summary>
        /// 两级 上下结构 （第二级是左右结构）
        /// </summary>
        TwoLevel_UpDown = 103
        #endregion
    }
}
