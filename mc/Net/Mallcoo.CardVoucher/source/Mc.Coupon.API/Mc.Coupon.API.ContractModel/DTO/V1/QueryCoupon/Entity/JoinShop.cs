using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon
{
    /// <summary>
    /// 核销商家
    /// </summary>
    public class JoinShop
    {
        /// <summary>
        /// 商场ID（商家对应的商场ID）
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///商家ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        ///商家名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        ///商家Logo
        /// </summary>
        public string Logo { get; set; }

        /// <summary>
        /// 补差比例（例：75%在此处值为 75.0）
        /// </summary>
        public double CompenScale { get; set; }

        /// <summary>
        /// 是否已设置补差比例
        /// </summary>
        public bool IsCompenScaleSet { get; set; }
    }
}
