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


        #endregion

        public void InsertBatchByList(List<OrderDetailPickUp> orderDetailPickUps) {
            orderDetailPickUpRep.InsertBatch(orderDetailPickUps);
        }
    }
}
