using Mc.Custom.BaseRepository.Mongo;

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mc.Custom.Entity.Point;

namespace Mc.Custom.ClientApp.Repository.GHHL
{
    public class HLPointSettingRepo : CustomBaseRepository_Mongo<HLPointSetting, long>
    {
        public async Task<HLPointSetting> GetPointSetting(long mallID)
        {
            var filter = Filter.Where(o => o.MallID == mallID);
            var sort = Sort.Descending(x => x.ID);
            return await GetAsync(filter, null, sort);
        }


    }

}
