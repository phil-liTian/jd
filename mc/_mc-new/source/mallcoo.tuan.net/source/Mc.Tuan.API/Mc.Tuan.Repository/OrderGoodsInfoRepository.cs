using Mc.Tuan.BaseRepository.Ado;
using Mc.Tuan.Entity;
using Mc.Tuan.Repository.Abstract;
using System.Data.Common;

namespace Mc.Tuan.Repository
{
    using Dapper;
    using Mc.Tuan.Util;

    [DependencyIoc(typeof(IOrderGoodsInfoRepository))]
    public class OrderGoodsInfoRepository : /*EFRepositoryBase<OrderGoodsInfo, OrderGoodsInfoConfig>,*/ IOrderGoodsInfoRepository
    {
        static string OrderGoodsInfoSql;

        static string OrderGoodsInfoByIdsSql;
        static OrderGoodsInfoRepository()
        {
            var type = typeof(OrderGoodsInfo);
            string columns = AdoTypeHelper.GetMySqlColumns(type);
            OrderGoodsInfoSql = AdoTypeHelper.GetInSql(type, nameof(OrderGoodsInfo.OrderItemId), columns);
            OrderGoodsInfoByIdsSql= AdoTypeHelper.GetInSql(type, nameof(OrderGoodsInfo.ID), columns);
        }

        public List<OrderGoodsInfo> GetGoodsInfosByOrderItemIds(List<string> orderItemIds)
        {
            if (orderItemIds == null || orderItemIds.Count == 0)
                return null;
            IEnumerable<OrderGoodsInfo> infos = null;
            using (DbConnection con = ConnectionFactory.CreateConnection())
            {
                infos = con.Query<OrderGoodsInfo>(OrderGoodsInfoSql, new { OrderItemId = orderItemIds });
            }
            return infos?.ToList();
        }

        public async Task<List<OrderGoodsInfo>> GetGoodsInfosByOrderItemIdsAsync(List<string> orderItemIds)
        {
            if (orderItemIds == null || orderItemIds.Count == 0)
                return null;
            IEnumerable<OrderGoodsInfo> infos = null;
            using (DbConnection con = ConnectionFactory.CreateConnection())
            {
                infos = await con.QueryAsync<OrderGoodsInfo>(OrderGoodsInfoSql, new { OrderItemId = orderItemIds });
            }
            return infos?.ToList();

            //using (var context = CreateContext())
            //{
            //    return await context.EntitySet.Where(o => orderItemIds.Contains(o.OrderItemId)).ToListAsync();
            //}
        }

        /// <summary>
        /// 根据ids获取订单商品信息列表
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public List<OrderGoodsInfo> GetGoodsInfosByIds(List<long> ids)
        {
            if (ids == null || ids.Count == 0)
                return null;
            IEnumerable<OrderGoodsInfo> infos = null;
            using (DbConnection con = ConnectionFactory.CreateConnection())
            {
                infos = con.Query<OrderGoodsInfo>(OrderGoodsInfoByIdsSql, new { ID = ids });
            }
            return infos?.ToList();
        }

    }
}
