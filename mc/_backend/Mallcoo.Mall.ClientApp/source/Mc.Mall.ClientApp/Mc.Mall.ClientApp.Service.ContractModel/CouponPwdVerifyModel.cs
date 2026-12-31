using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 券核销条件
    /// </summary>
    public class CouponPwdVerifyModel : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long mallID { get; set; }

        /// <summary>
        /// 验证码
        /// </summary>
        public string vcode { get; set; }

        /// <summary>
        /// 核销口令
        /// </summary>
        public string pwd { get; set; }
    }
}
