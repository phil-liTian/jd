using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    public class CheckinActivityStatisticsRepo : ClientUserBaseRepository_Mongo<CheckinActivityStatistics, long>
    {

    }
}
