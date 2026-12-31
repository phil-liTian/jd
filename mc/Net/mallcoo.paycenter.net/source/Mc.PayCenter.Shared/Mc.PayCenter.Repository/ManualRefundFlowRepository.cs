using Mc.PayCenter.Entity;
using Mc.PayCenter.Repository.EntityFramework;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(ManualRefundFlowRepository))]
    public class ManualRefundFlowRepository : EFRepositoryBase<ManualRefundFlow>
    {
        static ManualRefundFlowRepository _instance;
        public static ManualRefundFlowRepository Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (typeof(ManualRefundFlowRepository))
                        _instance = new ManualRefundFlowRepository();
                }
                return _instance;
            }
        }

        /// <summary>
        /// 查询列表
        /// </summary>
        /// <param name="id">退款单号</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="payTarget">应用ID</param>
        /// <param name="orderNo">支付单号</param>
        /// <param name="refundSeller">退款账号</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据多少</param>
        /// <returns>手动退款单流水列表</returns>
        public async Task<Tuple<List<ManualRefundFlow>,long>> GetList_Async(string id,long mallID,int? payTarget,string orderNo,string refundSeller,string transactionId, int pageIndex=1,int pageSize=10)
        {
            using (var context = CreateContext())
            {
                var dbSet = context.EntitySet;
                IQueryable<ManualRefundFlow> iQueryable = dbSet.Where(x => x.MallId == mallID);

                if (!string.IsNullOrEmpty(id))
                {
                    iQueryable = iQueryable.Where(x => x.Id == id);
                }
                if (payTarget.HasValue && payTarget.Value > 0)
                {
                    iQueryable = iQueryable.Where(x => x.AppId == payTarget.Value);
                }
                if (!string.IsNullOrEmpty(orderNo))
                {
                    iQueryable = iQueryable.Where(x => x.OrderNo.ToLower() == orderNo.ToLower());
                }
                if (!string.IsNullOrEmpty(refundSeller))
                {
                    iQueryable = iQueryable.Where(x => x.RefundSeller.Contains(refundSeller));
                }
                if (!string.IsNullOrEmpty(transactionId))
                {
                    iQueryable = iQueryable.Where(x => x.RefundTransactionId.Contains(transactionId));
                }

                var count = iQueryable.Count();
                var list = iQueryable.OrderByDescending(o => o.RefundTime).Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
                return new Tuple<List<ManualRefundFlow>, long>(list, count);
            }
        }

    }
}
