using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MySqlRepositorys
{
    public interface IManualRefundFlowRepository:IDapperRepository<ManualRefundFlow>
    {
        Task<long> CountAsync(SearchManualRefundFlowModel searchModel);
        Task<IEnumerable<ManualRefundFlow>> GetPage(SearchManualRefundFlowModel model, int pageSize, int pageIndex);
    }
}
