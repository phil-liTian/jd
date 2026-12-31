using ShoppingMall.Entity.Coupon;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository
{
    public class DiscountCouponUseInfoRepository : ShoppingMallBaseRepository_Mongo<DiscountCouponUseRecord, long>
    {
    }
}
