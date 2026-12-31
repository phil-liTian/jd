using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.Donation
{
    /// <summary>
    /// 获取指定转赠信息 接口入参
    /// </summary>
    public class GetDonationInfoByNoParam : BaseParam
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 转赠标识号
        /// </summary>
        public string DonationNo { get; set; }
    }
}
