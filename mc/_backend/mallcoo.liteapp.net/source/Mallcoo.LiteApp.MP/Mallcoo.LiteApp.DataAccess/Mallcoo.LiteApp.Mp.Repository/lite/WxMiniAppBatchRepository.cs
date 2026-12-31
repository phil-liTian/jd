using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Repository.Mongo;

namespace Mallcoo.LiteApp.DataAccess
{
    [DependencyIoc(typeof(WxMiniAppBatchRepository))]
    public class WxMiniAppBatchRepository : LiteAppBaseRepository_Mongo<WxMiniAppBatch, long>
    {

    }
}
