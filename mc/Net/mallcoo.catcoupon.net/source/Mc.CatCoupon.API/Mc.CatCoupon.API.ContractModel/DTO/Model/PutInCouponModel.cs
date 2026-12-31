using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.API.ContractModel.DTO
{
    /// <summary>
    /// 投放券返回值
    /// </summary>
    public class PutInCouponModel
    {
        /// <summary>
        /// 猫管家投放ID
        /// </summary>
       public long CatPutInID { get; set; }

        /// <summary>
        /// 卡券投放ID
        /// </summary>
        public long PutInID { get; set; }
    }
}
