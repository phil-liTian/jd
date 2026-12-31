using System;
using Mc.PayCenter.Entity.PayAccountConfig;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IPayAccountVersionRepository:IMongoRepository<PayAccountVersion,String>
    {
    }
}
