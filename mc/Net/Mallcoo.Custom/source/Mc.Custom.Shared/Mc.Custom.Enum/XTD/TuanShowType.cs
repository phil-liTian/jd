using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.XTD
{
    /// <summary>
    /// 团购展示方式
    /// </summary>
    public enum CommonTuanShowType
    {
        /// <summary>
        /// 横向滑动模式
        /// </summary>
        [Description("横向滑动模式")]
        Horizontal =1,
        /// <summary>
        /// 大图列表摸式
        /// </summary>
        [Description("双图列表摸式")]
        Vertical =2

    }
    /// <summary>
    /// 拼团展示方式
    /// </summary>
    public enum GroupTuanShowType
    {
        /// <summary>
        /// 横向滑动模式
        /// </summary>
        [Description("横向滑动模式")]
        Horizontal = 1,
        /// <summary>
        /// 大图列表摸式
        /// </summary>
        [Description("大图列表摸式")]
        Vertical = 2


    }
    /// <summary>
    /// 秒杀展示方式
    /// </summary>
    public enum FlashTuanShowType {
        /// <summary>
        /// 横向滑动模式
        /// </summary>
        [Description("横向滑动模式")]
        Horizontal = 1,
        /// <summary>
        /// 大图列表摸式
        /// </summary>
        [Description("双图列表模式")]
        Vertical = 2
    }
}
