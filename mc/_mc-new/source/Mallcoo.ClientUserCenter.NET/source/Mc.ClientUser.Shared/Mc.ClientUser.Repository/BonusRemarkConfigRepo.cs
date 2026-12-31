using Mc.ClientUser.Entity.Bonus;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.Mall.Enum;
using Mallcoo.BzLog.AOP;
using Mc.ClientUser.Entity.OutSourcing;
using MongoDB.Bson;
using System.Linq.Expressions;

namespace Mc.ClientUser.Repository
{
    public class BonusRemarkConfigRepo : ClientUserConsumeBase_OPLog_Repository_Mongo<BonusRemarkConfig, long>
    {
    }
}