using MongoDB.Driver;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.Flush
{
    /// <summary>
    /// 订单优惠明细刷数据 
    /// </summary>
    public class OrderPromotionDetailBusiness
    {
        #region GetInstance
        private static Lazy<OrderPromotionDetailBusiness> _lazy = new Lazy<OrderPromotionDetailBusiness>(() => { return new OrderPromotionDetailBusiness(); });
        public static OrderPromotionDetailBusiness GetInstance
        {
            get { return _lazy.Value; }
        }
        private OrderPromotionDetailBusiness() { }
        #endregion

        #region 仓储

        OrderPromotionDetailRepository orderPromotionDetailRep => RepositoryContainer.Resolve<OrderPromotionDetailRepository>();


        #endregion

        private int pageSize = 1000;

        public void Run(int pageIndex = 1)
        {
            int count = Flush(pageIndex);
            if (count == pageSize) {
                Flush(pageIndex + 1);
            }
        }

        public int Flush(int pageIndex = 1)
        {
            var list = orderPromotionDetailRep.GetAllList(pageIndex, pageSize);
            Console.WriteLine($"-------------当前获取{list.Count}条数据----------------");
            var orderIds = list.Where(x => x.Type == Enum.OrderPromotionDetailType.Order).Select(x => x.OrderID).ToList();
            var returnOrderIds = list.Where(x => x.Type == Enum.OrderPromotionDetailType.OrderBack).Select(x => x.ReturnOrderID).ToList();
            List<Order> orders = new List<Order>();
            List<ReturnOrder> returnOrders = new List<ReturnOrder>();
            using (UnitOfWork work = new UnitOfWork())
            {
                orders = work.OrderRep.GetList(x => orderIds.Contains(x.ID),readPreference: EntityFramework.Repository.ReadPreference.Secondary).ToList();
                returnOrders = work.ReturnOrderRep.GetList(x => returnOrderIds.Contains(x.ID), readPreference: EntityFramework.Repository.ReadPreference.Secondary).ToList();
            }
            foreach (var item in list)
            {
                if (item.Type == Enum.OrderPromotionDetailType.Order)
                {
                    UpdateOrderPrmotion(item, orders);
                }
                else if (item.Type == Enum.OrderPromotionDetailType.OrderBack)
                {
                    UpdateReturnOrderPrmotion(item, returnOrders);
                }
            }
            return list.Count;
        }

        private void UpdateOrderPrmotion(OrderPromotionDetail item, List<Order> orders)
        {
            Order order = orders.FirstOrDefault(x => x.ID == item.OrderID);
            if (order == null) { Console.WriteLine($"当前处理Id:{item.ID},未找到订单数据");  return; }
            if (order.PayTime.HasValue)
            {
                orderPromotionDetailRep.UpdateOne(x => x.ID == item.ID, x => x.Set(t => t.MallID, order.MallID).Set(t => t.ShopID, order.ShopID).Set(t => t.OrderTime, order.PayTime.Value));
            }
            else if(item.MallID==0 || item.ShopID==0)
            {
                orderPromotionDetailRep.UpdateOne(x => x.ID == item.ID, x => x.Set(t => t.MallID, order.MallID).Set(t => t.ShopID, order.ShopID));
            }
            Console.WriteLine($"已处理Id:{item.ID}");
        }

        private void UpdateReturnOrderPrmotion(OrderPromotionDetail item, List<ReturnOrder> returnOrders)
        {
            ReturnOrder returnOrder = returnOrders.FirstOrDefault(x => x.ID == item.ReturnOrderID);
            if (returnOrder == null) { Console.WriteLine($"当前处理Id:{item.ID},未找到退单订单数据"); return; }
            if (returnOrder.ReturnOrderStatus == Enum.ReturnOrderStatus.Returned ||returnOrder.ReturnedTime.HasValue) {
                var returnTime = returnOrder.ReturnedTime.HasValue ? returnOrder.ReturnedTime.Value : returnOrder.UpdateTime;
                orderPromotionDetailRep.UpdateOne(x => x.ID == item.ID, x => x.Set(t => t.MallID, returnOrder.MallID).Set(t => t.ShopID, returnOrder.ShopID).Set(t => t.OrderTime, returnTime));
            }
            else if(item.MallID == 0 || item.ShopID == 0 ||item.OrderID==0)
            {
                orderPromotionDetailRep.UpdateOne(x => x.ID == item.ID, x => x.Set(t => t.MallID, returnOrder.MallID).Set(t => t.ShopID, returnOrder.ShopID).Set(t=>t.OrderID,returnOrder.OrderID));
            }
            Console.WriteLine($"已处理Id:{item.ID}");
        }


        /// <summary>
        /// 更新优惠类型
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="promoition"></param>
        public void UpdateOrderPromotion(long orderId, decimal promoition) {
            var orderPromotionDetail = orderPromotionDetailRep.Get(x => x.OrderID == orderId);
            var item= orderPromotionDetail.PromotionItems.FirstOrDefault();
            item.SubPromotionPrice = item.PromotionPrice = promoition;
            orderPromotionDetailRep.UpdateOne(x=>x.ID==orderPromotionDetail.ID,x=>x.Set(t=>t.PromotionItems, orderPromotionDetail.PromotionItems));
        }
    }
}
