using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon
{
    /// <summary>
    /// 适用商场
    /// </summary>
    public class JoinMall
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        ///商场名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        ///商场Logo
        /// </summary>
        public string Logo { get; set; }
    }
}
