using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.ContractModel.V1.Coupon
{
    public class SendCouponResponse : BaseResponse
    {
        public string coupon_id { get; set; }
    }
}
