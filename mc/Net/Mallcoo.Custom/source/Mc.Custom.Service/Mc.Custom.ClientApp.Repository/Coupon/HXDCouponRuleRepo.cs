using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Coupons;
using Mc.Custom.Enum.Coupon;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.Coupon
{
    public class HXDCouponRuleRepo : CustomBaseRepository_Mongo<HXDCouponRule, long>
    {
        public async Task<HXDCouponRule> GetCouponRuleAsync(long mallID)
        {
            var filter = Filter.Where(o => o.MallID == mallID && o.RuleStatus == Enum.Coupon.HXCCouponRuleStatus.Normal && !o.IsDel);
            var sort = Sort.Descending(x => x.UpdateTime).Descending(x => x.ID);
            var list = await base.GetListAsync(filter, null, sort, limit: 1, skip: 0);
            if (list.Count > 0)
            {
                return list[0];
            }
            return null;
        }


        public async Task<HXDCouponRule> GetCouponRuleByShopID(long mallID, long shopID, HXCCouponType couponType = HXCCouponType.Vouchers)
        {
            var filter = Filter.Where(o => o.MallID == mallID && o.RuleStatus == Enum.Coupon.HXCCouponRuleStatus.Normal && !o.IsDel);
            if (shopID != 0)
            {
                filter = Filter.And(filter, Filter.Where(e => e.ApprovalShopList.Any(o => o.ShopID == shopID)));
            }
            if (couponType == HXCCouponType.Vouchers)
            {
                filter = Filter.And(filter, Filter.Where(e => e.CouponType == HXCCouponType.Vouchers || e.CouponType == null));
            }
            else
            {
                filter = Filter.And(filter, Filter.Where(e => e.CouponType == couponType));
            }



            var sort = Sort.Descending(x => x.UpdateTime).Descending(x => x.ID);
            var list = await base.GetListAsync(filter, null, sort, limit: 1, skip: 0);
            if (list.Count > 0)
            {
                return list[0];
            }
            return null;
        }


    }
}
