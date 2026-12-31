using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Coupon.Entity
{
    public class CouponCancelUnit
    {
        public string VCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Msg { get; set; }
    }
}
