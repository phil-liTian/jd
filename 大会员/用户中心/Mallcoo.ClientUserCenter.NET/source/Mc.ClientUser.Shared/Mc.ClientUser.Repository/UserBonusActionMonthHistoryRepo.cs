using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.Bonus;

namespace Mc.ClientUser.Repository
{
    public class UserBonusActionMonthHistoryRepo : ClientUserConsumeBase_OPLog_Repository_Mongo<UserBonusActionMonthHistory, long>
    {
    }
}
