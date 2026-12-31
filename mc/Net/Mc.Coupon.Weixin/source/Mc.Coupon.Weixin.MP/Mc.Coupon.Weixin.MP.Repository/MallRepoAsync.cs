using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.Coupon.Weixin.Entity.SPMall;
using Mc.Coupon.Weixin.Entity.WX;
using Mc.Coupon.Weixin.Enum.WxCoupon;
using Mc.Coupon.Weixin.Repository;

namespace Mc.Coupon.Weixin.MP.Repository
{
    /// <summary>
    /// 商场
    /// </summary>
    public class MallRepoAsync : SPMallBaseRepository_MongoAsync<Mall, long>
    {
        public async Task<List<Mall>> GetList(string name, int page, int limit)
        {
            var filter = Filter.Where(x => x.Status == 1);
            if (!string.IsNullOrEmpty(name))
            {
                long mallId = 0;
                if (long.TryParse(name, out mallId))
                {
                    var filter1 = Filter.Eq(x => x.ID, mallId);
                    if (await ExistsAsync(filter1))
                    {
                        var list1 = await GetListAsync(filter1);
                        return list1;
                    }
                }
                string lowerName = name.ToLower();
                filter = filter & Filter.Where(x => x.Name.ToLower().Contains(lowerName) || x.ENName.ToLower().Contains(lowerName) || x.PinYin.ToLower().Contains(lowerName));
            }
            var sort = Sort.Ascending(x => x.Name);
            var list = await GetListAsync(filter, sort: sort, limit: limit, skip: (page - 1) * limit);
            return list;

        }
    }
}