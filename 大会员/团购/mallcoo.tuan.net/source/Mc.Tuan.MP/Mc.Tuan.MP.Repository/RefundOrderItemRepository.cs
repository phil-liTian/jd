using Mc.Tuan.BaseRepository.EntityFramework;
using Mc.Tuan.BaseRepository.EntityFramework.Config;
using Mc.Tuan.Entity;
using Mc.Tuan.Util;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;

namespace Mc.Tuan.MP.Repository
{
    /// <summary>
    /// 退款订单商品
    /// </summary>
    [DependencyIoc(typeof(RefundOrderItemRepository))]
    public class RefundOrderItemRepository : EFRepositoryBase<RefundOrderItem, RefundOrderItemConfig>
    {

        /// <summary>
        /// 查询退款订单商品不分页
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="skip"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public async Task<List<RefundOrderItem>> GetList(string orderId)
        {
            //var list = await base.GetListAsync(x => x.MallId == MallId && x.OrderId == orderId, null, x => x.ID, MongoDB.Repository.SortType.Descending);

            //return list;
            using (var context = CreateContext())
            {
                var list =  context.EntitySet.Where(x => x.RefundOrderId == orderId).OrderByDescending(o => o.ID).ToList();
                
                return list;
            }
        }

        /// <summary>
        /// 查询退款订单商品
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="skip"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public async Task<RefundOrderItem> GetByRefundOrderId(string refundOrderId)
        {
            using (var context = CreateContext())
            {
                var list =  context.EntitySet.FirstOrDefault(x => x.RefundOrderId == refundOrderId);

                return list;
            }
        }
        public bool Insert(RefundOrderItem order)
        {
            using (var context = CreateContext())
            {
                context.Entry(order).State = Microsoft.EntityFrameworkCore.EntityState.Added;
                return context.SaveChanges() == 1;
            }
        }

        /// <summary>
        /// 按批次
        /// </summary>
        /// <param name="id"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public async Task<List<RefundOrderItem>> GetAllByPageBatch(long id,int limit = 1000)
        {
            using (var context = CreateContext())
            {
                var list = context.EntitySet.Where(x => x.ID > id).OrderBy(o => o.ID).Take(limit).ToList();

                return list;
            }
        }
        /// <summary>
        /// 批量修改
        /// </summary>
        /// <param name="orderItemList"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task ModifyInfoMall(List<RefundOrderItem> orderItemList, long mallId)
        {
            using (var context = CreateContext())
            {
                foreach (var item in orderItemList)
                {
                    item.MallId = mallId;
                }
                context.UpdateRange(orderItemList);
                context.SaveChanges();
            }
        }

    }
}
