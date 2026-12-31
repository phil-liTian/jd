

using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.CRMSync;
using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    public class AddMemberRepo : BaseRepository.Mongo.ClientUserConsumeBaseRepository_Mongo<AddMember, long>
    {
        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="count"></param>
        /// <param name="mallID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<AddMember>> GetList(long? mallid, long? uid, string mobile, SyncState? SyncState, int pageIndex = 1, int pageSize = 0)
        {
            var filter = GetFilter(mallid, uid, mobile, SyncState);

            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);

            var rlis = list.ToList();
            return rlis;
        }

        public async Task<Tuple<List<AddMember>,long>> GetTupleList(long? mallid, long? uid, string mobile, SyncState? SyncState, int pageIndex = 1, int pageSize = 0)
        {
            var filter = GetFilter(mallid, uid, mobile, SyncState);

            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);
            long count = await CountAsync(filter);

            return new Tuple<List<AddMember>, long>(list, count);
        }

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="count"></param>
        /// <param name="mallID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<long> GetCount(long? mallid, long? uid, string mobile, SyncState? SyncState)
        {
            var filter = GetFilter(mallid, uid, mobile, SyncState);

            long count = await CountAsync(filter);
            return count;
        }

        private FilterDefinition<AddMember> GetFilter(long? mallid, long? uid, string mobile, SyncState? SyncState)
        {
            List<FilterDefinition<AddMember>> filterList = new List<FilterDefinition<AddMember>>();
            if (mallid.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallid.Value));
            }
            if (uid.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.UID, uid.Value));
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                filterList.Add(Filter.Eq(x => x.Mobile, mobile));
            }
            if (SyncState.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.SyncState, SyncState.Value));
            }
            filterList.Add(Filter.Ne(x => x.Status, Status.Deleted));
            var filter = Filter.And(filterList);

            return filter;
        }
    }
}
