using Mc.Promotion.BaseRepository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.TaskCore.Repository
{
    /// <summary>
    /// 商场信息
    /// </summary>
    public class MallRepo : MallSPBaseRepository_Mongo<Mall.Entity.Mall, long>
    {
        public async Task<List<Mall.Entity.Mall>> GetList(List<long> mallIDList, string city, Mall.Enum.Status? status, string keywords, int pageIndex, int pageSize)
        {
            var filter = GetFilter(mallIDList, city, status, keywords);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        public FilterDefinition<Mall.Entity.Mall> GetFilter(List<long> mallIDList, string city, Mall.Enum.Status? status, string keywords)
        {
            List<FilterDefinition<Mall.Entity.Mall>> filterList = new List<FilterDefinition<Mall.Entity.Mall>>();

            if (!string.IsNullOrEmpty(keywords))
            {
                filterList.Add(Filter.Or(Filter.Where(t => t.Name.ToLower().Contains(keywords.ToLower())), Filter.Where(t => t.Address.ToLower().Contains(keywords.ToLower()))));
            }
            if (!string.IsNullOrEmpty(city))
            {
                filterList.Add(Filter.Eq("City", city));
            }
            if (status.HasValue)
            {
                filterList.Add(Filter.Eq("Status", status));
            }
            if (mallIDList != null && mallIDList.Count > 0)
            {
                filterList.Add(Filter.In(x => x.ID, mallIDList));
            }
            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
