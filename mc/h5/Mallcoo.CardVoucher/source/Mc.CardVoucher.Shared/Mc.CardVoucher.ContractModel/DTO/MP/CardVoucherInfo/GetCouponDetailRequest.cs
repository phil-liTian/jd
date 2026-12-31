using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.MP.CardVoucherInfo
{
    /// <summary>
    /// 获取指定券明细接口入参DTO
    /// </summary>
    public class GetCouponDetailRequest : RequestModel
    {
        /// <summary>
        /// 集团ID【集团券必填】
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 商场ID【商场券必填】
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID【商户券必填】
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 券ID
        /// </summary>
        public long CouponID { get; set; }
    }
}
