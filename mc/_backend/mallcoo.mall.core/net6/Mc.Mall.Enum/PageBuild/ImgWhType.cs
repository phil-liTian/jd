using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum.PageBuild
{
    /// <summary>
    /// 图片宽高限制方式：0|不限，1|精确限宽高(如width=100,height==50)，2|精确限宽，3|精确限高，11|限宽高以内，12|限宽以内，13|限高以内
    /// </summary>
    public enum ImgWhType
    {
        None = 0,
        /// <summary>
        /// 1|精确限宽高
        /// </summary>
        WH = 1,
        /// <summary>
        /// 2|精确限宽
        /// </summary>
        Width = 2,
        /// <summary>
        /// 3|精确限高
        /// </summary>
        Height = 3,

        /// <summary>
        /// 11|限宽高以内
        /// </summary>
        InWH = 11,
        /// <summary>
        /// 12|限宽以内
        /// </summary>
        InWidth = 12,
        /// <summary>
        /// 13|限高以内
        /// </summary>
        InHeight = 13,

        /// <summary>
        /// 20|宽高比例
        /// </summary>
        WHRatio = 20,
    }
}
