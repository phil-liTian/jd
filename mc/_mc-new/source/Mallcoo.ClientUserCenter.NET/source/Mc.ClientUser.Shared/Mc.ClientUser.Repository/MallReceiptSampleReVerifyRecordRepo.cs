using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    public class MallReceiptSampleReVerifyRecordRepo : ClientUserBaseRepository_Mongo<MallReceiptSampleReVerifyRecord, long>
    {
        /// <summary>
        /// 猫酷众包-抽样复审列表导出
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<List<MallReceiptSampleReVerifyRecord>> GetExportList(long? mallID, DateTime? applytimeStart, DateTime? applytimeEnd, int pageSize, long? id)
        {
            FilterDefinition<MallReceiptSampleReVerifyRecord> filter;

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
        public async Task<long> GetCount(long? mallID, DateTime? applytimeStart, DateTime? applytimeEnd)
        {
            var filter = GetFilter(mallID, applytimeStart, applytimeEnd, null);

            long count = await CountAsync(filter);
            return count;
        }
        private FilterDefinition<MallReceiptSampleReVerifyRecord> GetFilter(long? mallID, DateTime? applytimeStart, DateTime? applytimeEnd, long? id)
        {
            List<FilterDefinition<MallReceiptSampleReVerifyRecord>> filterList = new List<FilterDefinition<MallReceiptSampleReVerifyRecord>>();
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
                filterList.Add(Filter.Gte(x => x.PosTicketBonusCreateTime, applytimeStart.Value));
            }
            if (applytimeEnd.HasValue)
            {
                var endtime = applytimeEnd.Value.AddDays(1).AddSeconds(-1);
                filterList.Add(Filter.Lte(x => x.PosTicketBonusCreateTime, endtime));
            }
            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
