using Mc.PayCenter.Entity.CustomDeclare;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface ICustomDeclareOrderFlowRepository : IMongoRepository<CustomDeclareOrderFlow, string>
    {

    }
}
