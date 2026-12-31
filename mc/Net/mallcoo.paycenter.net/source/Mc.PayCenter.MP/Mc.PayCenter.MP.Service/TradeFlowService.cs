using Mc.PayCenter.Entity;
using Mc.PayCenter.Repository;

namespace Mc.PayCenter.Service
{
    /// <summary>
    /// 支付成功交易流水
    /// </summary>
    public class TradeFlowService
    {
        /// <summary>
        /// 支付成功交易流水仓储
        /// </summary>
        private TradeFlowRepository tradeFlowRep = new TradeFlowRepository();
        PayChannelService _channelService=new PayChannelService();

        /// <summary>
        /// 根据条件查询
        /// </summary>
        /// <param name="mallid">商场ID</param>
        /// <param name="id">id</param>
        /// <param name="payOrderId">支付单ID</param>
        /// <param name="channel">支付渠道</param>
        /// <param name="transactionId">应用类型</param>
        /// <param name="startTradeTime">交易开始时间</param>
        /// <param name="payTarget">交易结束时间</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据</param>
        /// <returns></returns>
        public Tuple<List<TradeFlow>, long> GetList_Sync(long mallid, string id, string payOrderId, string channel, string transactionId, int? payTarget, DateTime? startTradeTime, DateTime? endTradeTime, int pageIndex = 1, int pageSize = 10)
        {
            List<int> channels = null;
            if (!string.IsNullOrEmpty(channel)&&channel!="0")
            {
                channels=new List<int>();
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
            return tradeFlowRep.GetList_Sync(mallid: mallid, id: id, payOrderId: payOrderId, channel: channels,transactionId:transactionId, payTarget: payTarget, startTradeTime: startTradeTime, endTradeTime: endTradeTime, pageIndex: pageIndex, pageSize: pageSize);
        }

    }
}
