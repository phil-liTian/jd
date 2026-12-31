using Dapper;
using Mc.Tuan.BaseRepository.Ado;
using Mc.Tuan.Entity;
using Mc.Tuan.Repository.Abstract;
using Mc.Tuan.Util;

namespace Mc.Tuan.Repository
{
    [DependencyIoc(typeof(IRefundOrderItemRepository))]
    public class RefundOrderItemRepository:IRefundOrderItemRepository
    {
        static string _getById;
        static string _getByOrderItemId;
        static string _selectByRefundOrderId;
        static string _getByOrderItemsSql;

        public RefundOrderItemRepository()
        {
            var type = typeof(RefundOrderItem);
            string columns = AdoTypeHelper.GetMySqlColumns(type);
            _getById = AdoTypeHelper.GetBySql(type, nameof(RefundOrderItem.ID), columns);
            _getByOrderItemId = AdoTypeHelper.GetBySql(type, nameof(RefundOrderItem.OrderItemId), columns);
            _selectByRefundOrderId = AdoTypeHelper.GetBySql(type, nameof(RefundOrderItem.RefundOrderId), columns);
            _getByOrderItemsSql = AdoTypeHelper.GetInSql(type, nameof(RefundOrderItem.OrderItemId), columns);
        }

        public RefundOrderItem GetRefundOrderItem(string id)
        {
            if (string.IsNullOrEmpty(id))
                return null;
            using (var con = ConnectionFactory.CreateConnection())
            {
                return con.QueryFirstOrDefault<RefundOrderItem>(_getById, new { ID = id });
            }
        }

        public RefundOrderItem GetRefundOrderItemByOrderItemId(string orderItemId)
        {
            if (string.IsNullOrEmpty(orderItemId))
                return null;
            using (var con = ConnectionFactory.CreateConnection())
            {
                return con.QueryFirstOrDefault<RefundOrderItem>(_getByOrderItemId, new { OrderItemId = orderItemId });
            }
        }

        public List<RefundOrderItem> GetRefundOrderItemsByOrderItemIds(List<string> orderItemIds)
        {
            if (orderItemIds == null || orderItemIds.Count == 0)
                return null;

            IEnumerable<RefundOrderItem> infos = null;
            using (var con = ConnectionFactory.CreateConnection())
            {
                infos= con.Query<RefundOrderItem>(_getByOrderItemsSql, new { OrderItemId = orderItemIds });
            }
            return infos?.ToList();
        }



        public List<RefundOrderItem> GetRefundOrderItemListByRefundOrderId(string refundOrderId)
        {
            if (string.IsNullOrEmpty(refundOrderId))
                return null;
            IEnumerable<RefundOrderItem> items = null;
            using (var con = ConnectionFactory.CreateConnection())
            {
                items = con.Query<RefundOrderItem>(_selectByRefundOrderId, new { RefundOrderId = refundOrderId });
            }
            return items?.ToList();
        }

        public int GetRefundOrderItemCountByRefundOrderId(string refundOrderId)
        {
            if (string.IsNullOrEmpty(refundOrderId))
                return 0;
            var count =0;
            using (var con = ConnectionFactory.CreateConnection())
            {
                count = con.Query<RefundOrderItem>(_selectByRefundOrderId, new { RefundOrderId = refundOrderId }).Count();
            }
            return count;
        }

    }
}
