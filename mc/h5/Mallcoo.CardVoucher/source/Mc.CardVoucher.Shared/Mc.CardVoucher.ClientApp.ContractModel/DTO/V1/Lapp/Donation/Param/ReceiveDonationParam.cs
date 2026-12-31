using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp.Donation
{
    public class ReceiveDonationParam : LappBaseParam
    {
        /// <summary>
        /// 转赠标识号【必填】
        /// </summary>
        public string DonationNo { get; set; }
    }
}
