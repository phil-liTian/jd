using Mc.PayCenter.Entity.FundOversea;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.FundOversea;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 资金出境单仓储
    /// </summary>
    public interface IFundOverseaPayOrderRepository : IMongoRepository<FundOverseaPayOrder, string>
    {
        /// <summary>
        /// 根据ids获取资金出境单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="ids"></param>
        /// <returns></returns>
        Task<List<FundOverseaPayOrder>> GetListByIds(long mallId, List<string> ids);


        /// <summary>
        /// 根据业务订单号查询出境单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        Task<FundOverseaPayOrder> GetByOrderNo(long mallId, string orderNo);

        /// <summary>
        /// 根据支付单号列表获取资金出境单列表
        /// </summary>
        /// <param name="payOrderIds"></param>
        /// <returns></returns>
        Task<List<FundOverseaPayOrder>> GetOrdersByPayOrderIds(List<string> payOrderIds);
        /// <summary>
        /// 根据支付单号查询出境单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="payOrderId"></param>
        /// <returns></returns>
        Task<List<FundOverseaPayOrder>> GetByPayOrderId(long mallId, string payOrderId);

        /// <summary>
        /// 填充完结分账状态
        /// </summary>
        /// <param name="fundOverseaOrder"></param>
        /// <returns></returns>
        Task FillFinishSharingStatus(FundOverseaPayOrder fundOverseaOrder);


        /// <summary>
        /// 判断是否存在订单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="payOrderId"></param>
        /// <returns></returns>
        Task<bool> ExistsOrder(long mallId, string payOrderId);
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mchId"></param>
        /// <param name="channel"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="statusList"></param>
        /// <returns></returns>
        Task<List<FundOverseaPayOrder>> GetOrdersByMchIdAndPayTime(long mallId, long mchId, int channel, string beginTime, string endTime,
        List<FundOverseaOrderState> statusList = null);
        /// <summary>
        /// 更新出境单状态
        /// </summary>
        /// <returns></returns>
        Task<bool> UpdateFundOverseaOrderStatus(FundOverseaPayOrder fundOverseaOrder, string fundOverseaRecordId);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="mchId"></param>
        /// <param name="channel"></param>
        /// <param name="refundPeriod"></param>
        /// <returns></returns>
        Task<List<FundOverseaPayOrder>> GetOutboundOrdersByMchId(long mallId, long mchId, int channel, int refundPeriod);

        /// <summary>
        /// 获取数量
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        Task<long> GetTotalCount(FundOverseaPayOrder condition, QueryFundOverSeaStatus QueryStatus);
        /// <summary>
        /// 分页获取
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        Task<List<FundOverseaPayOrder>> GetPage(FundOverseaPayOrder condition, QueryFundOverSeaStatus QueryStatus, int pageIndex, int pageSize);


        /// <summary>
        /// 判断是否存在
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="orderId"></param>
        /// <returns></returns>
        Task<bool> ExistsByFundOverseaOrderNo(long mallId, string fundOverseaOrderNo);

        /// <summary>
        /// 根据业务资金出境单号获取
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="fundOverseaOrderNo"></param>
        /// <returns></returns>
        Task<FundOverseaPayOrder> GetByFundOverseaOrderNo(long mallId, string fundOverseaOrderNo);
    }
}
