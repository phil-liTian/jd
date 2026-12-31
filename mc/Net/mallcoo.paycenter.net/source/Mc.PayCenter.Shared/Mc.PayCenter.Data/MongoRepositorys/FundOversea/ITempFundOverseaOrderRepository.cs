using Mc.PayCenter.Entity.FundOversea;
using Mc.PayCenter.Enum.FundOversea;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface ITempFundOverseaOrderRepository : IMongoRepository<TempFundOverseaOrder, string>
    {
        Task<TempFundOverseaOrder> UpdateTempState(string id, TempFundOverseaOrderState tempFundOverseaOrderState);
    }
}
