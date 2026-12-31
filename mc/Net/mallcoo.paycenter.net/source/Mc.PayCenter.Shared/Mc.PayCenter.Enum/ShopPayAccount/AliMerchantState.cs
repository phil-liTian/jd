using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    public enum AliMerchantState
    {
        /// <summary>
        /// 无意义数据 防止转换失败
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        ///待账户验证
        /// </summary>
        [Description("待账户验证")]
        AccountNeedVerify = 20,
        /// <summary>
        ///审核中AUDITING
        /// </summary>
        [Description("审核中")]
        Auditing = 30,
    }
}
