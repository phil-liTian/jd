using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum.PageBuild
{
    /// <summary>
    /// 行组件的列表类型
    /// </summary>
    public enum RowListType
    {
        /// <summary>
        /// 无列表
        /// </summary>
        None =0,
        #region 固定列表
        /// <summary>
        /// 固定图片列表
        /// </summary>
        StaticPhoto = 11,
        /// <summary>
        /// 固定文本列表
        /// </summary>
        StaticText = 12,
        /// <summary>
        /// 固定图文列表
        /// </summary>
        StaticRichText = 13,
        #endregion

        #region 动态列表
        /// <summary>
        /// 动态图片列表
        /// </summary>
        DynamicPhoto = 21,
        /// <summary>
        /// 动态文本列表
        /// </summary>
        DynamicText = 22,
        /// <summary>
        /// 动态图文列表
        /// </summary>
        DynamicRichText = 23,
        #endregion
    }
}
