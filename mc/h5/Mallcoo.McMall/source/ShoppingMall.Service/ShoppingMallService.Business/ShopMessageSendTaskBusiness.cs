using ShoppingMall.Entity.ShopMessage;
using ShoppingMall.Repository;
using ShoppingMall.Service.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMallService.Business
{
    public class ShopMessageSendTaskBusiness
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

        ShopMessageSendTaskRepository shopMessageSendTaskRep
        {
            get { return RepositoryContainer.Resolve<ShopMessageSendTaskRepository>(); }
        }
        /// <summary>
        /// 添加任务记录
        /// </summary>
        /// <param name="m"></param>
        public void Add(ShopMessageSendTask m)
        {
            shopMessageSendTaskRep.Add(m);
        }
    }
}
