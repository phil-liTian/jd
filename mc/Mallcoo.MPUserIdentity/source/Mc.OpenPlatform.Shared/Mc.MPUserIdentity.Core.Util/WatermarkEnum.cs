using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace Mc.MPUserIdentity.Core.Util

{
    /// <summary>
    /// 水印图片枚举类
    /// </summary>
    /// <remarks>added by bideliang on 2012/2/23</remarks>
    public enum WatermarkEnum
    {
        /// <summary>
        /// 不要水印
        /// </summary>
        None = 0,
        /// <summary>
        /// 写字楼水印
        /// </summary>
        Xiezilou = 7,
        /// <summary>
        /// 旅游地产水印
        /// </summary>
        Travel = 9,
        /// <summary>
        /// 商业地产水印
        /// </summary>
        Commercial = 11,
        /// <summary>
        /// 海外地产水印
        /// </summary>
        Haiwai = 12,
        /// <summary>
        /// 旅游地产小号水印，用于摄影大展
        /// </summary>
        TravelMini = 15
    }
}
