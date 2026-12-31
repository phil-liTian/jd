using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 分账回退订单仓储
    /// </summary>
    public interface ISharingProfitReturnOrderRepository : IMongoRepository<SharingProfitReturnOrder, String>
    {
        /// <summary>
        /// 根据支付单号获取分账回退订单
        /// </summary>
        /// <param name="payOrderId"></param>
        /// <returns></returns>
        Task<List<SharingProfitReturnOrder>> GetOrdersByPayOrderId(string payOrderId);
        /// <summary>
        /// 根据支付中心退款单号获取分账回退单
        /// </summary>
        /// <param name="payRefundOrderId"></param>
        /// <returns></returns>
        Task<List<SharingProfitReturnOrder>> GetOrdersByPayRefundOrderId(string payRefundOrderId);
        /// <summary>
        /// 根据支付中心退款单号获取分账回退单
        /// </summary>
        /// <param name="payRefundOrderId"></param>
        /// <returns></returns>
        Task<List<SharingProfitReturnOrder>> GetOrdersByPayRefundOrderNo(string payRefundOrderNo);

        /// <summary>
        /// 设置回退单执行状态
        /// </summary>
        /// <param name="shareReturnId"></param>
        /// <returns></returns>
        Task<bool> SetReturnOrderExeStatus(string shareReturnId);

        /// <summary>
        /// 获取商户渠道回退单
        /// </summary>
        /// <param name="mchId"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        Task<List<SharingProfitReturnOrder>> GetReturnOrdersByMchIdAndChannel(long mchId, int channel);
        Task<List<SharingProfitReturnOrder>> GetSharingReturnOrdersByMchIdAndChannel(long mchId, PayChannel channel);
        
        /// <summary>
        /// 获取归属商户渠道回退单
        /// </summary>
        /// <param name="mchId"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        Task<List<SharingProfitReturnOrder>> GetReturnOrdersByBelongMchIdChannelTime(long mchId, int channel, string beginTime, string endTime);
        /// <summary>
        /// 获取商户渠道规定时间分账回退单
        /// </summary>
        /// <param name="mchId"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        Task<List<SharingProfitReturnOrder>> GetReturnOrdersByMchIdAndChannelTime(long mchId, int channel, string beginTime, string endTime);

        /// <summary>
        /// 获取数量
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        Task<long> GetTotalCount(SharingProfitReturnOrder condition);

        /// <summary>
        /// 分页获取分帐单
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        Task<List<SharingProfitReturnOrder>> GetPage(SharingProfitReturnOrder condition, int pageIndex, int pageSize);
    }
}
