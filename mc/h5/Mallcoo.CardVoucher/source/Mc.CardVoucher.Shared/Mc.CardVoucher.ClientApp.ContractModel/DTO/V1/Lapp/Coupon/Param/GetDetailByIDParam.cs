using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp.Coupon
{
    public class GetDetailByIDParam : LappBaseParam
    {
        /// <summary>
        /// 券ID【与券码二选一】
        /// </summary>
        public long CouponID { get; set; }

        /// <summary>
        /// 券码【与券ID二选一】
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 数据类型（1|更早的数据）
        /// </summary>
        public int DataType { get; set; }
    }
}
