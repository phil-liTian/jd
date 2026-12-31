using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.CustomDeclare;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository.Mongo.CustomDeclare
{
    /// <summary>
    /// 报关单仓储
    /// </summary>
    [DependencyIoc(typeof(ICustomDeclareOrderFlowRepository))]
    public class CustomDeclareOrderFlowRepository : PayCenterBaseRepository<CustomDeclareOrderFlow, string>, ICustomDeclareOrderFlowRepository
    {

    }
}
