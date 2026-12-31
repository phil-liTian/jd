using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp.Coupon
{
    /// <summary>
    /// 核销商家
    /// </summary>
    public class JoinShop
    {
        /// <summary>
        ///商家ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        ///商家名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 业态ID
        /// </summary>
        public long CommercialTypeID { get; set; }

        /// <summary>
        /// 业态名称
        /// </summary>
        public string CommercialTypeName { get; set; }
    }
}
