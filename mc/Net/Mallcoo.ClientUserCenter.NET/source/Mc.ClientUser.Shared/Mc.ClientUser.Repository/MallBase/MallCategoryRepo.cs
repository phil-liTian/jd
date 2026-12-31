using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.BaseRepository.Mongo;
using Mc.Mall.Entity;
using MongoDB.Driver;
using Mc.Mall.Enum;

namespace Mc.ClientUser.Repository
{
    public class MallCategoryRepo : MallSPBaseRepository_Mongo<MallCategory, long>
    {
        /// <summary>
        /// 获取
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<List<MallCategory>> GetList(long? mallID, int? parentID = null)
        {
            List<FilterDefinition<MallCategory>> filterList = new List<FilterDefinition<MallCategory>>();

            if (mallID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallID.Value));
            }
            if (parentID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.ParentID, parentID.Value));
            }
            filterList.Add(Filter.Eq(x => x.Status, Status.Normal));
            var filter = Filter.And(filterList);

            var list = await GetListAsync(filter);

            var rlis = list.ToList();
            return rlis;
        }


        public async Task<List<MallCategory>> GetListByIds(IEnumerable<long> ids)
        {
            var list = await GetListAsync(x => ids.Contains(x.ID));
            return list.ToList();
        }

       
    }
}
