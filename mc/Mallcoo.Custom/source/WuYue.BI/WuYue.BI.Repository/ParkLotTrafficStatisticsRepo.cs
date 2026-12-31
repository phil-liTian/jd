using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WuYue.BI.Entity;
using WuYue.BI.Repository.Mongo;

namespace WuYue.BI.Repository
{
    /// <summary>
    /// 停车场车流
    /// </summary>
    public class ParkLotTrafficStatisticsRepo : WuYueBIBaseRepository_Mongo<ParkLotTrafficStatistics, long>
    {
        public async Task GetLastOne(long mallid)
        {
            
        }
    }
}
