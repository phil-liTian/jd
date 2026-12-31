using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.Entity.MallExtentionConfig;
using Mc.Mall.Enum;
using Mc.Custom.Entity.Coupons;

namespace Mc.Custom.MP.Repository
{
    /// <summary>
    /// 旅悦荟 三亚国际免税城 定制现金券领取日志
    /// </summary>
    public class CustomCouponRecordRepository : CustomBaseRepository_Mongo<CustomCouponRecord, long>
    {

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="keyWorld"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        public async Task<Tuple<List<CustomCouponRecord>, long>> GetCashCouponRecordList(long? mallID, string mobile, long? userID, int pageSize, int pageIndex)
        {
            var filter = Filter.Empty;
            if (mallID.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(x => x.MallID == mallID));
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                filter = Filter.And(filter, Filter.Where(x => x.Mobile == mobile));
            }
            if (userID.HasValue && userID != 0)
            {
                filter = Filter.And(filter, Filter.Where(x => x.UID == userID.Value));
            }
            var count = await base.CountAsync(filter);
            var sort = Sort.Descending(x => x.UpdateTime).Descending(x => x.ID);
            var list = await base.GetListAsync(filter, null, sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<List<CustomCouponRecord>, long>(list, count);

        }

    }
}
