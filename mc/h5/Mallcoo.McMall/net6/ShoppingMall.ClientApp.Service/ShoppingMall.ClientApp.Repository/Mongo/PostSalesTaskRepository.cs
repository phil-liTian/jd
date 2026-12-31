using ShoppingMall.Entity.Inventory;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo
{
    /// <summary>
    /// 上传销售单任务表
    /// </summary>
    public class PostSalesTaskRepository : ShoppingMallBaseRepository_Mongo<PostSalesTask, string>
    {
        /// <summary>
        /// 保存一条上传销售单任务
        /// </summary>
        /// <param name="model">上传销售单任务实体</param>
        public void Add(PostSalesTask model)
        {
            base.Insert(model);
        }
    }
}
