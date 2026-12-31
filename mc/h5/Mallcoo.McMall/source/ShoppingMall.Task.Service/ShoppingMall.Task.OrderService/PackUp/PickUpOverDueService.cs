using ShoppingMall.Entity;
using ShoppingMall.Repository;
using ShoppingMall.Task.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using MongoDB.Driver;
using ShoppingMall.Task.OrderService.OrderCoupon;

namespace ShoppingMall.Task.OrderService.PackUp
{
    /// <summary>
    /// 扫描自动过期的订单 并添加任务
    /// </summary>
    public class PickUpOverDueService
    {
        #region GetInstance
        private static Lazy<PickUpOverDueService> _lazy = new Lazy<PickUpOverDueService>(() => { return new PickUpOverDueService(); });
        public static PickUpOverDueService GetInstance => _lazy.Value;
        private PickUpOverDueService() { }
        #endregion

        #region 仓储

        PickUpTaskRepository pickUpTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<PickUpTaskRepository>();
        OrderDetailPickUpRepository orderDetailPickUpRep => MongoDB.Repository.RepositoryContainer.Resolve<OrderDetailPickUpRepository>();


        #endregion

        public void Job()
        {

            var info = orderDetailPickUpRep.GetInfo();
            if (info == null)
            {
                return;
            }
            try
            {
                var orderDetail = GetOrderDetail(info);

                info.PickUpStatus = info.OverDueType == Enum.PickUpOverDueType.Complete ? Enum.PickUpStatusEnum.ExpireCompleting : Enum.PickUpStatusEnum.ExpireRefounding;
                if (info.Quantity == 0)
                {
                    info.PickUpStatus = Enum.PickUpStatusEnum.NoUse;
                    orderDetailPickUpRep.UpdateOne(o => o.ID == info.ID, x => x.Set(t => t.PickUpStatus, info.PickUpStatus));
                    return;
                }
                orderDetailPickUpRep.UpdateOne(o => o.ID == info.ID, x => x.Set(t => t.PickUpStatus, info.PickUpStatus));
                pickUpTaskRep.Insert(new PickUpTask
                {
                    OrderDetailID = info.OrderDetailID,
                    MallID = orderDetail.MallID,
                    ShopID = orderDetail.ShopID,
                    OrderID = orderDetail.OrderID,
                    UID = orderDetail.UID,
                    Quantity = orderDetail.Quantity - orderDetail.BackQuantity - info.PickUpQuantity,
                    Type = info.OverDueType,
                    Timce = 0,
                    Status = info.PickUpStatus == Enum.PickUpStatusEnum.NoUse ? 0 : 1
                });

            }
            catch (Exception e)
            {
                Loger.GetInstance.LogError("PickUpOverDueService", e);
            }

        }

        public OrderDetail GetOrderDetail(OrderDetailPickUp orderDetailPickUp)
        {
            using (var context=new EFContext())
            {
                var orderDetails = context.OrderDetails.Where(o => o.OrderID == orderDetailPickUp.OrderID && o.OrderMode == Enum.OrderMode.Order);
                return orderDetails.FirstOrDefault(o => o.ID == orderDetailPickUp.OrderDetailID);
            }
        
        }


    }
}
