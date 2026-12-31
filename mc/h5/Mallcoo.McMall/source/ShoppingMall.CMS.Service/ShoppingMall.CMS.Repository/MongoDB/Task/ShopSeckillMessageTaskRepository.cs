using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    /// <summary>
    /// 商户秒杀活动上线通知任务
    /// </summary>
    public class ShopSeckillMessageTaskRepository : ShoppingMallBaseRepository_Mongo<ShopSeckillMessageTask, long>
    {

    }
}
