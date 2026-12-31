using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Repository.Mongo;

namespace Mallcoo.LiteApp.Service.Repository
{

    [DependencyIoc(typeof(WxMiniAppBehavierRepository))]
    public class WxMiniAppBehavierRepository : LiteAppBaseRepository_Mongo<WxMiniAppBehavier, long>
    {
        
    }
}
