using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.Community
{
    /// <summary>
    /// logo颜色
    /// </summary>
    public enum LogoColor
    {
        /// <summary>
        /// 丢弃   
        /// 水印贴纸的需求变更 ：现变更为贴纸和原图合并为一张图保存在数据库
        /// </summary>
        [Description("丢弃")]
        Discard =-100, 
        /// <summary>
        /// 无色
        /// </summary>
        [Description("无色")]
        None =0,
        /// <summary>
        /// 白色
        /// </summary>
        [Description("白色")]
        White =1,
        /// <summary>
        /// 金色
        /// </summary>
        [Description("金色")]
        Golden =2,
    }
}
