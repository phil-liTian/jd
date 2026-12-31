using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel
{
    /// <summary>
    /// 轻应用删除券【C端接口】
    /// </summary>
    public class DeleteCoupon_LappParam : Raven.Rpc.IContractModel.RequestModel
    {
        /// <summary>
        /// 券ID
        /// </summary>
        public long cviID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long uid { get; set; }
    }
}
