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
    public class CheckinRepo : ClientUserBaseRepository_Mongo<Checkin, long>
    {
        public async Task<List<Checkin>> GetList(long mallid, long userid, int pageIndex = 1, int pageSize = 10, DateTime? st = null, DateTime? et = null)
        {
            List<FilterDefinition<Checkin>> filterList = new List<FilterDefinition<Checkin>>();
            filterList.Add(Filter.Eq(t => t.MallID, mallid));
            filterList.Add(Filter.Eq(t => t.UID, userid));
            if (st.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.CheckinTime, st.Value));
            }
            if (et.HasValue)
            {
                filterList.Add(Filter.Lte(x => x.CheckinTime, et.Value));
            }
            var filter = Filter.And(filterList);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        public async Task<long> GetCount(long mallid, long userid, int pageIndex = 1, int pageSize = 10, DateTime? st = null, DateTime? et = null)
        {
            List<FilterDefinition<Checkin>> filterList = new List<FilterDefinition<Checkin>>();
            filterList.Add(Filter.Eq(t => t.MallID, mallid));
            filterList.Add(Filter.Eq(t => t.UID, userid));
            if (st.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.CheckinTime, st.Value));
            }
            if (et.HasValue)
            {
                filterList.Add(Filter.Lte(x => x.CheckinTime, et.Value));
            }
            var filter = Filter.And(filterList);
            var count = await CountAsync(filter);
            return count;
        }

        public async Task<List<Checkin>> GetList(long mallid, long userid, DateTime? st = null, DateTime? et = null)
        {
            List<FilterDefinition<Checkin>> filterList = new List<FilterDefinition<Checkin>>();
            filterList.Add(Filter.Eq(t => t.MallID, mallid));
            filterList.Add(Filter.Eq(t => t.UID, userid));
            if (st.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.CheckinTime, st.Value));
            }
            if (et.HasValue)
            {
                filterList.Add(Filter.Lte(x => x.CheckinTime, et.Value));
            }
            var filter = Filter.And(filterList);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID));
            return list;
        }
    }
}
