using Mc.Tuan.Entity.Tuan;
using Mc.Tuan.Enum;

namespace Mc.Tuan.Repository.Abstract
{
    public interface IOrderExtendRepository
    {
        Task<OrderExtend> GetById(string oid);
        Task Insert(OrderExtend orderExtend);
        Task InsertOrderUpdate(OrderExtend orderExtend);
        Task<List<OrderExtend>> GetByIds(IEnumerable<string> oids);
        OrderExtend GetByIdSync(string oid);
        List<OrderExtend> GetByIdsSync(IEnumerable<string> oids);


        /// <summary>
        /// 同步设置订单分账状态
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        void UpdateOrderShareStatusSync(string orderId, TuanShareStatus status);
        /// <summary>
        /// 更新订单扩展表
        /// </summary>
        /// <param name="orderExtend"></param>
        /// <returns></returns>
        Task UpdateOrderExtend(OrderExtend orderExtend);
        /// <summary>
        /// 读取主库订单扩展表
        /// </summary>
        /// <param name="oid"></param>
        /// <returns></returns>
        Task<OrderExtend> GetByIdPrimary(string oid);
        /// <summary>
        /// 同步读取主库订单扩展表
        /// </summary>
        /// <param name="oid"></param>
        /// <returns></returns>
        OrderExtend GetByIdSyncPrimary(string oid);


        void UpdateUnFreezeInfo(OrderExtend orderExtend);


        /// <summary>
        /// 变更解冻成功信息
        /// </summary>
        /// <param name="orderExtend"></param>
        /// <returns></returns>
        Task UpdateUnFreezeSuccessInfo(OrderExtend orderExtend);
        /// <summary>
        /// 设置订单分账状态
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        Task UpdateOrderShareStatus(string orderId, TuanShareStatus status);
    }
}
