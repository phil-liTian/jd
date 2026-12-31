using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Util
{
    /// <summary>
    /// 图片自定义类型枚举
    /// </summary>
    /// <remarks>add by bideliang on 2011/1/10</remarks>
    public enum PhotoResizeTypeEnum
    {
        /// <summary>
        /// 等比缩放
        /// </summary>
        Scaling = 0,

        /// <summary>
        /// 裁剪
        /// </summary>
        Cut = 1,

        /// <summary>
        /// 补白
        /// </summary>
        FillUp = 2,

        /// <summary>
        /// 以宽度为准进行等比缩放
        /// </summary>
        WidthBase = 3,

        /// <summary>
        /// 以高度为准进行等比缩放
        /// </summary>
        HeightBase = 4
    }
}
