using Mc.Mall.Enum;
using Mc.Tuan.BaseRepository.EntityFramework;
using Mc.Tuan.BaseRepository.EntityFramework.Config;
using Mc.Tuan.Entity;
using Mc.Tuan.Enum;
using Mc.Tuan.Util;
using Microsoft.EntityFrameworkCore;

namespace Mc.Tuan.MP.Repository
{
    /// <summary>
    /// 订单商品
    /// </summary>
    [DependencyIoc(typeof(OrderItemRepository))]
    public class OrderItemRepository : EFRepositoryBase<OrderItem, OrderItemConfig>
    {

        public async Task<OrderItem> Get(string id)
        {
            using (var context = CreateContext())
            {
                return context.EntitySet.FirstOrDefault(a => a.ID == id);
            }
        }

        /// <summary>
        /// 查询订单商品不分页
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="skip"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public async Task<List<OrderItem>> GetList(string orderId)
        {
            //var list = await base.GetListAsync(x => x.MallId == MallId && x.OrderId == orderId, null, x => x.ID, MongoDB.Repository.SortType.Descending);

            //return list;
            using (var context = CreateContext())
            {
                var list = context.EntitySet.Where(x => x.OrderId == orderId).OrderByDescending(o => o.ID).ToList();
                //var iQueryable = context.EntitySet.Where(x =>
                //    (!bd.HasValue || x.CreateTime >= bd.Value)// &&
                //    //(string.IsNullOrEmpty(endCreateTime) || x.CreateTime <= DateTime.Parse(endCreateTime + " 23:59:59")) &&
                //    //(string.IsNullOrEmpty(beginPayTime) || x.PayTime >= DateTime.Parse(beginPayTime + " 00:00:00")) &&
                //    //(string.IsNullOrEmpty(endPayTime) || x.PayTime <= DateTime.Parse(endPayTime + " 23:59:59")) &&
                //    //(string.IsNullOrEmpty(id) || x.ID == id) &&
                //    //(string.IsNullOrEmpty(tuanId) || x.TuanId == long.Parse(tuanId)) &&
                //    //(string.IsNullOrEmpty(orderStatus) || x.OrderStatus == (OrderStatus)int.Parse(orderStatus)) &&
                //    //(string.IsNullOrEmpty(payType) || x.PayChannel == (PayType)int.Parse(payType)) &&
                //    //(string.IsNullOrEmpty(keyword) || x.UserMobile.Contains(keyword))
                //);

                return list;
            }
        }

        /// <summary>
        /// 查询订单
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="skip"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public async Task<Tuple<List<OrderItem>, long>> GetList(long mallID, string beginCreateTime, string endCreateTime, string beginPayTime, string endPayTime, string id, string tuanId, string orderStatus, string payType, string keyword, string orderName, int pageIndex, int pageSize)
        {
            //long count = await GetFilter(MallId, beginCreateTime, endCreateTime, beginPayTime, endPayTime, id, tuanId, orderStatus, payType, keyword);

            //var list = await base.GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);

            //return new Tuple<List<Order>, long>(list, count);
            using (var context = CreateContext())
            {
                var dbSet = context.EntitySet;

                var iQueryable = await GetFilter(dbSet, mallID, beginCreateTime, endCreateTime, beginPayTime, endPayTime, id, tuanId, orderStatus, payType, keyword, orderName);
                //var iQueryable = context.EntitySet.Where(x =>
                //    (!bd.HasValue || x.CreateTime >= bd.Value)// &&
                //    //(string.IsNullOrEmpty(endCreateTime) || x.CreateTime <= DateTime.Parse(endCreateTime + " 23:59:59")) &&
                //    //(string.IsNullOrEmpty(beginPayTime) || x.PayTime >= DateTime.Parse(beginPayTime + " 00:00:00")) &&
                //    //(string.IsNullOrEmpty(endPayTime) || x.PayTime <= DateTime.Parse(endPayTime + " 23:59:59")) &&
                //    //(string.IsNullOrEmpty(id) || x.ID == id) &&
                //    //(string.IsNullOrEmpty(tuanId) || x.TuanId == long.Parse(tuanId)) &&
                //    //(string.IsNullOrEmpty(orderStatus) || x.OrderStatus == (OrderStatus)int.Parse(orderStatus)) &&
                //    //(string.IsNullOrEmpty(payType) || x.PayChannel == (PayType)int.Parse(payType)) &&
                //    //(string.IsNullOrEmpty(keyword) || x.UserMobile.Contains(keyword))
                //);
                var count = iQueryable.Count();
                var list = iQueryable.OrderByDescending(o => o.ID).Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
                return new Tuple<List<OrderItem>, long>(list, count);
            }
        }

        /// <summary>
        /// 查询订单商品
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="skip"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public async Task<OrderItem> GetByRefundOrderId(string orderId, string refundOrderId)
        {
            using (var context = CreateContext())
            {
                return context.EntitySet.FirstOrDefault(x => x.OrderId == orderId && x.RefundOrderId == refundOrderId);
            }
        }

        /// <summary>
        /// 查询订单商品
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="skip"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public async Task<List<OrderItem>> GetListByRefundOrderId(string orderId, string refundOrderId)
        {
            using (var context = CreateContext())
            {
                var list = context.EntitySet.Where(x => x.OrderId == orderId && x.RefundOrderId == refundOrderId).ToList();
                return list;
            }
        }

        /// <summary>
        /// 查询订单商品
        /// </summary>
        /// <param name="oids">订单ID列表</param>
        /// <param name="rids">退单ID列表</param>
        /// <returns></returns>
        public async Task<List<OrderItem>> GetByRefundOrderIds(IEnumerable<string> oids, IEnumerable<string> rids)
        {
            using (var context = CreateContext())
            {
                var list =
                        context.EntitySet.Where(x => oids.Contains(x.OrderId) && rids.Contains(x.RefundOrderId))
                            .ToList();

                return list;
            }
        }
        /// <summary>
        /// 查询条件整合
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<IQueryable<OrderItem>> GetFilter(Microsoft.EntityFrameworkCore.DbSet<OrderItem> dbSet, long mallID, string beginCreateTime = "", string endCreateTime = "", string beginPayTime = "", string endPayTime = "", string id = "", string tuanId = "", string orderStatus = "", string payType = "", string keyword = "", string orderName = "")
        {
            IQueryable<OrderItem> iQueryable = dbSet.Where(x => x.MallId == mallID);
            if (!string.IsNullOrEmpty(beginCreateTime))
            {
                DateTime beginTime = DateTime.MinValue;
                if (DateTime.TryParse(beginCreateTime + " 00:00:00", out beginTime))
                {
                    iQueryable = iQueryable.Where(x => x.CreateTime >= beginTime);
                }
            }
            if (!string.IsNullOrEmpty(endCreateTime))
            {
                DateTime endTime = DateTime.Now;
                if (DateTime.TryParse(endCreateTime + " 23:59:59", out endTime))
                {
                    iQueryable = iQueryable.Where(x => x.CreateTime <= endTime);
                }
            }
            if (!string.IsNullOrEmpty(beginPayTime))
            {
                DateTime beginTime = DateTime.MinValue;
                if (DateTime.TryParse(beginPayTime + " 00:00:00", out beginTime))
                {
                    iQueryable = iQueryable.Where(x => x.PayTime >= beginTime);
                }
            }
            if (!string.IsNullOrEmpty(endPayTime))
            {
                DateTime endTime = DateTime.Now;
                if (DateTime.TryParse(endPayTime + " 23:59:59", out endTime))
                {
                    iQueryable = iQueryable.Where(x => x.PayTime <= endTime);
                }
            }
            if (!string.IsNullOrEmpty(id))
            {
                iQueryable = iQueryable.Where(x => x.ID.Contains(id));
            }
            if (!string.IsNullOrEmpty(tuanId))
            {
                long tid = long.Parse(tuanId);
                iQueryable = iQueryable.Where(x => x.TuanId == tid);
            }
            if (!string.IsNullOrEmpty(orderStatus))
            {
                OrderStatus os = (OrderStatus)int.Parse(orderStatus);
                switch (os)
                {
                    case OrderStatus.Created:
                        iQueryable = iQueryable.Where(x => x.OrderStatus == OrderStatus.Created);
                        break;
                    case OrderStatus.UserCanceled:
                        iQueryable = iQueryable.Where(x => x.OrderStatus == OrderStatus.UserCanceled || x.OrderStatus == OrderStatus.Expire);
                        break;
                    case OrderStatus.Payed:
                        iQueryable = iQueryable.Where(x => x.OrderStatus == OrderStatus.Payed || x.OrderStatus == OrderStatus.WaitDelivery || x.OrderStatus == OrderStatus.Deliveried || x.OrderStatus == OrderStatus.DeliveryFailed);
                        break;
                    default:
                        break;
                }
                //iQueryable = iQueryable.Where(x => x.OrderStatus == os);
            }
            if (!string.IsNullOrEmpty(payType))
            {
                int pt = int.Parse(payType);
                iQueryable = iQueryable.Where(x => x.PayChannel == pt);
            }
            if (!string.IsNullOrEmpty(keyword))
            {
                iQueryable = iQueryable.Where(x => x.UserMobile.Contains(keyword));
            }
            if (!string.IsNullOrEmpty(orderName))
            {
                iQueryable = iQueryable.Where(x => x.TuanName.Contains(orderName));
            }
            return iQueryable;
        }

        public bool Update(OrderItem orderItem)
        {
            orderItem.Version++;
            using (var context = CreateContext())
            {
                context.Entry(orderItem).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                return context.SaveChanges() == 1;
            }
        }


        /// <summary>
        /// 根据OrderIds获取订单项列表
        /// </summary>
        /// <param name="oids"></param>
        /// <returns></returns>
        public async Task<List<OrderItem>> GetlistByOrderIds(IEnumerable<string> oids)
        {
            using (var context = CreateContext())
            {
                var list =

                        context.EntitySet.Where(x => oids.Contains(x.OrderId))
                            .ToList();

                return list;
            }
        }

        /// <summary>
        /// 批次查询，每次1000
        /// </summary>
        /// <param name="oids"></param>
        /// <returns></returns>
        public async Task<List<OrderItem>> GetlistByIds(List<string> oids)
        {
            using (var context = CreateContext())
            {
                var list =
                        context.EntitySet.Where(x => oids.Contains(x.ID) && x.TuanVersion >= 0)//.Include(nameof(OrderItem.MallId)).Include(nameof(OrderItem.ID))
                            .ToList();

                return list;
            }
        }
    }
}
