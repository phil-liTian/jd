using Mc.DiscountCore.BaseRepository.Mongo;
using Mc.Park.Entity.QualificationDiscount;
using Mc.Park.Enum.QualificationDiscount;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.DiscountCore.Repository.Qualification
{
    /// <summary>
    /// 
    /// </summary>
    public class QDSettingDicRepo : DiscountCoreBaseRepository_Mongo<QDSettingDic, long>
    {
        public async Task<List<QDSettingDic>> GetQDSettingDicList(BusiType busiType)
        {
            var filter = GetFilter(busiType);
            return await GetListAsync(filter, null, Sort.Descending(x => x.SortWeight).Ascending(x => x.ID));
        }

        public FilterDefinition<QDSettingDic> GetFilter(BusiType busiType)
        {
            List<FilterDefinition<QDSettingDic>> filterList = new List<FilterDefinition<QDSettingDic>>();
            filterList.Add(Filter.Where(x => x.BusiType == busiType));

            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
