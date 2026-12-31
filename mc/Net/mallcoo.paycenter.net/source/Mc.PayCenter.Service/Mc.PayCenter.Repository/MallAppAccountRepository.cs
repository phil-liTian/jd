using System;
using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.App;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(IMallAppAccountRepository))]
    public class MallAppAccountRepository: PayCenterBaseRepository<MallAppAccount,String>,IMallAppAccountRepository
    {
    }
}
