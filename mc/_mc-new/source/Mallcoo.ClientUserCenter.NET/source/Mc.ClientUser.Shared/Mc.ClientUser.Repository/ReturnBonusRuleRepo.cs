
using Mallcoo.BzLog.AOP;
using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.Bonus;
using MongoDB.Bson;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;


namespace Mc.ClientUser.Repository
{
    public class ReturnBonusRuleRepo : ClientUserConsumeBase_OPLog_Repository_Mongo<ReturnBonusRule, long>
    {
        [BzLogAdviceAsync(BzType = 9, ConnName = "MongoDB_UserCenter_Consume", DBName = "SP_UserCenter", EntityName = "Mc.ClientUser.Entity.Bonus.ReturnBonusRule")]
        public override async Task UpdateAsync(Expression<Func<ReturnBonusRule, bool>> filterExp, ReturnBonusRule entity, BsonDocument entityold)
        {
            await base.UpdateAsync(filterExp, entity, entityold);
        }
    }
}
