using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Models;

namespace Mc.PayCenter.Data
{
    public interface ICombineOrderRepository : IDapperRepository<CombinePaymentOrder>
    {
        Task<bool> Exists(string orderNo, int appid);
        Task<CombinePaymentOrder> GetByOrderNoAndAppid(string orderNo, int appid);
        Task<CombinePaymentOrder> GetByOrderNo(string orderNo);

        Task<long> CountAsync(SearchCombineOrderModel entity);
        /// <summary>
        /// 分页查询
        /// </summary>
        /// <param name="model"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        Task<IEnumerable<CombinePaymentOrder>> GetPage(SearchCombineOrderModel model, int pageSize, int pageIndex);

        /// <summary>
        /// 通过业务订单号查询订单数据
        /// </summary>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        Task<CombinePaymentOrder> GetCombineOrderByOrderNo(string orderNo);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="oids"></param>
        /// <returns></returns>
        Task<IEnumerable<CombinePaymentOrder>> GetByOrderIds(IEnumerable<string> oids);
    }
}
