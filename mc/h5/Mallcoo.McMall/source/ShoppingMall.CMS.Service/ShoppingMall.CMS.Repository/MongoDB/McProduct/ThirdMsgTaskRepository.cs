using ShoppingMall.Entity.McProduct;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB.McProduct
{
    /// <summary>
    /// 商品中心 vop消息
    /// </summary>
    public class ThirdMsgTaskRepository : McProductBaseRepository_Mongo<third_msg_task, string>
    {

        public List<third_msg_task> GetList(DateTime lastTime, int limit) {
            var filter = Filter.Where(x => x.ExecuteTime > lastTime);
            var sort = Sort.Ascending(x => x.ExecuteTime);
            return GetList(filter: filter, sort: sort, limit: limit);
        }
    }
}
