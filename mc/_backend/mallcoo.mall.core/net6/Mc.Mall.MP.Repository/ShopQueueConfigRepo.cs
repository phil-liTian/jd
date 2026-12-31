using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    public class ShopQueueConfigRepo : MallBase_OPLog_Repository_Mongo<ShopQueueConfig, long>
    {

        /// <summary>
        /// 获取列表 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopname"></param>
        /// <param name="status"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<ShopQueueConfig>> GetList(long? mallID, string shopname, Status? status, int pageIndex = 1, int pageSize = 0)
        {
            var filter = GetFilter(mallID, shopname, status);
            var sortBy = Sort.Descending(x => x.ID);
            var list = await GetListAsync(filter, null, sortBy, pageSize, (pageIndex - 1) * pageSize);
            var rlis = list.ToList();
            return rlis;
        }


        /// <summary>
        /// 获取列表 Count
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopname"></param>
        /// <param name="status"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<long> GetCount(long? mallID, string shopname, Status? status)
        {
            var filter = GetFilter(mallID, shopname, status);
            long count = await CountAsync(filter);
            return count;
        }


        public FilterDefinition<ShopQueueConfig> GetFilter(long? mallID, string shopname, Status? status)
        {
            List<FilterDefinition<ShopQueueConfig>> filterList = new List<FilterDefinition<ShopQueueConfig>>();

            if (mallID.HasValue)
            {
                filterList.Add(Filter.Eq("MallID", mallID.Value));
            }
            if (!string.IsNullOrEmpty(shopname))
            {
                filterList.Add(Filter.Where(t => t.ShopName.Contains(shopname)));
            }
            if (status.HasValue)
            {
                filterList.Add(Filter.Eq("Status", status.Value));
            }
            else
            {
                filterList.Add(Filter.Ne("Status", Status.Deleted));
            }
            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
