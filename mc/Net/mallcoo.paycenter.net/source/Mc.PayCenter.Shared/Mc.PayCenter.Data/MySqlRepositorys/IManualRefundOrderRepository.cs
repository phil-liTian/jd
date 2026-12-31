
using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Models;

namespace Mc.PayCenter.Data.MySqlRepositorys
{
    public interface IManualRefundOrderRepository:IDapperRepository<ManualRefundOrder>
    {
        Task<IEnumerable<ManualRefundOrder>> GetOrderByIds(IEnumerable<string> ids );

        /// <summary>
        /// 查询退款单的数量
        /// </summary>
        /// <param name="searchModel"></param>
        /// <returns></returns>
        Task<long> CountAsync(ManualRefundOrder searchModel);

        /// <summary>
        /// 导出查询退款单的数量
        /// </summary>
        /// <param name="searchModel"></param>
        /// <returns></returns>
        Task<long> ExportCountAsync(SearchManualRefundOrderModel searchModel);
        /// <summary>
        /// 导出查询数据
        /// </summary>
        /// <param name="model"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        Task<IEnumerable<ManualRefundOrder>> ExportGetPage(SearchManualRefundOrderModel model, int pageSize, int pageIndex);


    }
}
