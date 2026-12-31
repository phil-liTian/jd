using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel
{
    /// <summary>
    /// 商户口令
    /// </summary>
    public class ShopPwdVerifyModel
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 核销口令
        /// </summary>
        public string Password { get; set; }
    }
}
