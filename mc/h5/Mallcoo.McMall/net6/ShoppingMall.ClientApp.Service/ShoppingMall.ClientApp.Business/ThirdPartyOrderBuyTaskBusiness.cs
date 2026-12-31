using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Inventory;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
    /// <summary>
    /// 订单上传销售单任务表
    /// </summary>
    public class ThirdPartyOrderBuyTaskBusiness
    {
        private ThirdPartyOrderBuyTaskBusiness() { }

        #region GetInstance

        private static Lazy<ThirdPartyOrderBuyTaskBusiness> _instance = new Lazy<ThirdPartyOrderBuyTaskBusiness>(() => new ThirdPartyOrderBuyTaskBusiness());
        public static ThirdPartyOrderBuyTaskBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        ThirdPartyOrderBuyTaskRepository ThirdPartyOrderBuyTaskRepo
        {
            get { return RepositoryContainer.Resolve<ThirdPartyOrderBuyTaskRepository>(); }
        }

        /// <summary>
        /// 保存
        /// </summary>
        /// <param name="model">上传</param>
        public void Add(ThirdPartyOrderBuyTask model)
        {
            ThirdPartyOrderBuyTaskRepo.Insert(model);
        }
    }
}
