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
    public class WeixinMaterialRepo : MallBase_OPLog_Repository_Mongo<WeixinMaterial, long>
    {
        /// <summary>
        /// 列表页面分页查询
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="PageIndex">页数</param>
        /// <param name="PageSize">数量</param>       
        /// <returns></returns>
        public Task<List<WeixinMaterial>> GetList(long mallID, string type, string keyword="", int pageIndex = 1, int pageSize = 10)
        {
            var filterList = new List<FilterDefinition<WeixinMaterial>>();
            filterList.Add(Filter.Eq(x => x.MallID, mallID));
            filterList.Add(Filter.Eq(x => x.Type, type));
            filterList.Add(Filter.Where(x=>x.Title.Contains(keyword)));
            var filter = Filter.And(filterList);

            SortDefinition<WeixinMaterial> sort = Sort.Descending(t => t.ID);
            int limit = pageSize;
            int skip = (pageIndex - 1) * pageSize;
            return GetListAsync(filter, sort: sort, limit: limit, skip: skip);
        }

        public Task<WeixinMaterial> GetAsync(long mallID, string type, long id)
        {
            return GetAsync(t => t.MallID == mallID && t.ID == id && t.Type == type && t.Status == Status.Normal);
        }

        public Task<WeixinMaterial> GetAsync(long mallID, long id)
        {
            return GetAsync(t => t.MallID == mallID && t.ID == id && t.Status == Status.Normal);
        }
    }
}
