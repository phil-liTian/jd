using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IPayOrderExtendRepository : IMongoRepository<PayOrderExtend, String>
    {
        /// <summary>
        /// 小程序支付，支付订单扩展表中填入appid
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="appid"></param>
        /// <returns></returns>
        Task FillInAppId(string orderId, string appid);

        Task FillInFlowId(string orderId, string flowId);

        /// <summary>
        /// 通过combineorderId，更新相关订单数据信息
        /// </summary>
        /// <param name="combineOrderId"></param>
        /// <param name="orderExtend"></param>
        /// <returns></returns>
        Task UpdateMsg(string combineOrderId, PayOrderExtend orderExtend);

        /// <summary>
        /// 查询当前合并订单内所有的orderExtend,注意这边一定要加索引
        /// </summary>
        /// <param name="combineOrderId"></param>
        /// <returns></returns>
        Task<List<PayOrderExtend>> GetOrderExtendByCombineOrderId(string combineOrderId);


        /// <summary>
        /// 根据订单ID列表获取订单扩展列表
        /// </summary>
        /// <param name="oids"></param>
        /// <returns></returns>
        Task<List<PayOrderExtend>> GetByIds(IEnumerable<string> oids);

        /// <summary>
        /// 计算可回退补差金额
        /// </summary>
        /// <param name="payOrderId"></param>
        /// <param name="subsidyReturnAmount"></param>
        /// <returns></returns>
        Task<bool> ReduceSubsidyAmount(string payOrderId, decimal subsidyReturnAmount);

        /// <summary>
        /// 回滚占用的补差回退金额
        /// </summary>
        /// <param name="payOrderId"></param>
        /// <param name="subsidyReturnAmount"></param>
        /// <returns></returns>
        Task<bool> RollbackSubsidyAmount(string payOrderId, long subsidyReturnAmount);

        /// <summary>
        /// 将订单修改为可以进行完结补差订单
        /// </summary>
        /// <param name="payOrderId"></param>
        /// <returns></returns>
        Task CanFinishSharing(string payOrderId);
        /// <summary>
        /// 可以进行分账
        /// </summary>
        /// <param name="payOrderId"></param>
        /// <returns></returns>
        Task CanBeginSharing(string payOrderId);

        /// <summary>
        /// 可以进行批量分账
        /// </summary>
        /// <param name="payOrderId"></param>
        /// <returns></returns>
        Task CanBeginBatchSharing(List<string> payOrderIds);

        /// <summary>
        /// 根据订单号查询订单扩展表，读取主库
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        Task<PayOrderExtend> GetOrderExtendByOrderId(string orderId);

        /// <summary>
        /// 填充GoodsTag
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="extend"></param>
        /// <returns></returns>
        Task FillInGoodsTagExtend(string orderId, GoodsTagExtend extend);


        /// <summary>
        /// 变更GoodsTag使用状态
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        Task UpdateGoodsTagUsedStatus(string orderId, UsedFavourStatus status);


        /// <summary>
        /// 将订单修改为全部资金解冻
        /// </summary>
        /// <param name="payOrderId"></param>
        /// <returns></returns>
        Task AllSharingUnfreeze(string payOrderId);

        /// <summary>
        /// 将订单修改为补差解冻
        /// </summary>
        /// <param name="payOrderId"></param>
        /// <returns></returns>
        Task SubsidyUnfreeze(string payOrderId);

        /// <summary>
        /// 将订单修改为收款分账解冻
        /// </summary>
        /// <param name="payOrderId"></param>
        /// <returns></returns>
        Task ShopPaymentUnfreeze(string payOrderId, PayOrderExtend payOrderExtend);

        /// <summary>
        /// 将订单修改为抽佣分账解冻
        /// </summary>
        /// <param name="payOrderId"></param>
        /// <returns></returns>
        Task CommissionUnfreeze(string payOrderId, PayOrderExtend payOrderExtend);

        Task<PayOrderExtend> DeleteAllInShringExtend(string payOrderId);
    }
}
