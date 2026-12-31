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
    public class ChangeMobileHistoryRepo : ClientUserBaseRepository_Mongo<ChangeMobileHistory, long>
    {
        /// <summary>
        /// 获取商户列表 
        /// </summary>
        public async Task<List<ChangeMobileHistory>> GetList(long mallid, long userid, int pageIndex = 1, int pageSize = 0)
        {
            var filter = GetFilter(mallid, userid);
            var list = await GetListAsync(filter, null, Sort.Descending(t => t.CreateTime), pageSize, (pageIndex - 1) * pageSize);
            var rlis = list.ToList();
            return rlis;
        }


        /// <summary>
        /// 获取商户列表 Count
        /// </summary>
        public async Task<long> GetCount(long mallid, long userid)
        {
            var filter = GetFilter(mallid, userid);
            long count = await CountAsync(filter);
            return count;
        }


        public FilterDefinition<ChangeMobileHistory> GetFilter(long mallid, long userid)
        {
            List<FilterDefinition<ChangeMobileHistory>> filterList = new List<FilterDefinition<ChangeMobileHistory>>();
            filterList.Add(Filter.Eq("MallID", mallid));
            filterList.Add(Filter.Eq("UserID", userid));
            var filter = Filter.And(filterList);
            return filter;
        }

    }
}
