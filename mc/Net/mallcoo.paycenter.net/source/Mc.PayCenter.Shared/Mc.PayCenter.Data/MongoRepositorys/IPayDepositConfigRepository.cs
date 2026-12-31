using Mc.PayCenter.Entity.PayAccountConfig;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
   public interface IPayDepositConfigRepository : IMongoRepository<PayDepositConfig, long>
    {

    }
}
