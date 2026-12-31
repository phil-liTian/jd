using System;
using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(IPayAccountVersionRepository))]
    public class PayAccountVersionRepository:PayCenterBaseRepository<PayAccountVersion,String>,IPayAccountVersionRepository
    {
    }
}
