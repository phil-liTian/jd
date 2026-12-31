#if Mc_Mall_Enum
using Mc.Mall.Enum;
#else
using Mallcoo.Lib.Enum;
#endif
using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Enum;

namespace Mc.ClientUser.Repository
{
    public class CheckinRecordRepo : BaseRepository.Mongo.ClientUserConsumeBaseRepository_Mongo<CheckInRecord, long>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="StartTime"></param>
        /// <param name="EndTime"></param>
        /// <param name="status"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<CheckInRecord>> GetList(long? mallid, string nickName, string mobile, string cardno, DateTime? checkintimestart, DateTime? checkintimeend, int? giveStatus, int? GetStatus, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallid, nickName, mobile, cardno, checkintimestart, checkintimeend,giveStatus, GetStatus,null);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.CheckinTime), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="count"></param>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<long> GetCount(long? mallid, string nickName, string mobile, string cardno, DateTime? checkintimestart, DateTime? checkintimeend, int? giveStatus, int? GetStatus)
        {
            var filter = GetFilter(mallid, nickName, mobile, cardno, checkintimestart, checkintimeend, giveStatus, GetStatus,null);
            long count = await CountAsync(filter);
            return count;
        }

        public FilterDefinition<CheckInRecord> GetFilter(long? mallid, string nickName, string mobile, string cardno, DateTime? checkintimestart, DateTime? checkintimeend, int? giveStatus, int? GetStatus, long? id)
        {
            List<FilterDefinition<CheckInRecord>> filterList = new List<FilterDefinition<CheckInRecord>>();
            if (mallid.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallid.Value));
            }
            if (!string.IsNullOrEmpty(nickName) && nickName.Length>0)
            {
                filterList.Add(Filter.Where(x => x.NickName.Contains(nickName)));
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                filterList.Add(Filter.Eq(x => x.Mobile, mobile));
            }
            if (!string.IsNullOrEmpty(cardno))
            {
                filterList.Add(Filter.Eq(x => x.CardNo, cardno));
            }
            if (checkintimestart.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.CheckinTime, checkintimestart.Value));
            }
            if (checkintimeend.HasValue)
            {
                var endtime = checkintimeend.Value.AddDays(1).AddSeconds(-1);
                filterList.Add(Filter.Lte(x => x.CheckinTime, endtime));
            }
            if (giveStatus.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.GiveStatus, giveStatus.Value));
            }
            if (GetStatus.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.GetStatus, GetStatus.Value));
            }
            if (id.HasValue)
            {
                filterList.Add(Filter.Lt(x => x.ID, id.Value));
            }
            var filter = Filter.And(filterList);
            return filter;
        }

        public async Task<List<CheckInRecord>> GetListExport(long? mallid, string nickName, string mobile, string cardno, DateTime? checkintimestart, DateTime? checkintimeend, int? giveStatus,int? GetStatus, int pageSize, long? id)
        {
            FilterDefinition<CheckInRecord> filter;
            if (id.HasValue)
            {
                filter = GetFilter(mallid, nickName, mobile, cardno, checkintimestart, checkintimeend, giveStatus, GetStatus, id.Value);
            }
            else
            {
                filter = GetFilter(mallid, nickName, mobile, cardno, checkintimestart, checkintimeend, giveStatus, GetStatus, null);
            }
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize);
            return list;
        }

    }
}
