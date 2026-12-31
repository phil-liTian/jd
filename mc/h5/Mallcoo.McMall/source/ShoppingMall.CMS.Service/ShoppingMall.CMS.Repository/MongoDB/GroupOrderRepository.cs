using Mallcoo.Lib.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    /// <summary>
    /// 拼团订单
    /// </summary>
    public class GroupOrderRepository : ShoppingMallBaseLogRepository_Mongo<GroupOrder, long>
    {
    }
}
