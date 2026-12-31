using Mc.Mall.Enum;
using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;

namespace ShoppingMall.Task.Repository
{
    /// <summary>
    /// 订单用户选择 预约相关数据记录
    /// </summary>
    public class OrderPrePickUpRecordRepository : ShoppingMallBaseRepository_Mongo<OrderPrePickUpRecord, long>
    {

        public List<OrderPrePickUpRecord> GetRecords(long mallId, long orderTradeId)
        {
            return GetList(x => x.MallID == mallId && x.OrderTradeID == orderTradeId && x.Status == Status.Normal, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
        }
    }
}
