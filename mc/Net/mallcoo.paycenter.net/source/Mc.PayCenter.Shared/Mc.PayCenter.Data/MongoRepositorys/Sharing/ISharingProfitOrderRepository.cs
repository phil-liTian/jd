using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Sharing;
using Mc.PayCenter.Entity.Subsidies;
using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 分账单仓储
    /// </summary>
    public interface ISharingProfitOrderRepository : IMongoRepository<SharingProfitOrder, String>
    {
        /// <summary>
        /// 根据支付中心订单号获取分账订单
        /// </summary>
        /// <param name="payOrderId"></param>
        /// <returns></returns>
        Task<List<SharingProfitOrder>> GetOrdersByPayOrderId(string payOrderId);
        /// <summary>
        /// 计算可回退分账金额
        /// </summary>
        /// <param name="payOrderId"></param>
        /// <param name="subsidyReturnAmount"></param>
        /// <returns></returns>
        Task<bool> ReduceRefundableAmonut(string shareOrderId, long shareReturnAmount);


        /// <summary>
        /// 回滚可回退分账金额
        /// </summary>
        /// <param name="shareOrderId"></param>
        /// <param name="shareReturnAmount"></param>
        /// <returns></returns>
        Task<bool> RollbackRefundableAmonut(string shareOrderId, long shareReturnAmount);

        /// <summary>
        /// 获取商户渠道分账单
        /// </summary>
        /// <param name="mchId"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        Task<List<SharingProfitOrder>> GetOrdersByMchIdAndChannel(long mchId, int channel);
        Task<List<SharingProfitOrder>> GetSharingOrdersByMchIdAndChannel(long mchId, PayChannel channel);

        /// <summary>
        /// 获取商户渠道规定时间分账单
        /// </summary>
        /// <param name="mchId"></param>
        /// <param name="channel"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        Task<List<SharingProfitOrder>> GetOrdersByMchIdChannelTime(long mchId, int channel, string beginTime, string endTime);

        /// <summary>
        /// 获取归属商户的订单
        /// </summary>
        /// <param name="belongMchId"></param>
        /// <param name="channel"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        Task<List<SharingProfitOrder>> GetOrdersByBelongMchIdChannelAndTime(long belongMchId, int channel, string beginTime, string endTime);

        /// <summary>
        /// 获取分帐单数量
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        Task<long> GetTotalCount(SharingProfitOrder condition);
        /// <summary>
        /// 分页获取分账单
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        Task<List<SharingProfitOrder>> GetPage(SharingProfitOrder condition, int pageIndex, int pageSize);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mchId"></param>
        /// <param name="channel"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="refundPeriod"></param>
        /// <returns></returns>
        Task<List<SharingProfitOrder>> GetOrdersByMchIdAndPayTime(long mchId, int channel, string beginTime, string endTime, List<InvoiceStatus> statusList = null);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="payOrderIds"></param>
        /// <param name="mchId"></param>
        /// <param name="channel"></param>
        /// <param name="profitStatus"></param>
        /// <returns></returns>
        Task<List<SharingProfitOrder>> GetOrdersByPayOrderIds(List<string> payOrderIds, long mchId, int channel, SharingProfitStatus profitStatus);


        /// <summary>
        /// 查询手续费账单
        /// </summary>
        /// <param name="mchId"></param>
        /// <param name="channel"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="refundPeriod"></param>
        /// <param name="statusList"></param>
        /// <returns></returns>
        Task<List<SharingProfitOrder>> GetOrdersByMchIdAndPayTimeV2(long mchId, int channel, string beginTime,
            string endTime, int refundPeriod, int pageSize, int pageIndex, QueryInvoiceStatus status = QueryInvoiceStatus.None);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mchId"></param>
        /// <param name="channel"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="refundPeriod"></param>
        /// <param name="statusList"></param>
        /// <returns></returns>
        Task<long> GetCountAsyncV2(long mchId, int channel, string beginTime,
        string endTime, int refundPeriod, QueryInvoiceStatus status = QueryInvoiceStatus.None);

        /// <summary>
        /// 根据订单号获取分帐单
        /// </summary>
        /// <param name="payOrderIds"></param>
        /// <returns></returns>
        Task<List<SharingProfitOrder>> GetOrdersByPayOrderIds(List<string> payOrderIds);

        /// <summary>
        /// 分頁获取分账的订单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="accountId"></param>
        /// <returns></returns>
        Task<List<SharingProfitOrder>> GetPageByCombineOrderId(int pageIndex, int pageSize, string combineOrderId, ProfitShareType ShareType);
        Task<List<SharingProfitOrder>> GetPageListByCombineOrderId(int pageIndex, int pageSize, string combineOrderId, ProfitShareType ShareType);

        /// <summary>
        /// 批量更新分账的订单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="accountId"></param>
        /// <returns></returns>
        Task BatchUpdatSharingOrder(SharingCombineProfitOrder sharingProfitOrder);
        /// <summary>
        /// 批量更新分账的订单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="accountId"></param>
        /// <returns></returns>
        Task BatchUpdatSharingFinshOrder(SharingCombineProfitOrder sharingProfitOrder);
        /// <summary>
        /// 查询分账的订单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="accountId"></param>
        /// <returns></returns>
        Task<List<SharingProfitOrder>> GetByPayOrderIdAndType(string payOrderId, ProfitShareType ShareType);
        /// <summary>
        /// 查询分账的订单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="accountId"></param>
        /// <returns></returns>
        Task<List<string>> GetPayOrderIdByCombineSharingId(string combineCombineId);
        /// <summary>
        /// 查询分账的订单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="accountId"></param>
        /// <returns></returns>
        Task<List<string>> GetPayOrderIdByCombineId(string combineId);

        /// <summary>
        /// 锁定分账的订单
        /// </summary>
        /// <param name="payOrderId"></param>
        /// <param name="locked"></param>
        /// <returns></returns>
        Task LockSharingOrder(string payOrderId, bool locked);


        /// <summary>
        /// 获取商户渠道规定时间分账单数量
        /// </summary>
        /// <param name="mchId"></param>
        /// <param name="channel"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        Task<long> GetCountByMchIdChannelTime(long mchId, PayChannel sharingChannel, string beginTime, string endTime);

        /// <summary>
        /// 获取分账单
        /// </summary>
        /// <param name="mchId"></param>
        /// <param name="sharingChannel"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        Task<List<SharingProfitOrder>> GetByMchIdChannelTime(long mchId, PayChannel sharingChannel, string beginTime, string endTime);
    }
}
