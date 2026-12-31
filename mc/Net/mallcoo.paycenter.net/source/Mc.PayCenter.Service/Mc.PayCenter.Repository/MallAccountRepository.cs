using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.App;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(IMallAccountRepository))]
    public class MallAccountRepository: PayCenterBaseRepository<MallAccount,long>,IMallAccountRepository
    {
    }
}
