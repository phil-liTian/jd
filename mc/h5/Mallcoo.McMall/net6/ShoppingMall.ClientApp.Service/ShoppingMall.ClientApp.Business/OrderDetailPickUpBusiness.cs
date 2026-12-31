using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
   public class OrderDetailPickUpBusiness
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

        OrderDetailPickUpRepository orderDetailPickUpRep => RepositoryContainer.Resolve<OrderDetailPickUpRepository>();

        public List<OrderDetailPickUp> GetList(IEnumerable<long> orderDetailIds) {
            return orderDetailPickUpRep.GetList(o => orderDetailIds.Contains(o.OrderDetailID));
        }
    }
}
