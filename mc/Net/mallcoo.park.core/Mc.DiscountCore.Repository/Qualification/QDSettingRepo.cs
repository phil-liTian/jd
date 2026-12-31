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
    public class QDSettingRepo : DiscountCoreBaseRepository_Mongo<QDSetting, string>
    {
        public async Task<List<QDSetting>> GetQDSettingList(long mallID, BusiType busiType, SceneType sceneType)
        {
            var filter = GetFilter(mallID, busiType, sceneType);
            return await GetListAsync(filter, null, Sort.Descending(x => x.SortWeight).Ascending(x => x.ID));
        }

        public FilterDefinition<QDSetting> GetFilter(long mallID, BusiType busiType, SceneType sceneType)
        {
            List<FilterDefinition<QDSetting>> filterList = new List<FilterDefinition<QDSetting>>();
            filterList.Add(Filter.Where(x => x.MallID == mallID && x.BusiType == busiType 
            && x.SceneType == sceneType && x.IsOpen));
            
            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
