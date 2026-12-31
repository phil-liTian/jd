using Mc.ClientUser.BaseRepository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Entity.OutSourcing;
using Mallcoo.BzLog.AOP;
using System.Linq.Expressions;
using MongoDB.Bson;

namespace Mc.ClientUser.Repository
{
    public class ReceiptVerifyRuleConfigRepo : ClientUserBase_OPLog_Repository_Mongo<ReceiptVerifyRuleConfig, long>
    {
        [BzLogAdviceAsync(BzType = 9, ConnName = "MongoDB_UserCenter", DBName = "SP_UserCenter", EntityName = "Mc.ClientUser.Entity.OutSourcing.ReceiptVerifyRuleConfig")]
        public override async Task UpdateAsync(Expression<Func<ReceiptVerifyRuleConfig, bool>> filterExp, ReceiptVerifyRuleConfig entity, BsonDocument entityold)
        {
            await base.UpdateAsync(filterExp, entity, entityold);
        }
    }
    
}
