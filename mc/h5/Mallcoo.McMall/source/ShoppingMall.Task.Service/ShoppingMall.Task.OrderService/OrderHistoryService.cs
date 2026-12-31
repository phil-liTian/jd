using Mc.MPUserIdentity.ContractModel;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.Task.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService
{
    public class OrderHistoryService
    {

        #region GetInstance
        private static Lazy<OrderHistoryService> _instance = new Lazy<OrderHistoryService>(() => new OrderHistoryService());
        public static OrderHistoryService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        public OrderHistoryService()
        {

        }

        OrderHistoryRepository orderHistoryRep
        {
            get { return RepositoryContainer.Resolve<OrderHistoryRepository>(); }
        }

        private OrderHistory orderHistory;

        /// <summary>
        /// 新增一条订单历史，不包含oldOrder,newOlder信息
        /// </summary>
        /// <param name="orderID"></param>
        /// <param name="uid"></param>
        /// <param name="uName"></param>
        /// <param name="logContent"></param>
        /// <param name="orderOperateType"></param>
        public void AddOneOrderHistory(long orderID, long uid, string uName, string logContent, OrderOperateType orderOperateType)
        {
            OrderHistory orderHistory = new OrderHistory();
            orderHistory.Creator = uName;
            orderHistory.CreatorID = uid;
            orderHistory.OrderID = orderID;
            orderHistory.OrderLogContent = logContent;
            orderHistory.OrderOperateType = orderOperateType;

            orderHistoryRep.Insert(orderHistory);
        }


        public void AddOld(long orderID, CMSUserSModel user)
        {
            if (orderHistory == null)
            {
                orderHistory = new OrderHistory();
            }
            orderHistory.Creator = user.Name;
            orderHistory.CreatorID = user.ID;
            using (var work = new UnitOfWork())
            {
                orderHistory.OldOrder = work.OrderRep.Get(orderID);
                orderHistory.OldOrderDetailList.AddRange(work.OrderDetailRep.GetList(r => r.OrderID == orderID).ToList());
            }
        }
        public void AddOld(long orderID)
        {
            if (orderHistory == null)
            {
                orderHistory = new OrderHistory();
                orderHistory.Creator = "Task系统";
            }
            using (EFContext context = new EFContext())
            {
                orderHistory.OldOrder = context.Orders.AsNoTracking().Where(r => r.ID == orderID).FirstOrDefault();
                orderHistory.OldOrderDetailList.AddRange(context.OrderDetails.AsNoTracking().Where(r => r.OrderID == orderID).ToList());
            }
        }

        public void AddNew()
        {
            if (orderHistory != null)
            {
                using (EFContext context = new EFContext())
                {
                    var orderID = orderHistory.OldOrder.ID;
                    orderHistory.NewOrder = context.Orders.AsNoTracking().Where(r => r.ID == orderID).FirstOrDefault();
                    orderHistory.NewOrderDetailList.AddRange(context.OrderDetails.AsNoTracking().Where(r => r.OrderID == orderID).ToList());
                    this.orderHistoryRep.Insert(orderHistory);
                    orderHistory = null;
                }
            }
            else
            {
                throw new Exception("订单历史记录不存在");
            }
        }
    }
}
