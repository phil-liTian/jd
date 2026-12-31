using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.ClientApp.ContractModel.DTO
{
    public class GetDetailByIDParam : LappBaseParam
    {
        /// <summary>
        /// 券ID
        /// </summary>
        public long CouponID { get; set; }
    }
}
