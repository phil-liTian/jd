using Mallcoo.Lib.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.General.Respository;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.Task;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.OrderCoupon
{
    /// <summary>
    /// 券订单 资金解冻任务
    /// </summary>
    public class CouponOrderThawTaskService
    {

        #region GetInstance
        private static Lazy<CouponOrderThawTaskService> _lazy = new Lazy<CouponOrderThawTaskService>(() => { return new CouponOrderThawTaskService(); });
        public static CouponOrderThawTaskService GetInstance => _lazy.Value;
        private CouponOrderThawTaskService() { }
        #endregion

        #region 仓储
        /// <summary>
        /// 券解冻任务
        /// </summary>
        private static CouponOrderThawTaskRepository couponOrderThawTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<CouponOrderThawTaskRepository>();

        /// <summary>
        /// 券订单明细 仓储
        /// </summary>
        private static CouponOrderDetailRepository couponOrderDetailRep => MongoDB.Repository.RepositoryContainer.Resolve<CouponOrderDetailRepository>();

        private static TradeRebateThawTaskRepository trThawTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<TradeRebateThawTaskRepository>();

        private static OrderExpandRepository orderExpandRep => MongoDB.Repository.RepositoryContainer.Resolve<OrderExpandRepository>();

        /// <summary>
        /// 券订单明细 仓储
        /// </summary>
        private static CouponOrderDetailRepository CouponOrderDetailRep => MongoDB.Repository.RepositoryContainer.Resolve<CouponOrderDetailRepository>();

        #endregion

        /// <summary>
        /// 券订单解冻任务
        /// </summary>
        public void Job()
        {
            var now = DateTime.Now;
            var startTime = now.AddDays(-5);
            var item = couponOrderThawTaskRep.Get(x => x.Status == Mallcoo.Lib.Enum.Status.Normal && x.ExecuteCount < 3 && x.ExecuteTime < now && x.ExecuteTime > startTime, sortExp: x => x.ExecuteTime, sortType: MongoDB.Repository.SortType.Ascending);
            if (item == null) { return; }
            using (UnitOfWork work = new UnitOfWork())
            {
                var order = work.OrderRep.Get(x => x.MallID == item.MallID && x.ID == item.OrderID);
                var shopID = order?.ShopID ?? 0;
                var orderTradeId = order?.OrderTradeID ?? 0;
                if (orderTradeId == 0)
                {
                    UpdateTask(item.ID, Status.Deleted, "未找到订单数据");
                    return;
                }
                if (order.DeliverType != Enum.DeliverType.Coupon)
                {
                    UpdateTask(item.ID, Status.Deleted, "非卡券订单");
                    return;
                }

                var queryList = work.OrderDetailRep.GetList(x => x.OrderTradeID == orderTradeId&&x.ShopID== shopID && x.OrderMode == Enum.OrderMode.Order && !x.IsAllRefund).Select(x => new { x.ID, x.OrderID }).ToList();
                var orderIds = queryList.Select(x => x.OrderID).Distinct().ToList();
                var count = couponOrderThawTaskRep.Count(x => x.ExecuteTime > now && orderIds.Contains(x.OrderID) && x.ExecuteCount < 3 && x.OrderID != item.OrderID && x.Status == Status.Normal);
                //按照最后的记录来
                if (count > 0)
                {
                    UpdateTask(item.ID, Status.Deleted, "同比交易单存在不能解冻的订单");
                    return;
                }
                var orderExpands = orderExpandRep.GetList(x => orderIds.Contains(x.OrderID) && x.ShopID == shopID && x.OrderID != item.OrderID);
                // 判断本订单 如果是交易后就解冻直接添加解冻任务，
                // 如果是核销解冻则 需要判断当前订单是否有其它的券商品没有核销
                if (item.ThawType == Enum.ThawTypeEnum.OrderComplete)
                {
                    var unSendCount = CouponOrderDetailRep.Count(x => orderIds.Contains(x.OrderID) && x.ShopID == shopID && (x.CODetailStatus == Enum.CODetailStatus.None|| x.CODetailStatus == Enum.CODetailStatus.SendFail));
                    if (unSendCount > 0) {
                        UpdateTask(item.ID, Status.Deleted, "还有未发券");
                        return;
                    }
                    var orderExpandCouponVerify = orderExpands.Where(x => x.ThawType == Enum.ThawTypeEnum.CouponVerify).ToList();
                    if (orderExpandCouponVerify.Count() == 0)
                    {
                        InsertThawTask(order);
                        UpdateTask(item.ID, Status.Deleted, "添加解冻任务");
                        return;
                    }
                    bool hadThaw = AllOrderTrade(item, orderIds);
                    if (!hadThaw)
                    {
                        UpdateTask(item.ID, Status.Deleted, "同比交易单存在不能解冻的订单");
                        return;
                    }
                    InsertThawTask(order);
                    UpdateTask(item.ID, Status.Deleted, "添加解冻任务");
                    return;
                }

                var orderExpandOrderComplete = orderExpands.Where(x => x.ThawType == Enum.ThawTypeEnum.OrderComplete).ToList();
                if (orderExpandOrderComplete.Count == 0)
                {
                    bool IsThaw = AllOrderTrade(item, orderIds);
                    if (!IsThaw)
                    {
                        UpdateTask(item.ID, Status.Deleted, "同比交易单存在不能解冻的订单");
                        return;
                    }
                    InsertThawTask(order);
                    UpdateTask(item.ID, Status.Deleted, "添加解冻任务");
                    return;
                }

                //添加解冻任务
                UpdateTask(item.ID, Status.Deleted, "添加解冻任务");
                InsertThawTask(order);
            }


        }

        /// <summary>
        /// 判断整笔交易单
        /// </summary>
        /// <param name="item"></param>
        /// <param name="orderIds"></param>
        /// <returns></returns>
        private bool AllOrderTrade(Entity.Task.CouponOrderThawTask item, List<long> orderIds)
        {
            var orderExpands = orderExpandRep.GetList(x => orderIds.Contains(x.OrderID) && x.ThawType == Enum.ThawTypeEnum.CouponVerify);
            var couponDetails = couponOrderDetailRep.GetList(x => orderIds.Contains(x.OrderID) && x.MallID == item.MallID);
            var query = (from a in couponDetails
                         group a by new { a.OrderDetailID, a.CVRID } into gp
                         select new
                         {
                             OrderDetailID = gp.Key.OrderDetailID,
                             ExistUsed = gp.All(x => x.CODetailStatus == Enum.CODetailStatus.Used || x.CODetailStatus == Enum.CODetailStatus.Expire || x.CODetailStatus == Enum.CODetailStatus.Returned),
                             Count = gp.Count(x => x.CODetailStatus == Enum.CODetailStatus.Used || x.CODetailStatus == Enum.CODetailStatus.Expire || x.CODetailStatus == Enum.CODetailStatus.Returned)
                         }).ToList();
            var query1 = (from a in query
                          group a by a.OrderDetailID into gp
                          select new
                          {
                              OrderDetailID = gp.Key,
                              Count = gp.OrderByDescending(x => x.Count).FirstOrDefault().Count,
                              ExistUsed = gp.OrderByDescending(x => x.Count).FirstOrDefault().ExistUsed
                          }).ToList();

            if (query1.Any(x => !x.ExistUsed)) { return false; }
            return true;
        }

        /// <summary>
        /// 添加解冻任务
        /// </summary>
        /// <param name="order"></param>
        private void InsertThawTask(Order order)
        {
            TradeRebateThawTask thawTask = new TradeRebateThawTask()
            {
                TradeRebateNo = order.TradeRebateNo,
                OrderTradeID = order.OrderTradeID,
            };
            trThawTaskRep.Insert(thawTask);
        }

        public void UpdateTask(long taskId, Status status, string msg)
        {
            couponOrderThawTaskRep.UpdateOne(x => x.ID == taskId, x => x.Set(t => t.Status, status)
            .Set(t => t.Msg, msg).Inc(t => t.ExecuteCount, 1).Set(t => t.UpdateTime, DateTime.Now));
        }

        /// <summary>
        /// 添加任务
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="orderID"></param>
        public void InsertTask(long mallID, long orderID, OrderExpand orderExpand)
        {
            var executeTime = orderExpand.ThawType == Enum.ThawTypeEnum.OrderComplete ? DateTime.Now.AddDays(orderExpand.ThawDelayDays) : DateTime.Now.AddMinutes(5);
            couponOrderThawTaskRep.InsertTask(mallID, orderID, executeTime, orderExpand.ThawType);
        }
    }
}
