using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class DiscountCouponUpdateStatus
    {
        public long MallId { get; set; }

        public long Id { get; set; }

        public Enum.DiscountCouponStatus Status { get; set; }

        public long UserId { get; set; }

        public string UserName { get; set; }
    }
}
