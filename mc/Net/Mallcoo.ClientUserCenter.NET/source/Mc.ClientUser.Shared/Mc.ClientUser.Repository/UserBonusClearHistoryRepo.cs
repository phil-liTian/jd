using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Entity.Bonus;

namespace Mc.ClientUser.Repository
{
    public class UserBonusClearHistoryRepo: ClientUserConsumeBase_OPLog_Repository_Mongo<UserBonusClearHistory, long>
    {
    }
}
