using Mallcoo.Lib.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Entity.Custom.ERP;
using ShoppingMall.Enum.Custom;
using ShoppingMall.General.Custom;
using ShoppingMall.Repository;
using ShoppingMall.Task.Repository.Custom;
using ShoppingMall.Task.Repository.Custom.ERP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.Custom
{
    /// <summary>
    /// 续费单15分钟后未支付自动取消
    /// </summary>
    public class RenewOrderUnPayTaskService
    {
        #region GetInstance
        private static Lazy<RenewOrderUnPayTaskService> _instance = new Lazy<RenewOrderUnPayTaskService>(() => new RenewOrderUnPayTaskService());
        public static RenewOrderUnPayTaskService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion
        #region 仓储
        /// <summary>
        /// 订单数据统计任务
        /// </summary>
        private RenewOrderRepository renewOrderRep => RepositoryContainer.Resolve<RenewOrderRepository>();
        private WineCellarRepository wineCellarRep => RepositoryContainer.Resolve<WineCellarRepository>();

        /// <summary>
        /// 移库单
        /// </summary>
        CustomOrderTransferRepository customOrderTransferRep => RepositoryContainer.Resolve<CustomOrderTransferRepository>();

        /// <summary>
        /// 移库单明细
        /// </summary>
        CustomOrderTransferDetailRepository customOrderTransferDetailRep => RepositoryContainer.Resolve<CustomOrderTransferDetailRepository>();

        /// <summary>
        /// 订单商品明细
        /// </summary>
        CustomOrderSkuRepository customOrderSkuRep => RepositoryContainer.Resolve<CustomOrderSkuRepository>();
        #endregion


        public void Job()
        {
            var nowTime = DateTime.Now.AddMinutes(-15).AddSeconds(10);
            var renewOrders = renewOrderRep.GetRenews(nowTime, 5);
            if (renewOrders.Count == 0) { return; }

            foreach (var order in renewOrders)
            {
                CancelRenewOrder(order, 0, "定时任务");
                if (order.OrderType == RenewOrderType.Renew || order.OrderType == RenewOrderType.Order) { continue; }

                UpdateCellarQuantity(order.CellarID, order.NewCellarID, order.Quantity, 0, "定时任务", CellarStatus.Depositing);
                CustomOrderTransferService.GetInstance.RollBack(order.ID, 0, "定时任务");
            }
        }




        /// <summary>
        /// 更新订单状态
        /// </summary>
        /// <param name="order"></param>
        /// <param name="uid"></param>
        /// <param name="uName"></param>
        private void CancelRenewOrder(Entity.Custom.RenewOrder order, long uid, string uName)
        {
            renewOrderRep.UpdateOne(x => x.ID == order.ID, x => x.Set(t => t.ReOrderStatus, ReOrderStatus.Canceled)
                 .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, uName).Set(t => t.UpdatorID, uid));
        }

        /// <summary>
        /// 更新酒窖数量
        /// </summary>
        /// <param name="wineCellarID"></param>
        /// <param name="newCellarID"></param>
        /// <param name="quantity"></param>
        /// <param name="uid"></param>
        /// <param name="uName"></param>
        /// <param name="cellarStatus"></param>
        private void UpdateCellarQuantity(long wineCellarID, long newCellarID, int quantity, long uid, string uName, CellarStatus cellarStatus = CellarStatus.Transfer)
        {
            wineCellarRep.UpdateOne(x => x.ID == wineCellarID, x => x.Inc(t => t.Quantity, quantity)
            .Set(t => t.CellarStatus, cellarStatus)
            .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, uName).Set(t => t.UpdatorID, uid));

            wineCellarRep.UpdateOne(x => x.ID == newCellarID, x => x
            .Set(t => t.Status, Mallcoo.Lib.Enum.Status.Deleted)
            .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, uName).Set(t => t.UpdatorID, uid));
        }
    }

}
