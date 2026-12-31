using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel
{
    /// <summary>
    /// 券模板信息查询
    /// </summary>
    public class CouponCVRSearchParam : Raven.Rpc.IContractModel.RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

       
        /// <summary>
        /// 券模板ID
        /// </summary>
        public long CVRID { get; set; }
    }
}
