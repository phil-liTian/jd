using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum.PageBuild
{
    public enum BlockType
    {
        /// <summary>
        /// 常用静态结构
        /// </summary>
        Normal = 1,
        /// <summary>
        /// 标题结构
        /// </summary>
        Title = 2,

        /// <summary>
        /// 水平滑动结构
        /// </summary>
        ScrollHorz = 11,
        /// <summary>
        /// 上下滚动结构
        /// </summary>
        ScrollVert = 12,
        /// <summary>
        /// 上下滚动的左标题
        /// </summary>
        ScrollVert_Title = 13,
    }
}
