
using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Models;

namespace Mc.PayCenter.Data.MySqlRepositorys
{
    public interface IRefundFlowRepository:IDapperRepository<RefundFlow>
    {
        Task<long> CountAsync(SearchRefundFlowModel model);
        Task<IEnumerable<RefundFlow>> GetPage(SearchRefundFlowModel model, int pageSize, int pageIndex);
    }
}
