using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel
{
    /// <summary>
    /// 校验VCode接口参数
    /// </summary>
    public class CheckVCodeParam : Raven.Rpc.IContractModel.RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long mallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long shopID { get; set; }

        /// <summary>
        /// VCdoe(验证码)
        /// </summary>
        public string vcode { get; set; }
    }
}
