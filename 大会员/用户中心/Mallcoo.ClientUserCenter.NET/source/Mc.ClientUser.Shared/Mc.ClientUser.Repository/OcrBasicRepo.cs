using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.BaseRepository.Mongo;
using Mc.Mall.Entity;
using MongoDB.Driver;

namespace Mc.ClientUser.Repository
{
    public class OcrBasicRepo : MallBaseOcrRepository_Mongo<OcrBasic, long>
    {
        /// <summary>
        /// 猫酷众包-拍照积分列表导出
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<List<OcrBasic>> SelfDevelopDiscernExport(long? mallID, DateTime? applytimeStart, DateTime? applytimeEnd, int pageSize, long? id)
        {
            FilterDefinition<OcrBasic> filter;

            filter = GetFilter(mallID, applytimeStart, applytimeEnd, id);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize);

            return list;

        }

        /// <summary>
        /// 获取列表数量
        /// </summary>
        /// <param name="MallID"></param>
        /// <param name="mallID"></param>
        /// <param name="applytimeStart"></param>
        /// <param name="applytimeEnd"></param>
        /// <param name="tradetimestart"></param>
        /// <param name="tradetimeend"></param>
        /// <param name="approvedtimestart"></param>
        /// <param name="approvedtimeend"></param>
        /// <param name="status"></param>
        /// <param name="verifyErrCode"></param>
        /// <returns></returns>
        public async Task<long> SelfDevelopDiscernGetCount(long? mallID, DateTime? applytimeStart, DateTime? applytimeEnd)
        {
            var filter = GetFilter(mallID, applytimeStart, applytimeEnd, null);

            long count = await CountAsync(filter);
            return count;
        }
        private FilterDefinition<OcrBasic> GetFilter(long? mallID, DateTime? applytimeStart, DateTime? applytimeEnd, long? id)
        {
            List<FilterDefinition<OcrBasic>> filterList = new List<FilterDefinition<OcrBasic>>();
            if (id.HasValue)
            {
                filterList.Add(Filter.Lt(x => x.ID, id.Value));
            }
            if (mallID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallID.Value));
            }
            if (applytimeStart.HasValue)
            {
                filterList.Add(Filter.Gt(x => x.CreatedOn, applytimeStart.Value));
            }
            if (applytimeEnd.HasValue)
            {
                var endtime = applytimeEnd.Value.AddDays(1).AddSeconds(-1);
                filterList.Add(Filter.Lte(x => x.CreatedOn, endtime));
            }
            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
