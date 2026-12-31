using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp.Donation
{
    public class CreateDonationParam : LappBaseParam
    {
        /// <summary>
        /// 券ID【与“VCode”二选一】
        /// </summary>
        public long CouponID { get; set; }

        /// <summary>
        /// 券码【与“CouponID”二选一】
        /// </summary>
        public string VCode { get; set; }
    }
}
