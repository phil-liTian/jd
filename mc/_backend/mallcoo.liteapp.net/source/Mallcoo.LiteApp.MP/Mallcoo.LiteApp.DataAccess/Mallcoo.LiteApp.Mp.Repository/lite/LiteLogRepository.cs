using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Repository.Mongo;

namespace Mallcoo.LiteApp.DataAccess.lite
{
    [DependencyIoc(typeof(LiteLogRepository))]
    public class LiteLogRepository : LiteAppBaseRepository_Mongo<LiteLog, long>
    {

    }
}
