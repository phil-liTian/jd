using MongoDB.Driver;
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
    /// 订单用户选择 预约相关数据记录
    /// </summary>
    public class OrderPrePickUpRecordRepository : ShoppingMallBaseRepository_Mongo<OrderPrePickUpRecord, long>
    {

        public List<OrderPrePickUpRecord> GetRecords(long mallId, long orderTradeId)
        {
            return GetList(x => x.MallID == mallId && x.OrderTradeID == orderTradeId && x.Status == Mallcoo.Lib.Enum.Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
        }
    }
}
