using ShoppingMall.Entity.Tiktok;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB.Tiktok
{
    /// <summary>
    /// 抖音小程序订单信息
    /// </summary>
    public class TiktokAppletOrderRepository : ShoppingMallBaseRepository_Mongo<TiktokAppletOrder, long>
    {
    }
}
