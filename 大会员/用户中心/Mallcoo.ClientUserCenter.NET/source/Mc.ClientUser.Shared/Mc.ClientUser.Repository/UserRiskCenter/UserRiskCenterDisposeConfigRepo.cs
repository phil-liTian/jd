
using Mallcoo.BzLog.AOP;
using MallCoo.Framework.MongoDB;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.Bonus;
using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    public class UserRiskCenterDisposeConfigRepo : ClientUserConsumeBase_OPLog_Repository_Mongo<UserRiskCenterDisposeConfig, long>
    {
       
    }
}
