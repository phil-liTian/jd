using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    public class ChangeUserStatusHistoryRepo : ClientUserBaseRepository_Mongo<ChangeUserStatusHistory, long>
    {
        public async Task<List<ChangeUserStatusHistory>> GetList(long mallid, long tableKeyID, UserUpdateStatusType type, int pageIndex = 1, int pageSize = 0)
        {
            var filter = GetFilter(mallid, tableKeyID, type);
            var list = await GetListAsync(filter, null, Sort.Descending(t => t.ID), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        public async Task<long> GetCount(long mallid, long userid, UserUpdateStatusType type)
        {
            var filter = GetFilter(mallid, userid, type);
            long count = await CountAsync(filter);
            return count;
        }
      
        public FilterDefinition<ChangeUserStatusHistory> GetFilter(long mallid, long tableKeyID, UserUpdateStatusType type)
        {
            List<FilterDefinition<ChangeUserStatusHistory>> filterList = new List<FilterDefinition<ChangeUserStatusHistory>>();
            filterList.Add(Filter.Eq("MallID", mallid));
            filterList.Add(Filter.Eq("TableKeyID", tableKeyID));
            filterList.Add(Filter.Eq("UserUpdateStatusType", type));
            var filter = Filter.And(filterList);
            return filter;
        }
    }
}