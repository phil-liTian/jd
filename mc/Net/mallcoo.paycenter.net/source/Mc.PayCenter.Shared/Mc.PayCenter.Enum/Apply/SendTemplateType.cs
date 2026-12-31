using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 发送邮件模板类型
    /// </summary>
    public enum SendTemplateType
    {
        /// <summary>
        /// 无意义数据 防止转换失败
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        /// 授权函
        /// </summary>
        [Description("授权函")]
        AuthLetter = 1,
        /// <summary>
        /// 基本存款账户信息
        /// </summary>
        [Description("基本存款账户信息")]
        BasicDepositAccount = 2,

        /// <summary>
        /// 微信业务办理授权函
        /// </summary>
        [Description("业务办理授权函")]
        WxBusinessAuthLetter = 3,
    }
}
