using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo
{
    /// <summary>
    /// 订单用户选择 预约相关数据记录
    /// </summary>
    public class OrderPrePickUpRecordRepository : ShoppingMallBaseRepository_Mongo<OrderPrePickUpRecord, long>
    {
    }
}
