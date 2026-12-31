using ShoppingMall.Entity.Inventory;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
{
    /// <summary>
    /// 第三方库存上传销售单任务
    /// </summary>
    public class PostSalesTaskRepository : ShoppingMallBaseRepository_Mongo<PostSalesTask, string>
    {
        public PostSalesTaskRepository()
        {

        }
    }
}
