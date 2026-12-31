using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Api.Request
{
    public class VerifyCouponRequest
    {
        public List<VerifyMv> VerifyProducts { get; set; }
        public long OrderId { get; set; }
        public long MallID { get; set; }
        public long ShopID { get; set; }

        public string SVCode { get; set; }

    }
}
