using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum.PageBuild
{
    /// <summary>
    /// 参数枚举
    /// </summary>
    public enum VariableType
    {
        /// <summary>
        /// 标题
        /// </summary>
        Title = 1,
        /// <summary>
        /// 副标题
        /// </summary>
        SubTitle = 2,
        /// <summary>
        /// 备注
        /// </summary>
        Remark = 3,
        /// <summary>
        /// 图片
        /// </summary>
        Photo = 4,
        /// <summary>
        /// 链接
        /// </summary>
        Url = 5,

        /// <summary>
        /// 时间区间
        /// </summary>
        TimeRegion = 11,
        /// <summary>
        /// 倒计时
        /// </summary>
        CountDown = 12,

        /// <summary>
        /// 行整体（用于配置行整体的边距：上、左右、图片间隔）
        /// </summary>
        RowWhole = 100,
    }
}
