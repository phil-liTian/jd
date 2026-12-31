using System;
using Mc.PayCenter.Entity.App;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IAccountVersionRepository:IMongoRepository<AccountVersion,String>
    {
    }
}
