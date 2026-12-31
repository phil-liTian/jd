using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.Entity.ShopMessage;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
   public  class ShopMessageSendTaskBusiness
    {
        #region GetInstance

        private static Lazy<ShopMessageSendTaskBusiness> _instance = new Lazy<ShopMessageSendTaskBusiness>(() => new ShopMessageSendTaskBusiness());
        public static ShopMessageSendTaskBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        ShopMessageSendTaskRepository ShopMessageSendTaskRep
        {
            get { return RepositoryContainer.Resolve<ShopMessageSendTaskRepository>(); }
        }

        /// <summary>
        /// 商户的短信提醒配置表
        /// </summary>
        ShopMessageConfigRepository shopMessageConfigRep
        {
            get
            {
                return RepositoryContainer.Resolve<ShopMessageConfigRepository>();
            }
        }

        /// <summary>
        /// 添加任务记录
        /// </summary>
        /// <param name="m"></param>
        public void Add(ShopMessageSendTask m) {
            ShopMessageSendTaskRep.Add(m);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopId"></param>
        public ShopMessageConfig GetShopMessageConfig(long mallId,long shopId)
        {
           return shopMessageConfigRep.GetInfoByShopId(mallId, shopId);
        }
    }
}
