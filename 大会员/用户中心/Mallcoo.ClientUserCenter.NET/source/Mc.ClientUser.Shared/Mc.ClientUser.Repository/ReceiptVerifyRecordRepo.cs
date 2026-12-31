using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity.OutSourcing;
using Mc.ClientUser.Enum;
using MongoDB.Driver;

namespace Mc.ClientUser.Repository
{
    public class ReceiptVerifyRecordRepo : ClientUserBaseRepository_Mongo<ReceiptVerifyRecord, long>
    {
        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="mallIDList"></param>
        /// <param name="approvedStartTime"></param>
        /// <param name="approvedStartTimeEnd"></param>
        /// <param name="approvedEndTime"></param>
        /// <param name="approvedEndTimeEnd"></param>
        /// <param name="status"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<ReceiptVerifyRecord>> OutSourceGetList(List<long> mallIDList, long? mallID, DateTime? approvedStartTime, DateTime? approvedStartTimeEnd, DateTime? approvedEndTime, DateTime? approvedEndTimeEnd, ReceiptVerifyStatus? status, long currentUser, int pageIndex = 1, int pageSize = 10)
        {
            var filter = OutSourceGetFilter(mallIDList,mallID, approvedStartTime, approvedStartTimeEnd, approvedEndTime, approvedEndTimeEnd, status, currentUser, null);

            SortDefinition<ReceiptVerifyRecord> sort = Sort.Descending(t => t.ID);
            if (status.HasValue && status == ReceiptVerifyStatus.Approving)
            {
                sort = Sort.Ascending(t => t.ID);
            }

            var list = await GetListAsync(filter, null, sort, pageSize, (pageIndex - 1) * pageSize);

            var rlis = list.ToList();
            return rlis;
        }

        /// <summary>
        /// 总数量
        /// </summary>
        /// <param name="mallIDList"></param>
        /// <param name="approvedStartTime"></param>
        /// <param name="approvedStartTimeEnd"></param>
        /// <param name="approvedEndTime"></param>
        /// <param name="approvedEndTimeEnd"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public async Task<long> OutSourceGetCount(List<long> mallIDList, long? mallID, DateTime? approvedStartTime, DateTime? approvedStartTimeEnd, DateTime? approvedEndTime, DateTime? approvedEndTimeEnd, ReceiptVerifyStatus? status, long currentUser)
        {
            var filter = OutSourceGetFilter(mallIDList,mallID, approvedStartTime, approvedStartTimeEnd, approvedEndTime, approvedEndTimeEnd, status, currentUser, null);

            long count = await CountAsync(filter);
            return count;
        }

        public async Task<List<ReceiptVerifyRecord>> OutSourceGetListExport(List<long> mallIDList,long? mallID, DateTime? approvedStartTime, DateTime? approvedStartTimeEnd, DateTime? approvedEndTime, DateTime? approvedEndTimeEnd, ReceiptVerifyStatus? status, long currentUser, int pageSize, long? id)
        {
            FilterDefinition<ReceiptVerifyRecord> filter;
            if (id.HasValue)
            {
                filter = OutSourceGetFilter(mallIDList,mallID, approvedStartTime, approvedStartTimeEnd, approvedEndTime, approvedEndTimeEnd, status, currentUser, id);
            }
            else
            {
                filter = OutSourceGetFilter(mallIDList,mallID, approvedStartTime, approvedStartTimeEnd, approvedEndTime, approvedEndTimeEnd, status, currentUser, null);
            }

            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize);

            return list;
        }

        /// <summary>
        /// 查询条件
        /// </summary>
        /// <param name="mallIDList"></param>
        /// <param name="approvedStartTime"></param>
        /// <param name="approvedStartTimeEnd"></param>
        /// <param name="approvedEndTime"></param>
        /// <param name="approvedEndTimeEnd"></param>
        /// <param name="status"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        private FilterDefinition<ReceiptVerifyRecord> OutSourceGetFilter(List<long> mallIDList, long? mallID, DateTime? approvedStartTime, DateTime? approvedStartTimeEnd, DateTime? approvedEndTime, DateTime? approvedEndTimeEnd, ReceiptVerifyStatus? status, long currentUser, long? id)
        {
            List<FilterDefinition<ReceiptVerifyRecord>> filterList = new List<FilterDefinition<ReceiptVerifyRecord>>();
            if (mallIDList != null && mallIDList.Count > 0)
            {
                filterList.Add(Filter.In(x => x.MallID, mallIDList));
            }
            if (mallID.HasValue && mallID.Value != 0)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallID.Value));
            }
            if (approvedStartTime.HasValue)
            {
                filterList.Add(Filter.Gt(x => x.ApprovedStartTime, approvedStartTime.Value));
            }
            if (approvedStartTimeEnd.HasValue)
            {
                var endtime = approvedStartTimeEnd.Value.AddDays(1).AddSeconds(-1);
                filterList.Add(Filter.Lte(x => x.ApprovedStartTime, endtime));
            }
            if (approvedEndTime.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.ApprovedEndTime, approvedEndTime.Value));
            }
            if (approvedEndTimeEnd.HasValue)
            {
                var endtime = approvedEndTimeEnd.Value.AddDays(1).AddSeconds(-1);
                filterList.Add(Filter.Lte(x => x.ApprovedEndTime, endtime));
            }
            if (status.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.ReceiptVerifyStatus, status.Value));
            }
            if (currentUser > 0)
            {
                filterList.Add(Filter.Eq(x => x.CreatorID, currentUser));
            }
            if (id.HasValue)
            {
                filterList.Add(Filter.Lt(x => x.ID, id.Value));
            }

            var filter = Filter.And(filterList);

            return filter;
        }
    }
}
