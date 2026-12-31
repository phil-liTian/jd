using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity.AliPay;
using Mallcoo.BzLog;
using System.Linq.Expressions;
using MongoDB.Bson;
using Mallcoo.BzLog.AOP;
using Mallcoo.BzLog.Enum;

namespace Mc.ClientUser.Repository
{
    public class AliPayAutoIntegralAuthRepo : ClientUserBaseRepository_Mongo<AliPayAutoIntegralAuth, long>
    {
        
    }
}
