using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Models;
using Mc.PayCenter.Entity.Test;
using Mc.PayCenter.Enum;

namespace Mc.PayCenter.Data
{
    public interface IPaymentOrderRepository : IDapperRepository<PaymentOrder>
    {
        Task<bool> CloseOrderAsync();
        Task CloseOrderByIds(IEnumerable<string> ids);
        Task<bool> CloseOrderById(string id);
        Task<long> CountAsync(SearchPaymentOrderModel searchModel);
        Task<IEnumerable<PaymentOrder>> GetPage(SearchPaymentOrderModel model, int pageSize, int pageIndex);
        Task<IEnumerable<PaymentOrder>> GetOrdersByNo(IEnumerable<string> oids);
        Task<PaymentOrder> GetByOrderNo(string orderNo);
        Task<PaymentOrder> GetByOrderNo(string orderNo, int mainOrderFlag);
        Task<IEnumerable<PaymentOrder>> GetOrdersExceptNo(IEnumerable<string> oids,string lastId,int pageSize);
        Task<bool> Exists(string orderNo, int appid);
        Task<PaymentOrder> GetByOrderNoAndAppid(string orderNo, int appid);

        /// <summary>
        /// 根据accountId和时间查询支付订单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="accountId"></param>
        /// <returns></returns>
        Task<IEnumerable<PaymentOrder>> GetOrdersByAccountIdAndTime(long mallId, string beginTime, string endTime, string accountId);

        /// <summary>
        /// 根据渠道获取支付订单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="accountId"></param>
        /// <param name="payChannel"></param>
        /// <returns></returns>
        Task<IEnumerable<PaymentOrder>> GetOrdersByAccountIdTimeAndChannel(long mallId, string beginTime, string endTime, string accountId, int payChannel);

        /// <summary>
        /// 删除通联主订单
        /// </summary>
        /// <param name="id">支付订单id</param>
        /// <returns></returns>
        Task<bool> DeleteMainOrder(string id);
    }
}
