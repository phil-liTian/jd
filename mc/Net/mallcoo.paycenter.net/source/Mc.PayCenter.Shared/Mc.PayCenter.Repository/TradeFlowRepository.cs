using Mc.Mall.GeneralEntity;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Repository.EntityFramework;
using Mc.PayCenter.Repository.MySqlRepository;
using Mc.PayCenter.Util;
using StackExchange.Redis;
using System.Linq.Expressions;

namespace Mc.PayCenter.Repository
{
    /// <summary>
    /// 支付成功交易流水
    /// </summary>
    [DependencyIoc(typeof(TradeFlowRepository))]
    public class TradeFlowRepository : EFRepositoryBase<TradeFlow>, ITradeflowRepository
    {

        /// <summary>
        /// 根据条件查询
        /// </summary>
        /// <param name="mallid">商场ID</param>
        /// <param name="id">id</param>
        /// <param name="payOrderId">支付单ID</param>
        /// <param name="channel">支付渠道</param>
        /// <param name="payTarget">应用类型</param>
        /// <param name="channel">交易开始时间</param>
        /// <param name="payTarget">交易结束时间</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据</param>
        /// <returns></returns>
        public Tuple<List<TradeFlow>,long> GetList_Sync(long mallid,string id,string payOrderId, IEnumerable<int> channel,string transactionId, int? payTarget, DateTime? startTradeTime, DateTime? endTradeTime, int pageIndex=1,int pageSize=10)
        {
            using (var context = CreateContext())
            {
                var dbSet = context.EntitySet;
                IQueryable<TradeFlow> iQueryable = dbSet.Where(x => x.MallId == mallid);
                if (!string.IsNullOrEmpty(id))
                {
                    iQueryable = iQueryable.Where(x => x.Id == id);
                }
                if (!string.IsNullOrEmpty(payOrderId))
                {
                    iQueryable = iQueryable.Where(x => x.PayOrderId == payOrderId);
                }
                if (channel != null)
                {
                    iQueryable = iQueryable.Where(x => channel.Contains(x.PayChannel));
                }
                if (payTarget.HasValue && payTarget.Value > 0)
                {
                    iQueryable = iQueryable.Where(x => x.PayTarget == payTarget);
                }
                if (!string.IsNullOrEmpty(transactionId))
                {
                    iQueryable = iQueryable.Where(x => x.TransactionId == transactionId);
                }
                if (startTradeTime.HasValue)
                {
                    iQueryable = iQueryable.Where(x => x.TradeTime >= startTradeTime.Value);
                }
                if (endTradeTime.HasValue)
                {
                    iQueryable = iQueryable.Where(x => x.TradeTime <= endTradeTime.Value);
                }
                var count = iQueryable.Count();
                var list = iQueryable.OrderByDescending(o => o.TradeTime).Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
                return new Tuple<List<TradeFlow>, long>(list, count);
            }
        }
    }
}
