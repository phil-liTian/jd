using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Repository.Mongo;

namespace Mallcoo.LiteApp.Job.Repository
{


    [DependencyIoc(typeof(HistoryRepository))]
    /// <summary>
    /// 操作历史
    /// </summary>
    public class HistoryRepository : LiteAppBaseRepository_Mongo<History, long>
    {
    }
}
