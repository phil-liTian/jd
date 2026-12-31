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
    public class AliPayCRMConfigRepo : ClientUserBase_OPLog_Repository_Mongo<AliPayCRMConfig, long>
    {
        [BzLogAdviceAsync(BzType = 9, ConnName = "MongoDB_UserCenter", DBName = "SP_UserCenter", EntityName = "Mc.ClientUser.Entity.AliPay.AliPayCRMConfig", IDFieldType = IDFieldType.Long)]
        public override async Task UpdateAsync(Expression<Func<AliPayCRMConfig, bool>> filterExp, AliPayCRMConfig entity, BsonDocument entityold)
        {
            await base.UpdateAsync(filterExp, entity, entityold);
        }
    }
    
}
