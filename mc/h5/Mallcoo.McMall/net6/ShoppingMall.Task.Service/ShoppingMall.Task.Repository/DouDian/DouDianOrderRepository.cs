using ShoppingMall.Entity.DouDian;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace ShoppingMall.Task.Repository.DouDian
{
    /// <summary>
    /// 抖店订单 仓储
    /// </summary>
    public class DouDianOrderRepository : ShoppingMallBaseRepository_Mongo<DouDianOrder, string>
    {
        //注：因为任务是一批一批执行的，为防止主从导致问题，所以此处都强制写入确认、以及读主库


        /// <summary>
        /// 添加一条数据
        /// </summary>
        /// <param name="entity"></param>
        public Tuple<bool, string> Add(DouDianOrder entity)
        {
            try
            {
                Insert(entity, WriteConcern.Acknowledged);
                return new Tuple<bool, string>(true, "成功");
            }
            catch (Exception ex)
            {
                return new Tuple<bool, string>(false, ex.Message);
            }
        }

        /// <summary>
        /// 补全猫酷订单信息
        /// </summary>
        /// <param name="ddOrder"></param>
        /// <param name="mcOrderID"></param>
        /// <param name="mcOrderTradeID"></param>
        public void ComplementMcOrder(DouDianOrder ddOrder, long mcOrderID, long mcOrderTradeID)
        {
            var filter = Filter.Where(x => x.ID == ddOrder.ID);
            var update = Update.Set(x => x.McOrderID, mcOrderID).Set(x => x.McOrderTradeID, mcOrderTradeID).Set(x => x.SkuOrderList, ddOrder.SkuOrderList)
                .Set(x => x.UpdateTime, DateTime.Now);

            UpdateOne(filter, update, writeConcern: WriteConcern.Acknowledged);
        }

        /// <summary>
        /// 根据抖店订单ID获取其对应的订单基础信息
        /// </summary>
        /// <param name="orderID">抖店订单ID</param>
        /// <returns></returns>
        public DouDianOrder GetBaseByOrderID(string orderID)
        {
            var filter = Filter.Where(x => x.OrderID == orderID);
            var projection = Projection.Include(x => x.ID).Include(x => x.ShopID).Include(x => x.OrderID).Include(x => x.OrderExpireTime)
                .Include(x => x.McOrderTradeID).Include(x => x.McOrderID);

            return Get(filter, projection, readPreference: ReadPreference.PrimaryPreferred);
        }

        /// <summary>
        /// 根据抖店订单ID获取其对应的订单完整信息
        /// </summary>
        /// <param name="orderID"></param>
        /// <returns></returns>
        public DouDianOrder GetByOrderID(string orderID)
        {
            var filter = Filter.Where(x => x.OrderID == orderID);
            return Get(filter, readPreference: ReadPreference.PrimaryPreferred);
        }

        /// <summary>
        /// 根据猫酷订单ID获取其对应的订单基础信息
        /// </summary>
        /// <param name="mcOrderID">猫酷订单ID</param>
        /// <returns></returns>
        public DouDianOrder GetBaseByMcOrderID(long mcOrderID)
        {
            var filter = Filter.Where(x => x.McOrderID == mcOrderID);
            var projection = Projection.Include(x => x.ID).Include(x => x.ShopID).Include(x => x.OrderID).Include(x => x.OrderExpireTime)
                .Include(x => x.McOrderTradeID).Include(x => x.McOrderID);

            return Get(filter, projection, readPreference: ReadPreference.PrimaryPreferred);
        }

        /// <summary>
        /// 根据猫酷订单ID获取其对应的订单信息
        /// </summary>
        /// <param name="mcOrderID">猫酷订单ID</param>
        /// <returns></returns>
        public DouDianOrder GetByMcOrderID(long mcOrderID)
        {
            var filter = Filter.Where(x => x.McOrderID == mcOrderID);

            return Get(filter, readPreference: ReadPreference.PrimaryPreferred);
        }

        /// <summary>
        /// 变更订单状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="orderStatus"></param>
        public void UpdateOrderStatus(string id, int orderStatus)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Set(x => x.OrderStatus, orderStatus)
                .Set(x => x.UpdateTime, DateTime.Now);

            UpdateOne(filter, update, writeConcern: WriteConcern.Acknowledged);
        }
    }
}
