
using Mc.ClientUser.BaseRepository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Repository;
using MongoDB.Driver;
using Mc.Mall.Enum;
using System.Linq.Expressions;
using MongoDB.Bson;
using MallCoo.Framework.MongoDB;

namespace Mc.ClientUser.Repository
{
    /// <summary>
    /// 商场
    /// </summary>
    public class MallRepo : MallSPBaseRepository_Mongo<Mc.Mall.Entity.Mall, long>
    {
        public async Task<List<Mc.Mall.Entity.Mall>> GetMallListByIds(IEnumerable<long> ids)
        {
            var list = await GetListAsync(x => ids.Contains(x.ID) && x.Status == Status.Normal, null, t => t.ID, SortType.Ascending);
            return list;
        }

        public async Task<List<Mc.Mall.Entity.Mall>> GetMallList()
        {
            var list = await GetListAsync(x => x.Status == Status.Normal, null, t => t.ID, SortType.Ascending);
            return list;
        }

        /// <summary>
        /// 列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<Mc.Mall.Entity.Mall>> GetList(List<long> mallIDList, List<long> idList, string keyWords, Status? status, int? mallType, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallIDList, idList, keyWords, status, mallType);

            var list = await GetListAsync(filter, null, Sort.Descending(t => t.ID), pageSize, (pageIndex - 1) * pageSize);

            var rlis = list.ToList();
            return rlis;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<long> GetCount(List<long> mallIDList, List<long> idList, string keyWords, Status? status, int? mallType)
        {
            var filter = GetFilter(mallIDList, idList, keyWords, status, mallType);

            long count = await CountAsync(filter);
            return count;
        }

        /// <summary>
        /// 条件
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        private FilterDefinition<Mc.Mall.Entity.Mall> GetFilter(List<long> mallIDList, List<long> idList, string keyWords, Status? status, int? mallType)
        {
            List<FilterDefinition<Mc.Mall.Entity.Mall>> filterList = new List<FilterDefinition<Mc.Mall.Entity.Mall>>();
            if (mallIDList?.Count > 0)
            {
                filterList.Add(Filter.Where(t => mallIDList.Contains(t.ID)));
            }
            if (idList?.Count > 0)
            {
                filterList.Add(Filter.Where(t => idList.Contains(t.ID)));
            }

            if (!string.IsNullOrEmpty(keyWords))
            {
                keyWords = keyWords.Replace("+", "\\+");

                int idKey = 0;
                int.TryParse(keyWords, out idKey);
                filterList.Add(Filter.Where(t => t.Name.ToLower().Contains(keyWords.ToLower()) || t.ENName.ToLower().Contains(keyWords.ToLower()) || t.ID.Equals(idKey)));
            }
            if (status.HasValue)
            {
                filterList.Add(Filter.Eq(t => t.Status, status.Value));
            }
            else
            {
                filterList.Add(Filter.Ne(t => t.Status, Status.Deleted));
            }
            if (mallType.HasValue)
            {
                filterList.Add(Filter.Eq(t => t.MallType, mallType.Value));
            }


            var filter = Filter.And(filterList);

            return filter;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        public async Task<List<Mc.Mall.Entity.Mall>> GetMallListAsync(List<long> mallIds, string name = "")
        {
            List<FilterDefinition<Mc.Mall.Entity.Mall>> fieldlist = new List<FilterDefinition<Mc.Mall.Entity.Mall>>();

            if (mallIds?.Count > 0)
            {
                fieldlist.Add(Filter.In(t => t.ID, mallIds));
            }

            if (!string.IsNullOrEmpty(name))
            {
                name = name.Replace("+", "\\+");

                long mallid;
                if (long.TryParse(name, out mallid))
                {
                    fieldlist.Add(Filter.Where(t => t.Name.Contains(name) || t.ID == mallid));
                }
                else
                {
                    fieldlist.Add(Filter.Where(t => t.Name.Contains(name)));
                }
            }

            fieldlist.Add(Filter.Eq(x => x.Status, Status.Normal));
            var filter = Filter.And(fieldlist);
            var list = await GetListAsync2(filter, includeFieldExp: p => new { p.ID, p.Name, p.ENName, p.Status, p.SubGroupID, p.GroupID, p.IsOnline }, limit: 30);
            return list;
        }
        public async Task<List<Mc.Mall.Entity.Mall>> GetListAsync2(FilterDefinition<Mc.Mall.Entity.Mall> filter, Expression<Func<Mc.Mall.Entity.Mall, object>> includeFieldExp = null, ProjectionDefinition<Mc.Mall.Entity.Mall> projection = null, SortDefinition<Mc.Mall.Entity.Mall> sort = null, int limit = 0, int skip = 0, BsonValue hint = null, ReadPreference readPreference = null)
        {
            if (filter == null)
            {
                filter = Builders<Mc.Mall.Entity.Mall>.Filter.Empty;
            }
            if (includeFieldExp != null)
            {
                projection = IncludeFields(includeFieldExp);
            }

            FindOptions<Mc.Mall.Entity.Mall, Mc.Mall.Entity.Mall> option = CreateFindOptions(projection, sort, limit, skip, hint);
            return await (await GetCollection(readPreference).FindAsync(filter, option).ConfigureAwait(continueOnCapturedContext: false)).ToListAsync().ConfigureAwait(continueOnCapturedContext: false);
        }
    }
}
