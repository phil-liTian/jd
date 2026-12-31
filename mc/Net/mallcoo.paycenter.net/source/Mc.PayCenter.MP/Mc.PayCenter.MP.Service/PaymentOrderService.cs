using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Repository;

namespace Mc.PayCenter.Service
{
    public class PaymentOrderService
    {
        private PaymentOrderRepository paymentRep = new PaymentOrderRepository();
        private CombineOrderRepository combineOrderRep = new CombineOrderRepository();
        private PayOrderExtendRepository orderExtendRep = new PayOrderExtendRepository();

        #region 刷数据

        /// <summary>
        /// 添加新字段NeedFreeze，这个数据需要和NeedShare保持一致
        /// </summary>
        /// <param name="payOrderId"></param>
        /// <returns></returns>
        public async Task Modify__FreezeOrder(string payOrderId)
        {
            var payOrderExtend = await orderExtendRep.GetAsync(payOrderId);
            if (payOrderExtend.SharingExtend != null)
            {
                payOrderExtend.SharingExtend.NeedFreeze = payOrderExtend.SharingExtend.NeedShare;
                await orderExtendRep.UpdateOneAsync(l => l.ID == payOrderExtend.ID, payOrderExtend);
            }
        }

        public async Task<List<string>> Modify__GetAllPaymentOrders(DateTime dateTime1, DateTime dateTime2)
        {
            return await paymentRep.Modify__GetList_Sync(dateTime1, dateTime2);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="payOrderId"></param>
        /// <returns></returns>
        public async Task Modify__PaymentOrder(string payOrderId)
        {
            var paymentOrder = await paymentRep.GetAsync(l => l.Id == payOrderId);
            var payOrderExtend = await orderExtendRep.GetAsync(payOrderId);
            var mchId = string.Empty;
            var accountId = string.Empty;
            if (string.IsNullOrEmpty(paymentOrder.AccountId) || !paymentOrder.AccountId.StartsWith("ISV"))
            {
                if (payOrderExtend.MchId > 0)
                {
                    mchId = payOrderExtend.MchId.ToString();
                }
                else
                {
                    mchId = payOrderExtend.SharingExtend == null ? "" : payOrderExtend.SharingExtend?.MchId.ToString();
                }
                if (!string.IsNullOrEmpty(mchId))
                {
                    accountId = "ISV_" + paymentOrder.MallId + "_" + mchId;
                }
                paymentOrder.AccountId = accountId;
                await paymentRep.UpdateAsync(paymentOrder);
            }
            bool isChangeOrderExtend = false;
            if (payOrderExtend.SharingExtend == null)
            {
                payOrderExtend.SharingExtend = new SharingExtend()
                {
                    CanFinishSharing = payOrderExtend.CanFinishSharing,
                    MchId = payOrderExtend.MchId,
                    MchNo = payOrderExtend.MchNo,
                    NeedShare = payOrderExtend.NeedShare,
                    ShopId = payOrderExtend.ShopId,
                    ShopName = payOrderExtend.ShopName
                };
                isChangeOrderExtend = true;
            }

            if (payOrderExtend.SubsidyExtend == null)
            {
                payOrderExtend.SubsidyExtend = new SubsidyExtend()
                {
                    NeedSubsidy = false,
                    SubsidyAmount = 0,
                    SubsidyBusiness = SubsidyBusiness.None,
                    SubsidyDataStatus = SubsidyDataStatus.DataComplete,
                    SubsidyDescription = "",
                    SubsidyPlatform = SubsidyPlatform.WechatFundPool,
                    SubsidyReturnableAmonut = 0
                };
                isChangeOrderExtend = true;
            }
            if (isChangeOrderExtend)
            {
                await orderExtendRep.UpdateOneAsync(l => l.ID == payOrderExtend.ID, payOrderExtend);
            }
        }

        #endregion


        #region 查询
        /// <summary>
        /// 查询支付单列表
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="id">支付key</param>
        /// <param name="payState">支付状态</param>
        /// <param name="payChannel">支付渠道</param>
        /// <param name="payTarget">应用类型</param>
        /// <param name="startPaymentTime">支付开始时间</param>
        /// <param name="endPaymentTime">支付结束时间</param>
        /// <returns></returns>
        public Tuple<List<PaymentOrder>, long> GetList_Sync(long mallID, string id, string combineOrderId, string orderno, string transactionid, PayState payState, IEnumerable<PayChannel> payChannels, int payTarget, DateTime? startPaymentTime, DateTime? endPaymentTime, DateTime? startPaymentTime2, DateTime? endPaymentTime2, string accountId,string payeeAccount, int pageIndex = 1, int pageSize = 10)
        {
            return paymentRep.GetList_Sync(mallID: mallID, id: id, combineOrderId: combineOrderId, orderno: orderno, transactionid: transactionid, payState: payState, payChannel: payChannels, payTarget: payTarget, startPaymentTime: startPaymentTime, endPaymentTime: endPaymentTime, startPaymentTime2: startPaymentTime2, endPaymentTime2: endPaymentTime2, accountId: accountId, payeeAccount: payeeAccount, pageIndex: pageIndex, pageSize: pageSize);
        }

        /// <summary>
        /// 根据ID查询
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public PaymentOrder Get_Sync(string id)
        {
            return paymentRep.Get_Sync(x => x.Id == id);
        }


        /// <summary>
        /// 获取多个订单扩展表
        /// </summary>
        /// <param name="orderIds"></param>
        /// <returns></returns>
        public async Task<List<PayOrderExtend>> GetOrderExtenList_Async(List<string> orderIds)
        {

            return await orderExtendRep.GetOrderExtendByOrderIds(orderIds);
        }

        #endregion


        #region  支付合单

        /// <summary>
        /// 支付合单列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="id"></param>
        /// <param name="combineOrderNo"></param>
        /// <param name="payState"></param>
        /// <param name="payChannel"></param>
        /// <param name="payTarget"></param>
        /// <param name="startPaymentTime"></param>
        /// <param name="endPaymentTime"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public Tuple<List<CombinePaymentOrder>, long> GetCombineOrderList_Sync(long mallID, string id, string combineOrderNo, PayState payState, string payChannel, int payTarget, DateTime? startCreateTime, DateTime? endCreateTime, int pageIndex = 1, int pageSize = 10)
        {
            List<int> channels = null;
            if (!string.IsNullOrEmpty(payChannel) && payChannel != "0")
            {
                channels = new List<int>();
                var ary = payChannel.Split(',');
                foreach (var c in ary)
                {
                    int chan;
                    if (int.TryParse(c, out chan))
                    {
                        channels.Add(chan);
                    }
                }
            }
            return combineOrderRep.GetList_Sync(mallID: mallID, id: id, combineOrderNo: combineOrderNo, payState: payState, payChannel: channels, payTarget: payTarget, startCreateTime: startCreateTime, endCreateTime: endCreateTime, pageIndex: pageIndex, pageSize: pageSize);
        }


        #endregion


        #region 订单统计

        /// <summary>
        /// 获取支付订单统计金额
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="id"></param>
        /// <param name="combineOrderId"></param>
        /// <param name="orderno"></param>
        /// <param name="transactionid"></param>
        /// <param name="payState"></param>
        /// <param name="payChannel"></param>
        /// <param name="payTarget"></param>
        /// <param name="startPaymentTime"></param>
        /// <param name="endPaymentTime"></param>
        /// <param name="startPaymentTime2"></param>
        /// <param name="endPaymentTime2"></param>
        /// <param name="accountId"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<decimal> GetOrderStatisticsAmountAsync(long mallID, string id, string combineOrderId, string orderno, string transactionid, PayState payState, List<int> payChannels, int payTarget, DateTime? startPaymentTime, DateTime? endPaymentTime, DateTime? startPaymentTime2, DateTime? endPaymentTime2,string accountId, string payeeAccount)
        {
            try
            {
                return await paymentRep.GetOrderStatisticsAmountAsync(mallID: mallID, id: id, combineOrderId: combineOrderId, orderno: orderno, transactionid: transactionid, payState: payState, payChannel: payChannels, payTarget: payTarget, startPaymentTime: startPaymentTime, endPaymentTime: endPaymentTime, startPaymentTime2: startPaymentTime2, endPaymentTime2: endPaymentTime2, accountId: accountId, payeeAccount: payeeAccount);
            }
            catch
            {
                return 0;
            }
        }
        #endregion



        #region 刷数据方法

        /// <summary>
        /// 获取多个订单表
        /// </summary>
        /// <param name="orderIds"></param>
        /// <returns></returns>
        public async Task<List<PaymentQueryModel>> GetOrderListByOrderIds(List<string> orderIds)
        {
            return await paymentRep.GetOrdersByOrderIds(orderIds);
        }

        #endregion



        /// <summary>
        /// 根据Ids获取支付中心订单列表
        /// </summary>
        /// <param name="orderIds"></param>
        /// <returns></returns>
        public List<PaymentOrder> GetListByOrderIds(List<string> orderIds)
        {
            return  paymentRep.GetListByOrderIds(orderIds);
        }
    }
}
