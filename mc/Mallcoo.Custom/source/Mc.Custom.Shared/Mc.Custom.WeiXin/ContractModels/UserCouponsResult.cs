using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.WeiXin.ContractModels
{


    public class UserCouponsResult
    {
        public List<UserCouponsModel> CouponInfoList { get; set; }

        public int Count { get; set; }
    }

    public class UserCouponsModel
    {
        public long CouponID { get; set; }
        public string CouponName { get; set; }
        public string CouponRuleNo { get; set; }
        public int CouponType { get; set; }
        public string VCode { get; set; }
        public DateTime EnableTime { get; set; }
        public DateTime OverdueTime { get; set; }
    }
}
