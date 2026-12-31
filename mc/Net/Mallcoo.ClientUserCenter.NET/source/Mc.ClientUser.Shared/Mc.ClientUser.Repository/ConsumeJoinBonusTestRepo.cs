using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity.Bonus;

namespace Mc.ClientUser.Repository
{
    public class ConsumeJoinBonusTestRepo : BaseRepository.Mongo.ClientUserConsumeBaseRepository_Mongo<ConsumeJoinBonusTest, long>
    {
    }
}
