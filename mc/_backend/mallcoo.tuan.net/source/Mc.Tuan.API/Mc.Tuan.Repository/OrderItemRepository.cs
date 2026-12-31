using Mc.Tuan.BaseRepository.Ado;
using Mc.Tuan.Entity;
using Mc.Tuan.Repository.Abstract;
using System.Data.Common;

namespace Mc.Tuan.Repository
{
    using Dapper;
    using Mc.Tuan.Enum;
    using Mc.Tuan.Util;

    //using Dapper.Contrib.Extensions;
    [DependencyIoc(typeof(IOrderItemRepository))]
    public class OrderItemRepository : /*EFRepositoryBase<OrderItem, OrderItemConfig>,*/ IOrderItemRepository
    {
        static string _selectById;
        static string _selectByOrderId;
        static string _selectByRefundOrderId;
        static string _selectByIdAndMallId;
        static string _selectByOrderIds;
        static string _selectByOrderIdAndStatus;

        static OrderItemRepository()
        {
            Type type = typeof(OrderItem);
            var _orderItemColumns = AdoTypeHelper.GetMySqlColumns(type);
            _selectById = AdoTypeHelper.GetBySql(type, nameof(OrderItem.ID), _orderItemColumns);
            _selectByOrderId = AdoTypeHelper.GetBySql(type, nameof(OrderItem.OrderId), _orderItemColumns);
            _selectByRefundOrderId = $"select {_orderItemColumns} from {AdoTypeHelper.GetTableName(type)} where {AdoTypeHelper.GetMySqlColumnNameEqualValue(nameof(OrderItem.OrderId))} and {AdoTypeHelper.GetMySqlColumnNameEqualValue(nameof(OrderItem.RefundOrderId))}";
            _selectByIdAndMallId = $"select {_orderItemColumns} from {AdoTypeHelper.GetTableName(type)} where {AdoTypeHelper.GetMySqlColumnNameEqualValue(nameof(OrderItem.ID))} and {AdoTypeHelper.GetMySqlColumnNameEqualValue(nameof(OrderItem.MallId))}";
            _selectByOrderIds = $"select {_orderItemColumns} from {AdoTypeHelper.GetTableName(type)} where  {AdoTypeHelper.GetMySqlCondition(nameof(OrderItem.OrderId), AdoTypeHelper.InCompare)} ";
            _selectByOrderIdAndStatus = $"select {_orderItemColumns} from {AdoTypeHelper.GetTableName(type)} where {AdoTypeHelper.GetMySqlColumnNameEqualValue(nameof(OrderItem.OrderId))} and {AdoTypeHelper.GetMySqlColumnNameEqualValue(nameof(OrderItem.RefundStatus))}";
        }


        public async Task<OrderItem> GetOrderItemAsync(string id)
        {
            if (string.IsNullOrEmpty(id))
                return null;
            using (DbConnection con = ConnectionFactory.CreateConnection())
            {
                return await con.QueryFirstOrDefaultAsync<OrderItem>(_selectById, new { ID = id });
            }

            //using (var context = CreateContext())
            //{
            //    return await context.EntitySet.FirstOrDefaultAsync(o => o.ID == id);
            //}
        }

        public async Task<List<OrderItem>> GetOrderItemsByOrderIdAsync(string orderId)
        {
            if (string.IsNullOrEmpty(orderId))
                return null;
            IEnumerable<OrderItem> items = null;
            using (DbConnection con = ConnectionFactory.CreateConnection())
            {
                items = await con.QueryAsync<OrderItem>(_selectByOrderId, new { OrderId = orderId });
            }
            return items?.ToList();
            //using (var context = CreateContext())
            //{
            //    return await context.EntitySet.Where(o => o.OrderId == orderId).ToListAsync();
            //}
        }

        public OrderItem GetOrderItem(string id)
        {
            if (string.IsNullOrEmpty(id))
                return null;
            using (DbConnection con = ConnectionFactory.CreateConnection())
            {                
                var result= con.QueryFirstOrDefault<OrderItem>(_selectById, new { ID = id });
                con.Close();
                return result;
            }
            //using (var context = CreateContext())
            //{
            //    return context.EntitySet.FirstOrDefault(o => o.ID == id);
            //}
        }

        public List<OrderItem> GetOrderItemsByOrderId(string orderId)
        {
            if (string.IsNullOrEmpty(orderId))
                return null;
            IEnumerable<OrderItem> items = null;
            using (DbConnection con = ConnectionFactory.CreateConnection())
            {
                items = con.Query<OrderItem>(_selectByOrderId, new { OrderId = orderId });
                con.Close();
            }
            return items?.ToList();
        }

        public async Task<List<OrderItem>> GetOrderItemsByRefundOrderIdAsync(string orderId, string refundOrderId)
        {
            if (string.IsNullOrEmpty(orderId) || string.IsNullOrEmpty(refundOrderId))
                return null;
            IEnumerable<OrderItem> items = null;
            using (DbConnection con = ConnectionFactory.CreateConnection())
            {
                items = await con.QueryAsync<OrderItem>(_selectByRefundOrderId, new { OrderId = orderId, RefundOrderId = refundOrderId });
            }
            return items?.ToList();
        }


        public List<OrderItem> GetOrderItemsByRefundOrderId(string orderId,string refundOrderId)
        {
            if (string.IsNullOrEmpty(orderId) || string.IsNullOrEmpty(refundOrderId))
                return null;
            IEnumerable<OrderItem> items = null;
            using (DbConnection con = ConnectionFactory.CreateConnection())
            {
                items = con.Query<OrderItem>(_selectByRefundOrderId, new { OrderId = orderId, RefundOrderId = refundOrderId });
                con.Close();
            }
            return items?.ToList();
        }
        /// <summary>
        /// 根据Id和MallId获取订单明细
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<OrderItem> GetOrderItemByIdAndMallId(string id,long mallId)
        {
            if (string.IsNullOrEmpty(id))
                return null;
            using (DbConnection con = ConnectionFactory.CreateConnection())
            {
               return await  con.QueryFirstOrDefaultAsync<OrderItem>(_selectByIdAndMallId, new { MallId = mallId, ID = id });
            }
        }

        /// <summary>
        /// 根据订单号Ids获取订单子项列表
        /// </summary>
        /// <param name="oids"></param>
        /// <returns></returns>
        public async Task<List<OrderItem>> GetListByOrderIds(IEnumerable<string> oids)
        {
            IEnumerable<OrderItem> items = null;
            using (DbConnection con = ConnectionFactory.CreateConnection())
            {
                items = await con.QueryAsync<OrderItem>(_selectByOrderIds, new { OrderId = oids });
            }
            return items?.ToList();
        }

        // 查询订单可退的数量
        public int GetOrderItemsCountByOrderId(string orderId)
        {
            if (string.IsNullOrEmpty(orderId) )
                return 0;
            int count = 0;
            using (DbConnection con = ConnectionFactory.CreateConnection())
            {
                count = con.Query<OrderItem>(_selectByOrderIdAndStatus, new { OrderId = orderId, RefundStatus = OrderRefundStatus.None }).Count();
                con.Close();
            }
            return count;
        }

    }
}
