using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 车牌颜色
    /// </summary>
    public enum PlateColorType : int
    {
        /// <summary>
        /// 空
        /// </summary>
        [Description("空")]
        None = 0,
        /// <summary>
        ///蓝
        /// </summary>
        [Description("BLUE")]
        Blue = 1,
        /// <summary>
        ///绿
        /// </summary>
        [Description("GREEN")]
        Green = 2,
        /// <summary>
        ///黄
        /// </summary>
        [Description("YELLOW")]
        Yellow = 3,
        /// <summary>
        ///白
        /// </summary>
        [Description("WHITE")]
        White = 4,
        /// <summary>
        ///黑
        /// </summary>
        [Description("BLACK")]
        Black = 5,
    }
}
