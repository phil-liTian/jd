using Mc.Park.BaseRepository.Mongo;
using Mc.Park.Entity.QualificationDiscount;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PE = Mc.Park.Enum;

namespace Mc.Park.MP.Repository.QualificationDiscount
{
    /// <summary>
    /// 
    /// </summary>
    public class SceneRecordRegistryRepo : DiscountCoreBaseRepository_Mongo<SceneRecordRegistry, string>
    {
        public async Task<List<SceneRecordRegistry>> GetList(int? BusiType = null, int? SceneType = null, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(BusiType, SceneType);
            var list = await GetListAsync(filter, null, sort: Sort.Descending(x => x.ID), limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return list;
        }

        public async Task<long> GetCount(int? BusiType = null, int? SceneType = null)
        {
            var filter = GetFilter(BusiType, SceneType);
            long count = await CountAsync(filter);
            return count;
        }

        public FilterDefinition<SceneRecordRegistry> GetFilter(int? BusiType = null, int? SceneType = null)
        {
            List<FilterDefinition<SceneRecordRegistry>> filterList = new List<FilterDefinition<SceneRecordRegistry>>();
            if (BusiType.HasValue)
            {
                filterList.Add(Filter.Where(x => x.BusiType == (PE.QualificationDiscount.BusiType)BusiType.Value));
            }
            if (SceneType.HasValue)
            {
                filterList.Add(Filter.Where(x => x.SceneType == (PE.QualificationDiscount.SceneType)SceneType.Value));
            }
            filterList.Add(Filter.Where(x => !x.IsDel));
            var filterAnd = Filter.And(filterList);

            return filterAnd;
        }
    }
}
