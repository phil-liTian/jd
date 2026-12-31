using MongoDB.Driver.Builders;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
    /// <summary>
    /// 订单自提相关信息
    /// </summary>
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

        #region 仓储

        RegionRepository regionRep => RepositoryContainer.Resolve<RegionRepository>();

        #endregion

        
    }
}
