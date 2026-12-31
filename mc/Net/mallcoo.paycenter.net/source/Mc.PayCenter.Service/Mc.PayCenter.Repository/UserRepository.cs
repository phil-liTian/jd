using Mc.Mall.GeneralEntity;
using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(IUserRepository))]
    public class UserRepository: SpUserBaseRepository<User,long>,IUserRepository
    {
    }
}
