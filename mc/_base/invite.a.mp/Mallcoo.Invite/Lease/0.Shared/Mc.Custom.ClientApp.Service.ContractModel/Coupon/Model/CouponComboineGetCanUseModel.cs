using Mc.Custom.ClientApp.Service.ContractModel.Coupon.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Coupon.Model
{
    public class CouponComboineGetCanUseModel
    {
        public List<CouponComboineGetCanUse_CouponInfo> CouponInfoList { get; set; }
        public int Count { get; set; }
    }
}
