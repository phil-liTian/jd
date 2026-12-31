using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.ClientApp.ContractModel.DTO
{
    /// <summary>
    /// 小票二维码领券
    /// </summary>
    public class GetCouponParam : LappBaseParam
    {
        /// <summary>
        /// 发券ID
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 发券渠道 1：猫管家 2：小票二维码
        /// </summary>
        public int sendType { get; set; }
    }
}
