using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V4.Coupon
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
    }
}
