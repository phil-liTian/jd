using Mallcoo.BzLog.AOP;
using Mc.ClientUser.Entity;
using MongoDB.Bson;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    public class MemberPrivilegePageRepository : ClientUserBase_OPLog_Repository_Mongo<MemberPrivilegeStyle, long>
    {
        [BzLogAdviceAsync(BzType = 9, ConnName = "MongoDB_UserCenter", DBName = "SP_UserCenter", EntityName = "Mc.ClientUser.Entity.MemberPrivilegePage")]
        public override async Task UpdateAsync(Expression<Func<MemberPrivilegeStyle, bool>> filterExp, MemberPrivilegeStyle entity, BsonDocument entityold)
        {
            await base.UpdateAsync(filterExp, entity, entityold);
        }
    }
}
