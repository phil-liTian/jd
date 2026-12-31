using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.Lapp
{
    /// <summary>
    /// 事务ID查券接口
    /// </summary>
    public class GetCouponListByBussinessID_LappParam : Raven.Rpc.IContractModel.RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 事务ID
        /// </summary>
        public string BussinessID { get; set; }
    }
}
