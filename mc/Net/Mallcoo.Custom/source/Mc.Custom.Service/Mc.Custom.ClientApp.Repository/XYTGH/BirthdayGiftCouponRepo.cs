using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.BirthdayGift;
using Mc.Custom.Entity.Deposit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.XYTGH
{
    public class BirthdayGiftCouponRepo : CustomBaseRepository_Mongo<BirthdayGiftCoupon, long>
    {
        public async Task<BirthdayGiftCoupon> GetBirthdayGiftCoupon(long mallID, long couponRuleID,long couponChannel)
        {
            return await base.GetAsync(Filter.Where(x => x.MallID == mallID && x.ID == couponRuleID && x.CouponChannel == couponChannel && !x.IsDel));
        }

        public async Task<List<BirthdayGiftCoupon>> GetBirthdayGiftCouponByIds(long mallID, long couponChannel, List<CouponInfo> infos)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.CouponChannel == couponChannel && !x.IsDel);
            if (infos != null && infos.Count > 0)
            {
                filter = Filter.And(filter, Filter.In(o => o.ID, infos.Select(o => o.CouponRulesID)));
            }
            return await base.GetListAsync(filter);
        }
    }

}
