using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace WuYue.WeChat.API.Util
{
    public enum PermissionList
    {
        /// <summary>
        /// 基础权限
        /// </summary>
        [Description("WuYueWeChat_Basic")]
        WuYueWeChat_Basic,
        /// <summary>
        /// 商场列表权限
        /// </summary>
        [Description("WuYueWeChat_MallList")]
        WuYueWeChat_MallList
    }
}