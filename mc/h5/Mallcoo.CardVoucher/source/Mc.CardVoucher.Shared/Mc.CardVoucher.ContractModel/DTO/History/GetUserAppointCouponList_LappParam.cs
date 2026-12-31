using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel
{
    /// <summary>
    /// 获取某商场下用户指定的券【C端接口】
    /// </summary>
    public class GetUserAppointCouponList_LappParam : Raven.Rpc.IContractModel.RequestModel
    {
        /// <summary>
        /// 券ID集合
        /// </summary>
        public string idList { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long mallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long uid { get; set; }
    }
}
