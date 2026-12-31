using Mc.PayCenter.Entity;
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
    /// 补差订单
    /// </summary>
    public interface ISubsidyOrderRepository : IMongoRepository<SubsidyOrder, String>
    {
        /// <summary>
        /// 更新补差订单信息
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        Task UpdateById(SubsidyOrder order);

        /// <summary>
        /// 更新补差订单信息
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        Task InsertOrUpdate(SubsidyOrder order);

        /// <summary>
        /// 通过支付单订单号获取补差订单
        /// </summary>
        /// <returns></returns>
        Task<SubsidyOrder> GetSubsidyOrderByPayOrderId(string payOrderId);

        /// <summary>
        /// 查询补差订单数据
        /// </summary>
        /// <param name="mchId"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        Task<List<SubsidyOrder>> GetSubsidyOrdersByMchIdAndChannel(long mchId, PayChannel channel);

        /// <summary>
        /// 查询补差订单数据
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        Task<long> GetTotalCount(SubsidyOrder condition, int status, string startCreateTime, string endCreateTime);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        Task<List<SubsidyOrder>> GetPage(SubsidyOrder condition, int pageIndex, int pageSize, int status, string startCreateTime, string endCreateTime);

        /// <summary>
        /// 通过订单Id，获取补差订单表
        /// </summary>
        /// <param name="orderIds"></param>
        /// <returns></returns>
        Task<List<SubsidyOrder>> GetSubsidyOrders(List<string> orderIds);
        /// <summary>
        /// 获取完成补差的订单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="accountId"></param>
        /// <returns></returns>
        Task<List<SubsidyOrder>> GetCompleteSubsidyOrders(long mallId, string beginTime, string endTime, long accountId);
        /// <summary>
        /// 分頁获取补差的订单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="accountId"></param>
        /// <returns></returns>
        Task<List<SubsidyOrder>> GetPageByCombineOrderId(int pageIndex, int pageSize, string combineOrderId);
        Task<List<SubsidyOrder>> GetPageListByCombineOrderId(int pageIndex, int pageSize, string combineOrderId);
        /// <summary>
        /// 批量更新补差的订单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="accountId"></param>
        /// <returns></returns>
        Task BatchUpdatSubsidyingOrder(SubsidyCombineOrder subsidyCombineOrder);
        /// <summary>
        /// 批量更新补差的订单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="accountId"></param>
        /// <returns></returns>
        Task BatchUpdatSubsidFinshOrder(SubsidyCombineOrder subsidyCombineOrder);

        /// <summary>
        /// 获取订单id
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="accountId"></param>
        /// <returns></returns>
        Task<List<string>> GetPayOrderIdByCombineSubsidyId(string combineSubsidyId);

        /// <summary>
        /// 获取订单id
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="accountId"></param>
        /// <returns></returns>
        Task<List<string>> GetPayOrderIdByCombineId(string combineId);

        /// <summary>
        /// 退回补差的订单
        /// </summary>
        /// <param name="payOrderId"></param>
        /// <param name="locked"></param>
        /// <returns></returns>
        Task SubsidyReturnOrder(string payOrderId, long returnSubsidyAmount);


        /// <summary>
        /// 查询补差订单数据 数量
        /// </summary>
        /// <param name="mchId"></param>
        /// <param name="channel"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        Task<long> GetCountByMchIdAndChannel(long mchId, PayChannel channel, string beginTime, string endTime);

        /// <summary>
        /// 获取补差订单数据
        /// </summary>
        /// <param name="mchId"></param>
        /// <param name="channel"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        Task<List<SubsidyOrder>> GetByMchIdAndChannel(long mchId, PayChannel channel, string beginTime, string endTime);
    }
}
