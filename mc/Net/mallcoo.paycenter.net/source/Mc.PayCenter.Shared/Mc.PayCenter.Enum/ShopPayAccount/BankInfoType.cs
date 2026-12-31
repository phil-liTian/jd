using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum.ShopPayAccount
{
    public enum BankInfoType
    {
        /// <summary>
        /// 空
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        /// 开户银行联行号
        /// </summary>
        [Description("开户银行联行号")]
        BankBranchId = 1,
        /// <summary>
        /// 开户银行全称(含支行)
        /// </summary>
        [Description("开户银行全称(含支行)")]
        BankName = 2,
    }
}
