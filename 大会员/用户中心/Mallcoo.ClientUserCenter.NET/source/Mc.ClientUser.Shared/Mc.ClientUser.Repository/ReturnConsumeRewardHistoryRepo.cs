using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.ClientUser.Repository
{
    public class ReturnConsumeRewardHistoryRepo : BaseRepository.Mongo.ClientUserConsumeBaseRepository_Mongo<ReturnConsumeRewardHistory, long>
    {
        
    }
}
