using Mallcoo.BzLog.AOP;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.YXCMEGA;
using Mc.Custom.Enum;
using System;
using MongoDB.Driver;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace Mc.Custom.MP.Repository.YXCMEGA
{
    public class YXCBlackCardRecordRepository : CustomBaseRepository_Mongo<YXCBlackCardRecord, long>
    {
        #region 构造函数
        /// <summary>
        /// 构造函数 使用标准版
        /// </summary>
        public YXCBlackCardRecordRepository() : base()
        {

        }
        #endregion

        public async Task<List<YXCBlackCardRecord>> GetListAsync(long mallId, long? configId, bool? isUse)
        {
            var filter = Filter.Eq(o => o.MallID, mallId);
            if (configId.HasValue == true)
            {
                filter = Filter.And(filter, Filter.Eq(o => o.ConfigID, configId.Value));
            }
            if (isUse.HasValue == true)
            {
                filter = Filter.And(filter, Filter.Eq(o => o.IsUse, isUse.Value));
            }
            return await GetListAsync(filter);
        }

        /// <summary>
        /// 获取列表分页数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<YXCBlackCardRecord>, long>> GetRecordList(long mallID, long? configId, int? isUse, int pageIndex, int pageSize, string mobile, DateTime? TimeStart, DateTime? TimeEnd)
        {
            var filter = Filter.Where(o => o.MallID == mallID);
            if (configId.HasValue == true)
            {
                filter = Filter.And(filter, Filter.Eq(o => o.ConfigID, configId.Value));
            }
            if (isUse.HasValue == true)
            {
                filter = Filter.And(filter, Filter.Eq(o => o.IsUse, isUse.Value == 1?true:false));
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                filter = Filter.And(filter, Filter.Where(o => o.Mobile == mobile));
            }
            if (TimeStart.HasValue)
            {
                filter = Filter.And(filter, Filter.Gte(e => e.RewardTime, TimeStart.Value));
            }
            if (TimeEnd.HasValue)
            {
                var endtime = TimeEnd.Value.AddDays(1).AddSeconds(-1);
                filter = Filter.And(filter, Filter.Lte(e => e.RewardTime, endtime));
            }
            var sort = Sort.Descending(x => x.ID);

            if (pageIndex == 0)
            {
                var allList = await base.GetListAsync(filter, sort: sort);
                return new Tuple<List<YXCBlackCardRecord>, long>(allList, 0);
            }

            var count = await base.CountAsync(filter);
            var list = await base.GetListAsync(filter, null, sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<List<YXCBlackCardRecord>, long>(list, count);
        }
    }
}
