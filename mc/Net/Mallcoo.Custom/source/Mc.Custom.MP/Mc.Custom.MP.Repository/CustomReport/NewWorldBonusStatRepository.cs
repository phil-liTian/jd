using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.CustomReport;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.CustomReport
{
    public class NewWorldBonusStatRepository : CustomReportBaseRepository_Mongo<NewWorldBonusStat, string>
    {
        public async Task<List<NewWorldBonusStat>> GetListAsync(IEnumerable<string> mallNames, string time, int type, int status = 1)
        {
            var filter = Filter.Eq(o => o.Day, time);
            filter = Filter.And(filter, Filter.Eq(o => o.Type, type));
            filter = Filter.And(filter, Filter.Eq(o => o.Status, status));
            if (mallNames != null)
            {
                filter = Filter.And(filter, Filter.In(o => o.MallName, mallNames));
            }
            return await GetListAsync(filter);
        }
    }
}
