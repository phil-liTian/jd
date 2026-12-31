

using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.CRMSync;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    public class BonusFailHistoryRepo : BaseRepository.Mongo.ClientUserConsumeBaseRepository_Mongo<BonusFailHistory, long>
    {
        
    }
}
