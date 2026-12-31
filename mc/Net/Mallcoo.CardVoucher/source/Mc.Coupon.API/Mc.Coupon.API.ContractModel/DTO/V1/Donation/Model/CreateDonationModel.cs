using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.Donation
{
    /// <summary>
    /// 创建券转赠 接口回参
    /// </summary>
    public class CreateDonationModel
    {
        /// <summary>
        /// 转赠标识
        /// </summary>
        public string DonationNo { get; set; }
    }
}
