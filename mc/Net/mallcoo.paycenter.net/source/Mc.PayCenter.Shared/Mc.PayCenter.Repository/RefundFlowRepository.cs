using Mc.PayCenter.Entity;
using Mc.PayCenter.Repository.EntityFramework;
using Mc.PayCenter.Repository.MySqlRepository;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    /// <summary>
    /// 退款交易流水仓储
    /// </summary>
    [DependencyIoc(typeof(RefundFlowRepository))]
    public class RefundFlowRepository : EFRepositoryBase<RefundFlow>, IRefundFlowRepository
    {

        /// <summary>
        /// 查询列表
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="id"></param>
        /// <param name="refundOrderId">退款单号</param>
        /// <param name="channel">支付渠道</param>
        /// <param name="payTarget">应用类型</param>
        /// <param name="startRefundTime">退款开始时间</param>
        /// <param name="endRefundTime">退款结束时间</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据</param>
        /// <returns></returns>
        public Tuple<List<RefundFlow>, long> GetList_Sync(long mallID, string id, string refundOrderId, string refundTradeNo, IEnumerable<int> channel, int payTarget, DateTime? startRefundTime, DateTime? endRefundTime, int pageIndex = 1, int pageSize = 10)
        {

            using (var context = CreateContext())
            {
                var dbSet = context.EntitySet;

                IQueryable<RefundFlow> iQueryable = dbSet.Where(x => x.MallId == mallID);
                if (!string.IsNullOrEmpty(id))
                {
                    iQueryable = iQueryable.Where(x => x.Id == id);
                }
                if (!string.IsNullOrEmpty(refundTradeNo))
                    iQueryable = iQueryable.Where(x => x.RefundTradeNo == refundTradeNo);

                if (!string.IsNullOrEmpty(refundOrderId))
                {
                    iQueryable = iQueryable.Where(x => x.RefundOrderId == refundOrderId);
                }
                if (channel != null)
                {
                    iQueryable = iQueryable.Where(x => channel.Contains(x.PayChannel));
                }
                if (payTarget > 0)
                {
                    iQueryable = iQueryable.Where(x => x.PayTarget == payTarget);
                }
                if (startRefundTime.HasValue)
                {
                    iQueryable = iQueryable.Where(x => x.RefundTime >= startRefundTime.Value);
                }
                if (endRefundTime.HasValue)
                {
                    iQueryable = iQueryable.Where(x => x.RefundTime <= endRefundTime);
                }

                var count = iQueryable.Count();
                var list = iQueryable.OrderByDescending(o => o.RefundTime).Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();

                return new Tuple<List<RefundFlow>, long>(list, count);
            }
        }
    }
}
