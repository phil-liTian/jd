using ShoppingMall.Entity.PointsCash;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo.PointsCash
{
    /// <summary>
    /// 积分抵现活动配置
    /// </summary>
    public class PointsCashConfigRepository : ShoppingMallBaseRepository_Mongo<PointsCashConfig, long>
    {
    }
}
