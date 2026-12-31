using Mc.Tuan.BaseRepository.EntityFramework;
using Mc.Tuan.BaseRepository.EntityFramework.Config;
using Mc.Tuan.Entity;
using Mc.Tuan.Util;
using Microsoft.EntityFrameworkCore;

namespace Mc.Tuan.MP.Repository
{
    /// <summary>
    /// 订单商品信息仓储
    /// </summary>
    [DependencyIoc(typeof(OrderGoodsInfoRepository))]
    public class OrderGoodsInfoRepository : EFRepositoryBase<OrderGoodsInfo, OrderGoodsInfoConfig>
    {

        public async Task<List<OrderGoodsInfo>> GetList(IEnumerable<string> orderItmeIds)
        {
            using (var context = CreateContext())
            {
                var list =  context.EntitySet.Where(x => orderItmeIds.Contains(x.OrderItemId)).OrderByDescending(o => o.ID).ToList();
                return list;
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="orderItmeId"></param>
        /// <returns></returns>
        public async Task<List<OrderGoodsInfo>> GetListByOrderItemId(string orderItmeId)
        {
            using (var context = CreateContext())
            {
                var list =  context.EntitySet.Where(x => x.OrderItemId==orderItmeId).OrderBy(o => o.ID).ToList();
                return list;
            }
        }

        /// <summary>
        /// 按批次
        /// </summary>
        /// <param name="id"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public async Task<List<OrderGoodsInfo>> GetAllByPageBatch(long id, int limit = 1000)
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
        public async Task ModifyInfoMall(List<OrderGoodsInfo> orderItemList,long mallId)
        {
            using (var context = CreateContext())
            {
                foreach(var item in orderItemList)
                {
                    item.MallId = mallId;
                }
                context.UpdateRange(orderItemList);
                context.SaveChanges();
            }
        }

    }
}
