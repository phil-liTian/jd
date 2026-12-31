using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum
{
    /// <summary>
    /// 手机号验证类别
    /// add by tangnie 2013.12.27
    /// </summary>
    public enum MobileType
    {
        /// <summary>
        /// 注册|1
        /// </summary>
        Register = 1,

        /// <summary>
        /// 重置密码|2
        /// </summary>
        ResetPassword = 2,

        /// <summary>
        /// 修改手机|3
        /// </summary>
        UpdatePhone = 3,

        /// <summary>
        /// 登录|4
        /// </summary>
        Login=4,

        /// <summary>
        /// 购买团购|5
        /// </summary>
        BuyTuan = 5,

        /// <summary>
        /// 实名认证 | 6
        /// </summary>
        RealNameAuth = 6,
        /// <summary>
        /// 领券中心 | 7
        /// </summary>
        GetCoupon = 7,
        /// <summary>
        /// 活动报名
        /// </summary>
        ActivitySign = 8,
        /// <summary>
        /// 积分换礼
        /// </summary>
        Gift = 9,
    }
}
