using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity.Apply
{
    /// <summary>
    /// 通联支付分账所使用的进件账号
    /// </summary>
    public class AllInApplyAccount: BaseApplyAccount
    {
        /// <summary>
        /// 商户号
        /// </summary>
        public string MchNo { get; set; }

        /// <summary>
        /// 是否可用
        /// </summary>
        public bool Enable { get; set; }

        /// <summary>
        /// 机构号
        /// </summary>
        public string OrgId { get; set; }
    }
}
