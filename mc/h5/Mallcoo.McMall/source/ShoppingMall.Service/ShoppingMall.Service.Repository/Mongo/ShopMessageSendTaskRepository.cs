using ShoppingMall.Entity.ShopMessage;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Repository.Mongo
{
    public class ShopMessageSendTaskRepository : ShoppingMallBaseRepository_Mongo<ShopMessageSendTask, long>
    {
        /// <summary>
        /// 添加任务记录
        /// </summary>
        /// <param name="m"></param>
        public void Add(ShopMessageSendTask m)
        {
            m.CreateTime = DateTime.Now;
            base.Insert(m);
        }
    }
}
