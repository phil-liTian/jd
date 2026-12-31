using Mc.PayCenter.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data
{
    /// <summary>
    /// 完结订单显示
    /// </summary>
    public interface IFinishSharingOrderRepository : IMongoRepository<FinishSharingOrder, string>
    {
        /// <summary>
        /// 完结分账相关功能
        /// </summary>
        /// <param name="sharingOrder"></param>
        /// <returns></returns>
        Task Add(FinishSharingOrder sharingOrder);

        /// <summary>
        /// 更新完结订单相关数据
        /// </summary>
        /// <param name="iD"></param>
        /// <param name="sharingOrder"></param>
        /// <returns></returns>
        Task FillSharingNo(string iD, FinishSharingOrder sharingOrder);

        /// <summary>
        /// 更新完结分账的相关状态
        /// </summary>
        /// <param name="sharingOrder"></param>
        /// <returns></returns>
        Task FillSharingStatus(FinishSharingOrder sharingOrder);

        /// <summary>
        /// 获取完结订单状态
        /// </summary>
        /// <param name="payOrderIds"></param>
        /// <returns></returns>
        Task<List<FinishSharingOrder>> GetFinishSharingOrders(List<string> payOrderIds);
        /// <summary>
        /// 根据支付中心订单号获取完结分账单
        /// </summary>
        /// <param name="payOrderId"></param>
        /// <returns></returns>
        Task<FinishSharingOrder> GetOrderByPayOrderId(string payOrderId);
    }
}
