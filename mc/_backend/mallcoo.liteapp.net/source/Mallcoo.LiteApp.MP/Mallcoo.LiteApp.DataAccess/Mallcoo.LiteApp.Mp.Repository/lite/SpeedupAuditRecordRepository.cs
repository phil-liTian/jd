using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Repository.Mongo;

namespace Mallcoo.LiteApp.DataAccess
{
    /// <summary>
    /// 加急审核记录
    /// </summary>
    [DependencyIoc(typeof(SpeedupAuditRecordRepository))]
    public class SpeedupAuditRecordRepository : LiteAppBaseRepository_Mongo<SpeedupAuditRecord, long>
    {
        
    }
}
