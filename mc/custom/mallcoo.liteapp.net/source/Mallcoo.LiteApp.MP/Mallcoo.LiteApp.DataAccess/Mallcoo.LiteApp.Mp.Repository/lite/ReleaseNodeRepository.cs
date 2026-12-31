using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Repository.Mongo;

namespace Mallcoo.LiteApp.DataAccess
{
    /// <summary>
    /// 发布
    /// </summary>
    [DependencyIoc(typeof(ReleaseNodeRepository))]
    public class ReleaseNodeRepository : LiteAppBaseRepository_Mongo<ReleaseNode, long>
    {

    }
}
