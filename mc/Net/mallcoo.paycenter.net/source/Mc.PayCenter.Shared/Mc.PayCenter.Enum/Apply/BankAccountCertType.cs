using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 银行账户证件类型
    /// </summary>
    public enum BankAccountCertType
    {
        /// <summary>
        /// 无意义数据 防止转换失败
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        /// 开户许可证
        /// </summary>
        [Description("开户许可证")]
        AccountOpenLicense = 1,
        /// <summary>
        /// 基本存款账户信息
        /// </summary>
        [Description("基本存款账户信息")]
        BasicDepositAccount = 2,
    }
}
