using MongoDB.Driver;
using Org.BouncyCastle.Ocsp;
using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;

namespace ShoppingMall.Service.Repository.Mongo
{

    /// <summary>
    /// 下游分销商订单号
    /// </summary>
    public class DownstreamOrderRepository : ShoppingMallBaseRepository_Mongo<DownstreamOrder, long>
    {

        /// <summary>
        /// 根据第三方单号获取记录
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="thirdOrderId"></param>
        /// <returns></returns>
        public DownstreamOrder GetByThirdOrderID(long mallId, string thirdOrderId)
        {
            return Get(x => x.MallID == mallId && x.ThirdOrderID == thirdOrderId && x.Status != Mc.Mall.Enum.Status.Deleted, readPreference: ReadPreference.PrimaryPreferred);
        }

        /// <summary>
        /// 根据第三放 检查是否存在
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="thirdOrderId"></param>
        /// <returns></returns>
        public bool IsExist(long mallId, string thirdOrderId)
        {
            return Exists(x => x.MallID == mallId && x.ThirdOrderID == thirdOrderId && x.Status != Mc.Mall.Enum.Status.Deleted, readPreference: ReadPreference.PrimaryPreferred);
        }

        /// <summary>
        /// 创建订单失败删除记录
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="orderTradeId"></param>
        public void DelRecrod(long mallId, long orderTradeId)
        {
            UpdateMany(x => x.MallID == mallId && x.OrderTradeID == orderTradeId, x => x.Set(t => t.Status, Mc.Mall.Enum.Status.Deleted).Set(t => t.UpdateTime, DateTime.Now));
        }
    }
}
