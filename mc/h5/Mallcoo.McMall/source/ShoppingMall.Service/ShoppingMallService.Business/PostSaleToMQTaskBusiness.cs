using ShoppingMall.Repository;
using ShoppingMall.Service.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMallService.Business
{
    public class PostSaleToMQTaskBusiness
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
        public void AddTask(long orderID)
        {
            PostSaleToMQTaskRep.AddTask(orderID);
        }
    }
}
