using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum.PageBuild
{
    /// <summary>
    /// 图文模板分类
    /// </summary>
    public enum TemplateType
    {
        /// <summary>
        /// 标题模板
        /// </summary>
        Title = 1,
        /// <summary>
        /// 图片模板
        /// </summary>
        Photo = 2,
        /// <summary>
        /// 图文模板
        /// </summary>
        RichText = 3,
        /// <summary>
        /// 动态模板
        /// </summary>
        Dynamic = 4,

        #region 图片模板子分类
        /// <summary>
        /// 少图模板
        /// </summary>
        LessPhoto = 21,
        /// <summary>
        /// 三图模板
        /// </summary>
        Photo3 = 23,
        /// <summary>
        /// 四图模板
        /// </summary>
        Photo4 = 24,
        /// <summary>
        /// 多图模板
        /// </summary>
        MorePhoto = 29,
        #endregion

    }
}
