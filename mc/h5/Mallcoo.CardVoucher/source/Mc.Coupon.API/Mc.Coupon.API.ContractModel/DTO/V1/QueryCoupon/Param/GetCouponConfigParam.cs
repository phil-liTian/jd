using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1
{
    /// <summary>
    /// 查询商场卡券配置
    /// </summary>
    public class GetCouponConfigParam : BaseParam
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long mallID { get; set; }
    }
}
