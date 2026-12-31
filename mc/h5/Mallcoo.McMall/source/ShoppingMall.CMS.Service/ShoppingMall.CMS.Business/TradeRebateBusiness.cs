//using CMS.Auth.ServiceModel;
using Mall.Entity;
using Mallcoo.Lib.Enum;
using Mc.MPUserIdentity.ContractModel;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.General;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using Mc.Mall.Service.ContractModel;
using System.Linq.Expressions;

namespace ShoppingMall.CMS.Business
{
    /// <summary>
    /// 交易分账
    /// </summary>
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


        #region 仓储初始化

        /// <summary>
        /// 交易分账明细仓储
        /// </summary>
        OrderDetailRebateRepository OrderDetailRebateRep
        {
            get { return RepositoryContainer.Resolve<OrderDetailRebateRepository>(); }
        }

        /// <summary>
        /// 分账交易解冻任务表
        /// </summary>
        TradeRebateThawTaskRepository trThawTaskRepo
        {
            get { return RepositoryContainer.Resolve<TradeRebateThawTaskRepository>(); }
        }

        #endregion

        private TradeRebateBusiness()
        { }

        /// <summary>
        /// 获取订单维度分佣明细
        /// </summary>
        /// <param name="orderID"></param>
        /// <returns></returns>
        public Result<OrderRebateDomain> GetOrderRebateInfo(long orderID)
        {
            Result<OrderRebateDomain> res = new Result<OrderRebateDomain>();
            
            try
            {
                OrderRebateDomain orD = new OrderRebateDomain() {
                    RebateDetailList = new List<RebateDetail>()
                };
                using (UnitOfWork work = new UnitOfWork())
                {
                    var orderDetalList = work.OrderDetailRep.GetList(orderID).ToList();
                    var orderDetailIDs = orderDetalList.Select(x => x.ID).Distinct().ToList();

                    var orderDetailRebateList = OrderDetailRebateRep.GetList(x => orderDetailIDs.Contains(x.OrderDetailID) && x.RebateRecordType == RebateRecordType.Rebate);

                    var oDRDicByAccountID = orderDetailRebateList.GroupBy(x => x.SubMchId);

                    foreach (var item in oDRDicByAccountID)
                    {
                        RebateDetail RebateDetail = new RebateDetail()
                        {
                            AccountID = item.Key.ToString(),
                            AccountName = item.FirstOrDefault().SubMchName,
                            AccountAmount = item.Sum(x => x.Amount)
                        };
                        orD.RebateDetailList.Add(RebateDetail);
                    }
                    
                }

                res.Data = orD;
            }
            catch (Exception ex)
            {
                res.SetException(ex);
            }

            return res;
         }

        /// <summary>
        /// 创建分账交易解冻任务
        /// </summary>
        /// <param name="order"></param>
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
                    if (unDisposeOrders == null)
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
