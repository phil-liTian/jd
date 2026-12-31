using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Service.Repository;
using ShoppingMall.Service.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMallService.Business
{
    public class TradeRebateBusiness
    {
        #region GetInstance

        private static Lazy<TradeRebateBusiness> _instance = new Lazy<TradeRebateBusiness>(() => new TradeRebateBusiness());
        public static TradeRebateBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region init rep

        /// <summary>
        /// 分账明细表
        /// </summary>
        private OrderDetailRebateRepository orderDetailRebateRep => MongoDB.Repository.RepositoryContainer.Resolve<OrderDetailRebateRepository>();

        /// <summary>
        /// 分账交易表
        /// </summary>
        private TradeRebateRepository tradeRebateRep => MongoDB.Repository.RepositoryContainer.Resolve<TradeRebateRepository>();

        /// <summary>
        /// 分账交易解冻任务 仓储
        /// </summary>
        private TradeRebateThawTaskRepository trThawTaskRepo => MongoDB.Repository.RepositoryContainer.Resolve<TradeRebateThawTaskRepository>();
        
        #endregion

        /// <summary>
        /// 获取交易分账明细
        /// </summary>
        /// <param name="tradeRebateNo"></param>
        /// <returns></returns>
        public List<OrderDetailRebate> GetODRebateList(string tradeRebateNo)
        {

            if (string.IsNullOrEmpty(tradeRebateNo))
            {
                return new List<OrderDetailRebate>();
            }

            return orderDetailRebateRep.GetList(x => x.TradeRebateNo == tradeRebateNo && x.RebateRecordType == RebateRecordType.Rebate);
        }

        /// <summary>
        /// 创建分账交易解冻任务
        /// </summary>
        /// <param name="order"></param >
        public void CreateTradeRebateThawTask(Order order)
        {
            if (string.IsNullOrEmpty(order.TradeRebateNo) == false)
            {
                #region 分账交易单解冻

                using (UnitOfWork work = new UnitOfWork())
                {
                    //找到该商户维度下 没有确认收货且没有全额退款的 订单
                    var unDisposeOrders = work.OrderRep.Get(x => x.TradeRebateNo == order.TradeRebateNo
                    && (x.ReceiptTime.HasValue == false && x.LogisticsStatus != LogisticsStatus.Received && x.IsAllRefund == false));

                    //如果不存在未确认收货且没有全额退款的订单，则表示所有订单都已经处理，需要解冻
                    if (unDisposeOrders == null && order.DeliverType != DeliverType.Coupon)
                    {
                        #region 创建一条解冻任务
                        TradeRebateThawTask thawTask = new TradeRebateThawTask()
                        {
                            TradeRebateNo = order.TradeRebateNo,
                            OrderTradeID = order.OrderTradeID,
                        };
                        trThawTaskRepo.Insert(thawTask);
                        #endregion
                    }
                }
                #endregion
            }
        }
    }
}
