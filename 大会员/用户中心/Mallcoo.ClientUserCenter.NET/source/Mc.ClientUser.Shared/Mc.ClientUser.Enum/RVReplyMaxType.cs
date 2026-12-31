using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Enum
{
    /// <summary>
    /// 猫酷众包-回复类型
    /// </summary>
    public enum RVReplyMaxType
    {
        /// <summary>
        /// 不可积分小票类型
        /// </summary>
        [Description("Ⅰ-不可积分票类型")]
        MustNotBonusReceiptType=1,
        /// <summary>
        /// 非商场单据
        /// </summary>
        [Description("Ⅱ-非商场单据")]
        NotMallReceipt=2,
        /// <summary>
        /// 拍摄问题
        /// </summary>
        [Description("Ⅲ-拍摄问题")]
        ShootingProblems=3,
        /// <summary>
        /// 业务规则
        /// </summary>
        [Description("Ⅳ-业务规则")]
        BusinessRule=4,
        /// <summary>
        /// V-伪造票据
        /// </summary>
        [Description("V-伪造票据")]
        ForgedBill = 5,
    }
}
