using Mc.Custom.ClientApp.Service.ContractModel.Coupon.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Coupon.Model
{
    public class CouponComboineReturnExecuteModel
    {
        /// <summary>
        /// 券撤销详情
        /// </summary>
        public List<CouponCancelUnit> Coupons { get; set; }
    }
}
