using ShoppingMall.Entity.PointsCash;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository.PointsCash
{
    /// <summary>
    /// 积分抵现记录
    /// </summary>
    public class PointsCashUserRecordRepository : ShoppingMallBaseRepository_Mongo<PointsCashUserRecord, long>
    {
    }
}
