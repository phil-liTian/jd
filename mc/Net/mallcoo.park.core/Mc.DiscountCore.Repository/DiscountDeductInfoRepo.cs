using MallCoo.Framework.MongoDB;
using Mc.Discount.BaseRepository.Mongo;
using Mc.Park.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.DiscountCore.Repository
{
    public class DiscountDeductInfoRepo : DiscountBaseRepository_Mongo<DiscountUseInfo, long>
    {
        public async Task<DiscountUseInfo> Get(long mallID, int busiType, string busiID, string businessID)
        {
            // 业务数据id有值时，不带时间查询。无值时防止数据过多，用时间做限制。
            if (!string.IsNullOrWhiteSpace(businessID))
            {
                return await GetAsync(x => x.MallID == mallID && x.BusinessID == businessID && x.BusiType == busiType && x.BusiID == busiID, sortExp: x => x.ID, sortType: SortType.Descending, readPreference: MongoDB.Driver.ReadPreference.Primary);
            }
            else
            {
                //CreateTime最近半小时
                return await GetAsync(x => x.MallID == mallID && x.BusinessID == businessID && x.CreateTime > DateTime.Now.AddDays(-7) && x.BusiType == busiType && x.BusiID == busiID, sortExp: x => x.ID, sortType: SortType.Descending, readPreference: MongoDB.Driver.ReadPreference.Primary);
            }
        }
    }
}
