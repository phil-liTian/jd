using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity.Bonus;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
   public class PreUserBonusRepo: BaseRepository.Mongo.ClientUserConsumeBaseRepository_Mongo<PreUserBonus, long>
    {
    }
}
