using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Repository.EntityFramework;
using Mc.PayCenter.Repository.MySqlRepository;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(CombineOrderRepository))]
    public class CombineOrderRepository : EFRepositoryBase<CombinePaymentOrder>, ICombineOrderRepository
    {

        static CombineOrderRepository _instance;
        public static CombineOrderRepository Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (typeof(CombineOrderRepository))
                        _instance = new CombineOrderRepository();
                }
                return _instance;
            }
        }
        /// <summary>
        /// 查询支付合单列表
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="id">支付合单key</param>
        /// <param name="combineOrderNo">支付合单订单号</param>
        /// <param name="payState">支付状态</param>
        /// <param name="payChannel">支付渠道</param>
        /// <param name="payTarget">应用类型</param>
        /// <param name="startPaymentTime">支付开始时间</param>
        /// <param name="endPaymentTime">支付结束时间</param>
        /// <returns></returns>
        public Tuple<List<CombinePaymentOrder>, long> GetList_Sync(long mallID, string id, string combineOrderNo, PayState payState, IEnumerable<int> payChannel, int? payTarget, DateTime? startCreateTime, DateTime? endCreateTime, int pageIndex = 1, int pageSize = 10)
        {
            using (var context = CreateContext())
            {
                var dbSet = context.EntitySet;
                IQueryable<CombinePaymentOrder> iQueryable = dbSet.Where(x => x.MallId == mallID);

                if (!string.IsNullOrEmpty(id))
                {
                    iQueryable = iQueryable.Where(x => x.Id == id);
                }
                if (!string.IsNullOrEmpty(combineOrderNo))
                    iQueryable = iQueryable.Where(x => x.CombineOrderNo == combineOrderNo);
                if ((int)payState > 0)
                {
                    iQueryable = iQueryable.Where(x => x.PayState == payState);
                }
                if (payChannel != null)
                {
                    iQueryable = iQueryable.Where(x => payChannel.Contains(x.Channel));
                }
                if (payTarget.HasValue && payTarget.Value > 0)
                {
                    iQueryable = iQueryable.Where(x => x.PayTarget == payTarget.Value);
                }
                if (startCreateTime.HasValue)
                {
                    iQueryable = iQueryable.Where(x => x.CreateTime >= startCreateTime.Value);
                }
                if (endCreateTime.HasValue)
                {
                    iQueryable = iQueryable.Where(x => x.CreateTime <= endCreateTime.Value);
                }
                var count = iQueryable.Count();
                var list = iQueryable.OrderByDescending(o => o.CreateTime).Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
                return new Tuple<List<CombinePaymentOrder>, long>(list, count);
            }
        }
    }
}
