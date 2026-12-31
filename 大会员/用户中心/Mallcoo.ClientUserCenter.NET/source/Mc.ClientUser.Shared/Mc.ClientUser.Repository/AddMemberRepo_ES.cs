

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
using Mc.ClientUser.BaseRepository.ElasticSearch;
using Nest;

namespace Mc.ClientUser.Repository
{
    /// <summary>
    /// AddMember-es-异步仓储
    /// </summary>
    public class AddMemberRepo_ES : ClientUserBaseRepository_ES<AddMember, long>
    {
        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="count"></param>
        /// <param name="mallID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<AddMember>, long>> GetList(long? mallid, long? uid, string mobile, SyncState? SyncState, int pageIndex = 1, int pageSize = 0)
        {
            var filter = GetQueryContainer(mallid, uid, mobile, SyncState);
            //QueryContainer filter = new QueryContainer();
            //跳过的数量
            int skip = (pageIndex - 1) * pageSize;

            var data = await base.GetListAsync(filterFunc: x => filter, limit: pageSize, skip: skip, sortExp: p => p.ID, sortType: SortOrder.Descending);

            return new Tuple<List<AddMember>, long>(data.Item2, data.Item1);
        }

        private QueryContainer GetQueryContainer(long? mallid, long? uid, string mobile, SyncState? SyncState)
        {
            QueryContainer allQuery = new QueryContainer();
            if (mallid.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(AddMember.MallID), Value = mallid.Value });
            }
            if (uid.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(AddMember.UID), Value = uid.Value });
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(AddMember.Mobile) + _keyword, Value = mobile });
            }
            if (SyncState.HasValue)
            {
                allQuery = allQuery && new QueryContainer(new TermQuery() { Field = nameof(AddMember.SyncState), Value = SyncState.Value });
            }
            var q = new QueryContainer(new TermQuery() { Field = nameof(AddMember.Status), Value = Mall.Enum.Status.Deleted });
            allQuery = allQuery && new QueryContainer(new BoolQuery { MustNot = new List<QueryContainer>() { q } });

            return allQuery;
        }
    }
}
