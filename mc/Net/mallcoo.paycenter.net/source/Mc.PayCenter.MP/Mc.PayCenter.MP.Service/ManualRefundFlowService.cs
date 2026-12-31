using Mc.PayCenter.Entity;
using Mc.PayCenter.Repository;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Service
{
    /// <summary>
    /// 手动退款流水
    /// </summary>
    [DependencyIoc(typeof(ManualRefundFlowService))]
    public class ManualRefundFlowService
    {
        static ManualRefundService _instance;
        /// <summary>
        /// 手动退款流水仓储
        /// </summary>
        static ManualRefundFlowRepository _refundFlowRepository = ManualRefundFlowRepository.Instance;


        #region 手动退款流水

        /// <summary>
        /// 查询列表
        /// </summary>
        /// <param name="id">退款单号</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="payTarget">应用ID</param>
        /// <param name="orderNo">支付单号</param>
        /// <param name="refundSeller">退款账号</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据多少</param>
        /// <returns>手动退款单流水列表</returns>
        public async Task<Tuple<List<ManualRefundFlow>, long>> GetList_Async(string id, long mallID, int? payTarget, string orderNo, string refundSeller, string transactionId, int pageIndex = 1, int pageSize = 10)
        {
            return await _refundFlowRepository.GetList_Async(id: id, mallID: mallID, payTarget: payTarget, orderNo: orderNo, refundSeller: refundSeller,transactionId:transactionId, pageIndex: pageIndex, pageSize: pageSize);
        }

        #endregion

    }
}
