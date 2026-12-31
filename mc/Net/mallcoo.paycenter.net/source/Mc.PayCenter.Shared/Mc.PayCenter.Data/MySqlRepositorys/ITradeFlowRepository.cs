using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Models;

namespace Mc.PayCenter.Data.MySqlRepositorys
{
    public interface ITradeFlowRepository:IDapperRepository<TradeFlow>
    {
        Task<long> CountAsync(SearchTradeFlowModel model);
        Task<IEnumerable<TradeFlow>> GetPage(SearchTradeFlowModel model, int pageSize, int pageIndex);
    }
}
