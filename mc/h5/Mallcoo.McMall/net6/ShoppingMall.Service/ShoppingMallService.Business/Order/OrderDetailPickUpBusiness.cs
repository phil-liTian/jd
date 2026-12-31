using MallCoo.Framework.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using ShoppingMall.Service.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMallService.Business
{
   public  class OrderDetailPickUpBusiness
    {
        #region GetInstance

        private static Lazy<OrderDetailPickUpBusiness> _instance = new Lazy<OrderDetailPickUpBusiness>(() => new OrderDetailPickUpBusiness());
        public static OrderDetailPickUpBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region Init Repo

        /// <summary>
        /// 订单优惠明细
        /// </summary>
        OrderDetailPickUpRepository orderDetailPickUpRep => RepositoryContainer.Resolve<OrderDetailPickUpRepository>();

        DeliveryCouponRepository deliveryCouponRep => RepositoryContainer.Resolve<DeliveryCouponRepository>();
        #endregion

        public void InsertBatchByList(List<OrderDetailPickUp> orderDetailPickUps) {
            orderDetailPickUpRep.InsertBatch(orderDetailPickUps);
        }

        public async Task<DeliveryCoupon> GetDeliveryCouponByCode(long mallId, string pickUpCode) {
            return await deliveryCouponRep.GetAsync(x => x.MallID == mallId && x.VCode == pickUpCode, sortExp: x => x.CreateTime, sortType: SortType.Descending);
        }

        public async Task<List<OrderDetailPickUp>> GetOrderDetailPickUp(long orderID) { 
            return await orderDetailPickUpRep.GetListAsync(o => o.OrderID == orderID);
        }

        public async Task<DeliveryCoupon> GetDeliveryCouponByOrderNo(long mallID, string orderNo)
        {
            return await deliveryCouponRep.GetAsync(r => r.OrderNo == orderNo, sortExp: x => x.CreateTime, sortType: SortType.Descending);
        }
    }
}
