using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Subsidies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys.Subsidy
{
    /// <summary>
    /// 补差合并订单
    /// </summary>
    public interface ISubsidyCombineOrderRepository : IMongoRepository<SubsidyCombineOrder, String>
    {

        /// <summary>
        /// 查询补差订单信息
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        Task<SubsidyCombineOrder> FindCombineOrderById(string orderId);

        /// <summary>
        /// 查询补差订单信息
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        Task<SubsidyCombineOrder> GetNeedCombineOrderById(string orderId);

        /// <summary>
        /// 更新补差订单信息
        /// </summary>
        /// <param name="orgOrder"></param>
        /// <returns></returns>
        Task<bool> UpdateCombineOrder(SubsidyCombineOrder order, SubsidyCombineOrder orgOrder);
    }
}
