
using Mc.ClientUser.BaseRepository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Repository;
using MongoDB.Driver;
using Mc.Mall.Enum;



namespace Mc.ClientUser.Repository
{
    /// <summary>
    /// 商场
    /// </summary>
    public class MallGroupRepo : MallSPBaseRepository_Mongo<Mc.Mall.Entity.MallGroup, long>
    {
        /// <summary>
        /// 列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<Mc.Mall.Entity.MallGroup>> GetList(List<long> groupIDList,long? groupID,List<long> idList, string keyWords, int? crmType, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(groupIDList,groupID,idList, keyWords, crmType);

            var list = await GetListAsync(filter, null, Sort.Descending(t => t.ID), pageSize, (pageIndex - 1) * pageSize);

            var rlis = list.ToList();
            return rlis;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<long> GetCount(List<long> groupIDList, long? groupID, List<long> idList, string keyWords, int? crmType)
        {
            var filter = GetFilter(groupIDList,groupID,idList, keyWords, crmType);

            long count = await CountAsync(filter);
            return count;
        }

        /// <summary>
        /// 条件
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        private FilterDefinition<Mc.Mall.Entity.MallGroup> GetFilter(List<long> groupIDList, long? groupID, List<long> idList, string keyWords, int? crmType)
        {
            List<FilterDefinition<Mc.Mall.Entity.MallGroup>> filterList = new List<FilterDefinition<Mc.Mall.Entity.MallGroup>>();
            if (groupIDList?.Count > 0)
            {
                filterList.Add(Filter.Where(t => groupIDList.Contains(t.ID)));
            }
            if (groupID.HasValue)
            {
                filterList.Add(Filter.Eq(t => t.ID,groupID.Value));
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
            if (crmType.HasValue)
            {
                filterList.Add(Filter.Eq(t => t.CRMType, (CRMType)crmType.Value));
            }

            filterList.Add(Filter.Eq(t => t.Status, Status.Normal));
            var filter = Filter.And(filterList);

            return filter;
        }
    }
}
