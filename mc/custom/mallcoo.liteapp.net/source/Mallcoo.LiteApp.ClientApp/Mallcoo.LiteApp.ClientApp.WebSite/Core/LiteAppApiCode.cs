using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.ClientApp.WebSite.Core
{
    /// <summary>
    /// 小程序端api相关异常码
    /// </summary>
    public enum LiteAppApiCode
    {
        /// <summary>
        /// 未知异常
        /// </summary>
        [Description("未知异常")]
        Error = -1,
        /// <summary>
        /// 失败
        /// </summary>
        [Description("失败")]
        Fail = 0,
        /// <summary>
        /// 成功
        /// </summary>
        [Description("成功")]
        Success = 1,

        /// <summary>
        /// 系统繁忙，请稍后再试
        /// </summary>
        [Description("系统繁忙，请稍后再试")]
        SystemBusy = 2,

        /// <summary>
        /// 参数错误
        /// </summary>
        [Description("参数错误")]
        ParamError = 3,

        /// <summary>
        /// 数据为空
        /// </summary>
        [Description("数据为空")]
        DataEmpty = 4,

        /// <summary>
        /// 接口调用异常
        /// </summary>
        [Description("接口调用异常")]
        InvokeError = 5,

        #region 用户信息查询相关异常错误码

        /// <summary>
        /// token不存在或已过期
        /// </summary>
        [Description("token不存在或已过期")]
        UserTokenError = 320,


        #endregion

    }
}