using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Repository.Mongo;

namespace Mallcoo.LiteApp.Service.Repository
{

    [DependencyIoc(typeof(WxMiniAppLogInfoRepository))]
    public class WxMiniAppLogInfoRepository : LiteAppBaseRepository_Mongo<WxMiniAppLogInfo, long>
    {
    }
}
