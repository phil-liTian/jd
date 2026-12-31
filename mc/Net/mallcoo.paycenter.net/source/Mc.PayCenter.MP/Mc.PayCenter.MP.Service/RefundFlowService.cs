using Mc.PayCenter.Entity;
using Mc.PayCenter.Repository;

namespace Mc.PayCenter.Service
{
    /// <summary>
    /// 退款交易单流水
    /// </summary>
    public class RefundFlowService
    {
        /// <summary>
        /// 退款交易单流水仓储
        /// </summary>
        private RefundFlowRepository refundFlowRep = new RefundFlowRepository();

        /// <summary>
        /// 查询列表
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="id"></param>
        /// <param name="refundOrderId">退款单号</param>
        /// <param name="channel">支付渠道</param>
        /// <param name="payTarget">应用类型</param>
        /// <param name="startRefundTime">退款开始时间</param>
        /// <param name="endRefundTime">退款结束时间</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据</param>
        /// <returns></returns>
        public Tuple<List<RefundFlow>, long> GetList_Sync(long mallID, string id, string refundOrderId, string refundTradeNo,string channel, int payTarget, DateTime? startRefundTime, DateTime? endRefundTime, int pageIndex = 1, int pageSize = 10)
        {
            List<int> channels = null;
            if (!string.IsNullOrEmpty(channel) && channel != "0")
            {
                channels = new List<int>();
                var ary = channel.Split(',');
                foreach (var c in ary)
                {
                    int chan;
                    if (int.TryParse(c, out chan))
                    {
                        channels.Add(chan);
                    }
                }
            }
            return refundFlowRep.GetList_Sync(mallID: mallID, id: id, refundTradeNo:refundTradeNo,refundOrderId: refundOrderId, channel: channels, payTarget: payTarget, startRefundTime: startRefundTime, endRefundTime: endRefundTime, pageIndex: pageIndex, pageSize: pageSize);
        }

    }
}
