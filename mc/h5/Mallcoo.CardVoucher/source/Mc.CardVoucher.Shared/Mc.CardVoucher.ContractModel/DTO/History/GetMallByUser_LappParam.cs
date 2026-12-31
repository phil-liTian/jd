using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel
{
    /// <summary>
    /// 获取当前用户和对应商场下的某个票券【C端接口】
    /// </summary>
    public class GetMallByUser_LappParam : Raven.Rpc.IContractModel.RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long mallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long userID { get; set; }
        /// <summary>
        /// 券ID
        /// </summary>
        public long cviID { get; set; }
    }
}
