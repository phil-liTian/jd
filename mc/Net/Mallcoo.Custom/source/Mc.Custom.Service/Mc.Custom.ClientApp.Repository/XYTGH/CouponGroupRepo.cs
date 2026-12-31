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
    public class CouponGroupRepo : CustomBaseRepository_Mongo<CouponGroup, long>
    {
        public async Task<List<CouponGroup>> GetCouponGroup(long mallID,long couponChannel, long? cardId)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.CouponChannel == couponChannel && !x.IsDel);
            if (cardId.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(o => o.CardID == cardId));
            }

            return await base.GetListAsync(filter);

        }

    }

}
