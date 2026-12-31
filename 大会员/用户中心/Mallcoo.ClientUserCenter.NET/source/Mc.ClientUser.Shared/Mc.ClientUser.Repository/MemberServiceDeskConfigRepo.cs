using System;
using System.Threading.Tasks;
using System.Linq.Expressions;
using MongoDB.Bson;
using Mallcoo.BzLog.AOP;
using Mallcoo.BzLog.Enum;
using Mc.ClientUser.Entity.MemberServiceDesk;

namespace Mc.ClientUser.Repository
{
    public class MemberServiceDeskConfigRepo : ClientUserBase_OPLog_Repository_Mongo<MemberServiceDeskConfig, long>
    {
        [BzLogAdviceAsync(BzType = 9, ConnName = "MongoDB_UserCenter", DBName = "SP_UserCenter", EntityName = "Mc.ClientUser.Entity.MemberServiceDesk.MemberServiceDeskConfig", IDFieldType = IDFieldType.Long)]
        public override async Task UpdateAsync(Expression<Func<MemberServiceDeskConfig, bool>> filterExp, MemberServiceDeskConfig entity, BsonDocument entityold)
        {
            await base.UpdateAsync(filterExp, entity, entityold);
        }
    }
    
}
