using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum
{
    /// <summary>
    /// 系统功能的类型
    /// </summary>
    public enum SysfuncOptionType
    {
        /// <summary>
        /// 自定义链接
        /// </summary>
        [Description("自定义链接")]
        CustomUrl = 0,

        /// <summary>
        /// 标签
        /// </summary>
        [Description("标签")]
        Label = 1,
        /// <summary>
        /// url，包括C端列表及其他页面
        /// </summary>
        [Description("url")]
        Url = 2,
        /// <summary>
        /// js事件，如微信扫一扫、拍照等
        /// </summary>
        [Description("js事件")]
        JsEvent = 3,

        /// <summary>
        /// 一级分类
        /// </summary>
        [Description("一级分类")]
        Category = 4,
        /// <summary>
        /// 二级分类
        /// </summary>
        [Description("二级分类")]
        SubCategory = 5,
        /// <summary>
        /// 详情（表示列表中某一个详情）
        /// </summary>
        [Description("详情")]
        Detail = 6,
    }
}
