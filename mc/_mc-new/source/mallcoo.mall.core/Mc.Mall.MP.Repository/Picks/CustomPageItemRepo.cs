using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    public class CustomPageItemRepo : BaseETRepo<CustomPageItem, long>
    {
        public Task<List<CustomPageItem>> GetList(long? ID, long? mallID, string name, Status? status, string sf = "_id", string sd = "desc", int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetListFilter(ID, mallID, name, status);

            SortDefinition<CustomPageItem> sort = null;
            sort = sd == "desc" ? Sort.Descending(t => t.ID) : Sort.Ascending(t => t.ID);
            int limit = pageSize;
            int skip = (pageIndex - 1) * pageSize;
            return GetListAsync(filter, sort: sort, limit: limit, skip: skip);
        }
        public Task<long> GetCount(long? ID, long? mallID, string name, Status? status)
        {
            var filter = GetListFilter(ID, mallID, name, status);
            return CountAsync(filter);
        }

        FilterDefinition<CustomPageItem> GetListFilter(long? ID, long? mallID, string name, Status? status)
        {
            var filterList = new List<FilterDefinition<CustomPageItem>>();
            if (ID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.ID, ID.Value));
            }
            if (mallID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallID.Value));
            }
            if (!string.IsNullOrEmpty(name))
            {
                filterList.Add(Filter.Where(x => x.Name.ToLower().Contains(name.ToLower())));
            }

            if (status.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.Status, status.Value));
            }
            else
            {
                filterList.Add(Filter.Ne(x => x.Status, Status.Deleted));
            }

            return Filter.And(filterList);
        }
    }
}
