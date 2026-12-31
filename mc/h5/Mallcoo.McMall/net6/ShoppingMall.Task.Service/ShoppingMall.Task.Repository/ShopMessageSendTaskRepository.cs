using ShoppingMall.Entity.ShopMessage;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
{
    public class ShopMessageSendTaskRepository : ShoppingMallBaseRepository_Mongo<ShopMessageSendTask, long>
    {
        /// <summary>
        /// 获取任务列表
        /// </summary>
        /// <returns></returns>
        public List<ShopMessageSendTask> GetList() {
          return  base.GetList();
        }
        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="ids"></param>
        public void Delet(List<long> ids) {
            base.DeleteMany(o=> ids.Contains(o.ID));
        }
    }
}
