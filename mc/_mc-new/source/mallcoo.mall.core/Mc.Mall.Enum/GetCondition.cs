using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum
{
    public enum GetCondition
    {
        /// <summary>
        /// 开卡后可领
        /// </summary>
        OpeningCard=1,

        /// <summary>
        /// 开卡并验证手机号后可领
        /// </summary>
        OpenCardAndVerifyMobile=2
    }
}
