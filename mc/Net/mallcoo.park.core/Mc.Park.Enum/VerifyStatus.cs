using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Park.Enum
{
    /// <summary>
    /// 核销状态
    /// </summary>
    public enum VerifyStatus
    {
        /// <summary>
        /// 未核销
        /// </summary>
        NotVerify = 0,

        /// <summary>
        /// 积分核销失败
        /// </summary>
        BounsVerifyFail = 1,

        /// <summary>
        /// 券核销失败
        /// </summary>
        CouponVerifyFail = 2,

        /// <summary>
        /// 核销成功
        /// </summary>
        VerifySuccess = 3,

        /// <summary>
        /// 权益核销失败
        /// </summary>
        RightVerifyFail = 4,

        /// <summary>
        /// 第三方权益核销失败
        /// </summary>
        ThirdPrivilegeVerifyFail = 5,

        /// <summary>
        /// 商场补贴核销失败
        /// </summary>
        AllowanceVerifyFail = 6,

        /// <summary>
        /// 核销失败
        /// </summary>
        VerifyFail = 7,
    }
}
