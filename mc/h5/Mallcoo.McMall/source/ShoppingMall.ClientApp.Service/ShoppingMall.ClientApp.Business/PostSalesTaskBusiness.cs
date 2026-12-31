using ShoppingMall.ClientApp.Repository.Mongo;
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
    public class PostSalesTaskBusiness
    {
        private PostSalesTaskBusiness() { }

        #region GetInstance

        private static Lazy<PostSalesTaskBusiness> _instance = new Lazy<PostSalesTaskBusiness>(() => new PostSalesTaskBusiness());
        public static PostSalesTaskBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        PostSalesTaskRepository PostSalesTaskRep
        {
            get { return RepositoryContainer.Resolve<PostSalesTaskRepository>(); }
        }

        /// <summary>
        /// 保存一条上传销售单任务
        /// </summary>
        /// <param name="model">上传销售单任务实体</param>
        public void Add(PostSalesTask model)
        {
            PostSalesTaskRep.Add(model);
        }
    }
}
