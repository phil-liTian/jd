using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum.ShopPayAccount
{
    public enum BankAccountType
    {
        /// <summary>
        /// 无意义数据 防止转换失败
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        ///对公账户
        /// </summary>
        [Description("对公账户")]
        PublicAccount = 1,
        /// <summary>
        /// 对私账户
        /// </summary>
        [Description("对公账户")]
        PrivateAccount = 2,
    }
}
