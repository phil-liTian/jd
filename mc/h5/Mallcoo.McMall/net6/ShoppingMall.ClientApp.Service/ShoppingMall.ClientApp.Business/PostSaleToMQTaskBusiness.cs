using ShoppingMall.ClientApp.Repository;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
   public  class PostSaleToMQTaskBusiness
    {
        #region GetInstance

        private static Lazy<PostSaleToMQTaskBusiness> _instance = new Lazy<PostSaleToMQTaskBusiness>(() => new PostSaleToMQTaskBusiness());
        public static PostSaleToMQTaskBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        PostSaleToMQTaskRepository PostSaleToMQTaskRep
        {
            get { return RepositoryContainer.Resolve<PostSaleToMQTaskRepository>(); }
        }

        /// <summary>
        /// 添加任务记录
        /// </summary>
        /// <param name="m"></param>
        public void AddTask(long orderID) {
            PostSaleToMQTaskRep.AddTask(orderID);
        }

    }
}
