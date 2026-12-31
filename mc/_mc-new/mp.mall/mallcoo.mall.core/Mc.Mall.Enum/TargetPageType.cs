using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum

{
    /// <summary>
    /// 链接跳转的页面类型：列表，详情，webview
    /// </summary>
    public enum TargetPageType
    {
        /// <summary>
        /// 列表|1
        /// </summary>
        [Description("列表")]
        List = 1,

        /// <summary>
        /// 详情|2
        /// </summary>
        [Description("详情")]
        Detail = 2,

        /// <summary>
        /// 链接|3
        /// </summary>
        [Description("webview")]
        WebView = 3,

        /// <summary>
        /// 系统功能|4
        /// </summary>
        [Description("Link")]
        Link = 4
    }

    /// <summary>
    /// 自定义类型
    /// </summary>
    public enum CustomSysType:int
    {
        /// <summary>
        /// H5
        /// </summary>
        H5=1,
        /// <summary>
        /// 微信小程序
        /// </summary>
        WechatApplet=2,
        /// <summary>
        /// 微信插件
        /// </summary>
        WechatPlug=4,
        /// <summary>
        /// 支付宝小程序
        /// </summary>
        AlipayApplet=8,
        /// <summary>
        /// 支付宝插件
        /// </summary>
        AlipayPlug=16
    }
}
