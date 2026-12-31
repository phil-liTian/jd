using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Enum
{
    /// <summary>
    /// 头图展示类型
    /// </summary>
    public enum TuanImageShowType
    {
        /// <summary>
        /// 空
        /// </summary>
        [Description("空")]
        None = 0,
        /// <summary>
        /// 模式一：长方形
        /// </summary>
        [Description("长方形")]
        Rectangle = 1,
        /// <summary>
        /// 模式二：正方形
        /// </summary>
        [Description("正方形")]
        Square = 2,
    }
}
