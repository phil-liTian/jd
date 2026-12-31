using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.Service.Repository;
using ShoppingMall.Service.Repository.Mongo;

namespace ShoppingMallService.Business
{
    public class OrderHistoryBusiness
    {
        OrderHistoryRepository orderHistoryRep
        {
            get { return RepositoryContainer.Resolve<OrderHistoryRepository>(); }
        }

        private OrderHistory orderHistory;

        public void AddOld(long orderID, long updateID, string updateName)
        {
            if (orderHistory == null)
            {
                orderHistory = new OrderHistory();
            }
            orderHistory.Creator = updateName;
            orderHistory.CreatorID = updateID;
            using (var work = new OrderUnitOfWork())
            {
                orderHistory.OldOrder = work.OrderRep.Get(orderID);
                orderHistory.OldOrderDetailList.AddRange(work.OrderDetailRep.GetList(r => r.OrderID == orderID).ToList());
            }
        }
        public void AddNew()
        {
            if (orderHistory != null)
            {
                using (var work = new OrderUnitOfWork())
                {
                    var orderID = orderHistory.OldOrder.ID;
                    orderHistory.NewOrder = work.OrderRep.Get(orderID);
                    orderHistory.NewOrderDetailList.AddRange(work.OrderDetailRep.GetList(r => r.OrderID == orderID).ToList());
                }
                this.orderHistoryRep.Insert(orderHistory);
                orderHistory = null;
            }
            else
            {
                throw new Exception("订单历史记录不存在");
            }
        }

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

    }
}
