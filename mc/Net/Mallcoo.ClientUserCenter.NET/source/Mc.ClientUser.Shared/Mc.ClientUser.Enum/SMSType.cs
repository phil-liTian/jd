using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Enum
{
    /// <summary>
    /// 短信验证码类型
    /// </summary>
    public enum SMSType
    {
        /// <summary>
        /// 注册
        /// </summary>
        [Description("注册")]
        Register = 1,
        /// <summary>
        /// 登陆
        /// </summary>
        [Description("登录")]
        Login = 2,
        /// <summary>
        /// 忘记密码
        /// </summary>
        [Description("忘记密码")]
        GogetPwd = 3,
        /// <summary>
        /// 修改密码
        /// </summary>
        [Description("修改密码")]
        ChangePwd = 4,
        /// <summary>
        /// 绑定手机
        /// </summary>
        [Description("绑定手机")]
        BindMobile = 5,
        /// <summary>
        /// 积分兑换
        /// </summary>
        [Description("积分兑换")]
        BonusExchange = 6,
        /// <summary>
        /// 更换手机号
        /// </summary>
        [Description("更换手机号")]
        ChangeMobile = 7,
        /// <summary>
        /// 切换账号
        /// </summary>
        [Description("切换账号")]
        ChangeAccount = 8,

        /// <summary>
        /// 身份验证
        /// </summary>
        [Description("身份验证")]
        IdentifyVerification = 9,

    }
}
