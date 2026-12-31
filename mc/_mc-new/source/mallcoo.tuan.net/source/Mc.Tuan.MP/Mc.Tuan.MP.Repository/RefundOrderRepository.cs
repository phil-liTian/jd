using Mc.Mall.Enum;
using Mc.Tuan.BaseRepository.EntityFramework;
using Mc.Tuan.BaseRepository.EntityFramework.Config;
using Mc.Tuan.Entity;
using Mc.Tuan.Enum;
using Mc.Tuan.Util;
using System.Data.Entity;

namespace Mc.Tuan.MP.Repository
{
    /// <summary>
    /// 退款订单
    /// </summary>
    [DependencyIoc(typeof(RefundOrderRepository))]
    public class RefundOrderRepository : EFRepositoryBase<RefundOrder, RefundOrderConfig>
    {

        /// <summary>
        /// 查询团购分类
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="skip"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public async Task<Tuple<List<RefundOrder>, long>> GetList(long mallID, string beginCreateTime, string endCreateTime, string beginRefundTime, string endRefundTime, string id, string tuanId, string orderRefundStatus, string payType, string keyword, string orderName, string tuanType, string orderId, int pageIndex, int pageSize, string scoreRefundStatus)
        {
            //long count = await GetFilter(MallId, beginCreateTime, endCreateTime, beginPayTime, endPayTime, id, tuanId, orderStatus, payType, keyword);

            //var list = await base.GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);

            //return new Tuple<List<Order>, long>(list, count);
            using (var context = CreateContext())
            {
                var dbSet = context.EntitySet;

                var iQueryable = await GetFilter(dbSet, mallID, beginCreateTime, endCreateTime, beginRefundTime, endRefundTime, id, tuanId, orderRefundStatus, payType, keyword, orderName, tuanType, orderId, scoreRefundStatus);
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
                var list = iQueryable.OrderByDescending(o => o.ApplyTime).Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
                return new Tuple<List<RefundOrder>, long>(list, count);
            }
        }

        /// <summary>
        /// 获取退款订单
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<RefundOrder> Get(string id)
        {
            using (var context = CreateContext())
            {
                var refundOrder = context.EntitySet.FirstOrDefault(x => x.ID == id);

                return refundOrder;
            }
        }

        public async Task<List<RefundOrder>> GetByIds(IEnumerable<string> ids)
        {
            using (var context = CreateContext())
            {
                return  context.EntitySet.Where(x => ids.Contains(x.ID)).ToList();
            }
        }

        public bool UpdateOrder(RefundOrder refundOrder)
        {
            refundOrder.Version++;
            using (var context = CreateContext())
            {
                context.Entry(refundOrder).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                return context.SaveChanges() == 1;
            }
        }

        /// <summary>
        /// 查询条件整合
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<IQueryable<RefundOrder>> GetFilter(Microsoft.EntityFrameworkCore.DbSet<RefundOrder> dbSet, long mallID, string beginCreateTime = "", string endCreateTime = "", string beginRefundTime = "", string endRefundTime = "", string id = "", string tuanId = "", string orderRefundStatus = "", string payType = "", string keyword = "", string orderName = "", string tuanType = "", string orderId = "", string scoreRefundStatus="")
        {
            //Where里不能有计算
            IQueryable<RefundOrder> iQueryable = dbSet.Where(x => x.MallId == mallID);
            if (!string.IsNullOrEmpty(beginCreateTime))
            {
                DateTime beginTime = DateTime.MinValue;
                if (DateTime.TryParse(beginCreateTime, out beginTime))
                {
                    iQueryable = iQueryable.Where(x => x.ApplyTime >= beginTime);
                }
            }
            if (!string.IsNullOrEmpty(endCreateTime))
            {
                DateTime endTime = DateTime.Now;
                if (DateTime.TryParse(endCreateTime, out endTime))
                {
                    //endTime = endTime.AddDays(1);
                    iQueryable = iQueryable.Where(x => x.ApplyTime < endTime);
                }
            }
            if (!string.IsNullOrEmpty(beginRefundTime))
            {
                DateTime beginTime = DateTime.MinValue;
                if (DateTime.TryParse(beginRefundTime, out beginTime))
                {
                    iQueryable = iQueryable.Where(x => x.RefundTime >= beginTime);
                }
            }
            if (!string.IsNullOrEmpty(endRefundTime))
            {
                DateTime endTime = DateTime.Now;
                if (DateTime.TryParse(endRefundTime, out endTime))
                {
                    //endTime = endTime.AddDays(1);
                    iQueryable = iQueryable.Where(x => x.RefundTime < endTime);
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
            if (!string.IsNullOrEmpty(orderRefundStatus))
            {
                //退积分状态
                if (orderRefundStatus.IndexOf('-') > 0)
                {
                    var scoreStatusValue = Convert.ToInt32(orderRefundStatus.Split('-')[1]);
                    if (scoreStatusValue > 0)
                    {
                        var scorreStatus = (OrderResourceStatus)scoreStatusValue;
                        iQueryable = iQueryable.Where(x => x.ScoreRefundStatus == scorreStatus);
                    }
                }
                else
                {
                    OrderRefundStatus ors = (OrderRefundStatus)int.Parse(orderRefundStatus);


                    if (ors == OrderRefundStatus.Refunded)
                    {
                        iQueryable = iQueryable.Where(x => x.RefundStatus == ors);
                        iQueryable = iQueryable.Where(x => x.ScoreRefundStatus == OrderResourceStatus.Returned || x.ScoreRefundStatus == OrderResourceStatus.None);
                    }
                    else if (ors == OrderRefundStatus.WaitRefund)
                    {
                        iQueryable = iQueryable.Where(x => x.RefundStatus == OrderRefundStatus.Auditing || x.RefundStatus == OrderRefundStatus.AuditSuccess ||x.ScoreRefundStatus==OrderResourceStatus.Returning);
                    }
                    else
                    {
                        iQueryable = iQueryable.Where(x => x.RefundStatus == ors);
                    }
                }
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
            if (!string.IsNullOrEmpty(tuanType))
            {
                TuanType tt = (TuanType)int.Parse(tuanType);
                iQueryable = iQueryable.Where(x => x.TuanType == tt);
            }
            if (!string.IsNullOrEmpty(orderId))
            {
                iQueryable = iQueryable.Where(x => x.OrderId.Equals(orderId));
            }
            //if (!string.IsNullOrEmpty(scoreRefundStatus))
            //{
            //    OrderResourceStatus ors = (OrderResourceStatus)int.Parse(scoreRefundStatus);
            //    iQueryable = iQueryable.Where(x => x.ScoreRefundStatus == ors);
            //}
            return iQueryable;
        }

        public bool Insert(RefundOrder order)
        {
            using (var context=CreateContext())
            {
                context.Entry(order).State= Microsoft.EntityFrameworkCore.EntityState.Added;
                return context.SaveChanges() == 1;
            }
        }

        /// <summary>
        /// 根据MallId和订单号Ids获取退款单
        /// </summary>
        /// <param name="orderIds"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<List<RefundOrder>> GetByMallIdAndOrderIds(IEnumerable<string> orderIds,long mallId)
        {
            using (var context = CreateContext())
            {
                return await Task.FromResult(context.EntitySet.Where(x => x.MallId == mallId && orderIds.Contains(x.OrderId)).ToList());
            }
        }

        /// <summary>
        /// 批次查询，每次1000
        /// </summary>
        /// <param name="oids"></param>
        /// <returns></returns>
        public async Task<List<RefundOrder>> GetlistByIds(List<string> oids)
        {
            using (var context = CreateContext())
            {
                var list =
                        context.EntitySet.Where(x => oids.Contains(x.ID))//.Include(nameof(OrderItem.MallId)).Include(nameof(OrderItem.ID))
                            .ToList();

                return list;
            }
        }
    }
}
