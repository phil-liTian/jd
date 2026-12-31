using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Repository;
using Mc.PayCenter.Util;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.PayCenter.Service
{
    /// <summary>
    /// 退款单
    /// </summary>
    public class RefundOrderService
    {
        /// <summary>
        /// 退款单仓储
        /// </summary>
        private RefundOrderRepository refundOrderRep = new RefundOrderRepository();
        private RefundOrderExtendRepository refundOrderExtendRepository = GlobalAppContext.ServiceProvider.GetRequiredService<RefundOrderExtendRepository>();
        private CallBackLogRepository callBackLogRepository = GlobalAppContext.ServiceProvider.GetRequiredService<CallBackLogRepository>();
        private PayOrderExtendRepository payOrderExtendRepository = GlobalAppContext.ServiceProvider.GetRequiredService<PayOrderExtendRepository>();

        #region 刷数据

        /// <summary>
        /// 获取退款失败的订单
        /// </summary>
        /// <returns></returns>
        public async Task<List<string>> GetOrderNotExistOrders()
        {
            var result = await refundOrderRep.GetOrderNotExistOrders();
            return result.Distinct().ToList();
        }

        /// <summary>
        /// 获取appid
        /// </summary>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        public async Task<string> GetAppIdFromOrder(string orderNo)
        {
            return await callBackLogRepository.GetNotifyAppId(orderNo);
        }

        /// <summary>
        /// 更新appid
        /// </summary>
        /// <param name="orderNo"></param>
        /// <param name="appId"></param>
        /// <returns></returns>
        public async Task<bool> SetAppId(string orderNo, string appId)
        {
            return await payOrderExtendRepository.SetAppId(orderNo, appId);
        }


        #endregion


        /// <summary>
        /// 查询列表
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="id">id</param>
        /// <param name="payOrderId">支付单ID</param>
        /// <param name="state">退款状态</param>
        /// <param name="channel">支付渠道</param>
        /// <param name="refundType">退款类型</param>
        /// <param name="payTarget">应用类型</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据</param>
        /// <returns></returns>
        public Tuple<List<RefundOrder>, long> GetList_Sync(long mallId, string id, string refundno, string orderno, string payOrderId, RefundState state, string channel, RefundType refundType, int? payTarget, string refundTransaction, string startCreateTime, string endCreateTime, int pageIndex = 1, int pageSize = 10)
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
                        channels.Add((int)chan);
                    }
                }
            }
            return refundOrderRep.GetList_Sync(mallId: mallId, id: id, refundno: refundno, orderno: orderno, payOrderId: payOrderId, state: state, channel: channels, refundType: refundType, payTarget: payTarget, refundTransaction: refundTransaction,startCreateTime: startCreateTime,endCreateTime:endCreateTime, pageIndex: pageIndex, pageSize: pageSize);
        }

        /// <summary>
        /// 根据ID查询
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        public RefundOrder Get_Sync(string id)
        {
            return refundOrderRep.Get_Sync(id: id);
        }

        /// <summary>
        /// 获取退款订单列表
        /// </summary>
        /// <param name="orderIds"></param>
        /// <returns></returns>
        public async Task<List<string>> GetRefundOrderList(List<string> orderIds)
        {
            return await refundOrderRep.GetRefundOrderList(orderIds);
        }

        /// <summary>
        /// 查询退款扩展表
        /// </summary>
        /// <param name="refundOrderId"></param>
        /// <returns></returns>
        public async Task<RefundOrderExtend> GetRefundOrderExtend(string refundOrderId)
        {
            return await refundOrderExtendRepository.GetAsync(l => l.RefundOrderId == refundOrderId);
        }


        /// <summary>
        /// 获取退单统计金额
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="id"></param>
        /// <param name="refundno"></param>
        /// <param name="orderno"></param>
        /// <param name="payOrderId"></param>
        /// <param name="state"></param>
        /// <param name="channel"></param>
        /// <param name="refundType"></param>
        /// <param name="payTarget"></param>
        /// <param name="refundTransaction"></param>
        /// <param name="startCreateTime"></param>
        /// <param name="endCreateTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<decimal> GetRefundOrderStatisticsAmount(long mallId, string id, string refundno, string orderno, string payOrderId, RefundState state, string channel, RefundType refundType, int? payTarget, string refundTransaction, string startCreateTime, string endCreateTime, int pageIndex = 1, int pageSize = 10)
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
                        channels.Add((int)chan);
                    }
                }
            }
            return await refundOrderRep.GetRefundOrderStatisticsAmountAsync(mallId: mallId, id: id, refundno: refundno, orderno: orderno, payOrderId: payOrderId, state: state, channel: channels, refundType: refundType, payTarget: payTarget, refundTransaction: refundTransaction, startCreateTime: startCreateTime, endCreateTime: endCreateTime);
        }

        /// <summary>
        /// 根据支付单号获取退款单列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="orderIds"></param>
        /// <returns></returns>
        public List<RefundOrder> GetListByOrderIds(List<string> orderIds)
        {
            return  refundOrderRep.GetListByOrderIds(orderIds);
        }
    }
}
