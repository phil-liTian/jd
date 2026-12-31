using Mc.Park.BaseRepository.Mongo;
using Mc.Park.Entity.QualificationDiscount;
using Mc.Park.Enum.QualificationDiscount;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.MP.Repository.QualificationDiscount
{
    /// <summary>
    /// 
    /// </summary>
    public class QDSettingRepo : DiscountCoreBaseRepository_Mongo<QDSetting, string>
    {
        public async Task<List<QDSetting>> GetSortList(long mallID, BusiType busiType, SceneType? SceneType)
        {
            var filter = GetFilterSort(mallID, busiType, SceneType);
            var list = await GetListAsync(filter: filter, sort: Sort.Descending(x => x.IsStandard).Descending(x => x.SortWeight).Descending(x => x.CreateTime));
            return list;
        }

        public FilterDefinition<QDSetting> GetFilterSort(long mallID, BusiType busiType, SceneType? SceneType)
        {
            List<FilterDefinition<QDSetting>> filterList = new List<FilterDefinition<QDSetting>>();

            filterList.Add(Filter.Where(x => x.MallID == mallID && x.BusiType == busiType));

            if (SceneType.HasValue)
            {
                filterList.Add(Filter.Where(x => x.SceneType == SceneType.Value));
            }
            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
