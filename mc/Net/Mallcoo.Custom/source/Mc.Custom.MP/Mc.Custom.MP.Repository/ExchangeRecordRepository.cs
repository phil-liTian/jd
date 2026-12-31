using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository
{
    /// <summary>
    /// 积分兑换记录仓储
    /// </summary>
    public class ExchangeRecordRepository : CustomBaseRepository_Mongo<ExchangeRecord, string>
    {
        /// <summary>
        /// 列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        public async Task<Tuple<List<ExchangeRecord>, long>> GetList(long mallID, DateTime? startTime, DateTime? endTime, int pageSize = 10, int pageIndex = 1)
        {
            var filter = GetFilter(mallID, startTime, endTime);
            var sort = Sort.Descending(x => x.ExchangeTime);
            //var sort = Sort.Descending(x => x.ExchangeTime).Ascending(x => x.UID); //多字段排序
            //ProjectionDefinition<ExchangeRecord> projection = Projection.Include(x => x.ID).Include(x => x.UID);//包含字段
            long count = await base.CountAsync(filter);
            var list = await base.GetListAsync(filter, null, sort, pageSize, (pageIndex - 1) * pageSize);
            return new Tuple<List<ExchangeRecord>, long>(list, count);
        }

        /// <summary>
        /// 条件组合
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        private FilterDefinition<ExchangeRecord> GetFilter(long mallID, DateTime? startTime, DateTime? endTime)
        {
            List<FilterDefinition<ExchangeRecord>> filter = new List<FilterDefinition<ExchangeRecord>> { Filter.Where(x => x.MallID == mallID) };
            if (startTime.HasValue)
            {
                filter.Add(Filter.Where(x => x.ExchangeTime >= startTime.Value));
            }
            if (endTime.HasValue)
            {
                filter.Add(Filter.Where(x => x.ExchangeTime < endTime.Value.AddDays(1)));
            }

            return Filter.And(filter);
        }
    }
}
