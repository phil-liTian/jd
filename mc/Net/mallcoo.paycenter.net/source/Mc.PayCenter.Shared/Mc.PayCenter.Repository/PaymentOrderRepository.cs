using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Repository.EntityFramework;
using Mc.PayCenter.Repository.MySqlRepository;
using Mc.PayCenter.Util;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
using System.Text;

namespace Mc.PayCenter.Repository
{
    /// <summary>
    /// 支付单仓储
    /// </summary>
    [DependencyIoc(typeof(PaymentOrderRepository))]
    public class PaymentOrderRepository : EFRepositoryBase<PaymentOrder>, IPaymentOrderRepository
    {
        static PaymentOrderRepository _instance;
        public static PaymentOrderRepository Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (typeof(PaymentOrderRepository))
                        _instance = new PaymentOrderRepository();
                }
                return _instance;
            }
        }

        /// <summary>
        /// 查询支付单列表
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="id">支付key</param>
        /// <param name="combineOrderId">支付合单号/param>
        /// <param name="payState">支付状态</param>
        /// <param name="payChannel">支付渠道</param>
        /// <param name="payTarget">应用类型</param>
        /// <param name="startPaymentTime">支付开始时间</param>
        /// <param name="endPaymentTime">支付结束时间</param>
        /// <returns></returns>
        public async Task<List<string>> Modify__GetList_Sync(DateTime startPaymentTime, DateTime endPaymentTime)
        {
            using (var context = CreateContext())
            {
                string sql = "select Id from paymentorder where MallId=11137 and PayTarget = 8 and Channel = 33 and CreateTime > '" + startPaymentTime.ToString("yyyy-MM-dd HH:mm:ss") + "' and CreateTime<'" + endPaymentTime.ToString("yyyy-MM-dd HH:mm:ss") + "'";
                var list = context.Database.SqlQueryRaw<string>(sql).ToList();
                return list.Distinct().ToList();
            }

        }



        /// <summary>
        /// 查询支付单列表
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="id">支付key</param>
        /// <param name="combineOrderId">支付合单号/param>
        /// <param name="payState">支付状态</param>
        /// <param name="payChannel">支付渠道</param>
        /// <param name="payTarget">应用类型</param>
        /// <param name="startPaymentTime">支付开始时间</param>
        /// <param name="endPaymentTime">支付结束时间</param>
        /// <returns></returns>
        public Tuple<List<PaymentOrder>, long> GetList_Sync(long mallID, string id, string combineOrderId, string orderno, string transactionid, PayState payState, IEnumerable<PayChannel> payChannel, int? payTarget, DateTime? startPaymentTime, DateTime? endPaymentTime, DateTime? startPaymentTime2, DateTime? endPaymentTime2, string accountId, string payeeAccount, int pageIndex = 1, int pageSize = 10)
        {

            using (var context = CreateContext())
            {

                var dbSet = context.EntitySet;

                IQueryable<PaymentOrder> iQueryable = dbSet.Where(x => x.MallId == mallID && x.MainOrderFlag == 0);
                if (!string.IsNullOrEmpty(id))
                {
                    iQueryable = iQueryable.Where(x => x.Id == id);
                }
                if (!string.IsNullOrEmpty(combineOrderId))
                {
                    iQueryable = iQueryable.Where(x => x.CombineOrderId == combineOrderId);
                }
                if (!string.IsNullOrEmpty(orderno))
                    iQueryable = iQueryable.Where(x => x.OrderNo == orderno);
                if (!string.IsNullOrWhiteSpace(transactionid))
                    iQueryable = iQueryable.Where(x => x.TransactionId == transactionid);
                if ((int)payState > 0)
                {
                    iQueryable = iQueryable.Where(x => x.PayState == payState);
                }
                if (payChannel != null && payChannel.Count() > 0)
                {
                    iQueryable = iQueryable.Where(x => payChannel.Select(l => (int)l).Contains(x.Channel));
                }
                if (payTarget.HasValue && payTarget.Value > 0)
                {
                    iQueryable = iQueryable.Where(x => x.PayTarget == payTarget.Value);
                }
                if (startPaymentTime.HasValue)
                {
                    iQueryable = iQueryable.Where(x => x.CreateTime >= startPaymentTime.Value);
                }
                if (endPaymentTime.HasValue)
                {
                    iQueryable = iQueryable.Where(x => x.CreateTime <= endPaymentTime.Value);
                }

                if (startPaymentTime2.HasValue)
                {
                    iQueryable = iQueryable.Where(x => x.PaymentTime >= startPaymentTime2.Value);
                }
                if (endPaymentTime2.HasValue)
                {
                    iQueryable = iQueryable.Where(x => x.PaymentTime <= endPaymentTime2.Value);
                }

                if (!string.IsNullOrEmpty(accountId))
                {
                    iQueryable = iQueryable.Where(x => x.AccountId == accountId);
                }

                if (!string.IsNullOrEmpty(payeeAccount))
                {
                    iQueryable = iQueryable.Where(x => x.SellerId == payeeAccount);
                }
                var count = iQueryable.Count();
                var list = iQueryable.OrderByDescending(o => o.CreateTime).Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
                return new Tuple<List<PaymentOrder>, long>(list, count);
            }



        }

        /// <summary>
        /// 获取订单统计金额
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="id"></param>
        /// <param name="combineOrderId"></param>
        /// <param name="orderno"></param>
        /// <param name="transactionid"></param>
        /// <param name="payState"></param>
        /// <param name="payChannel"></param>
        /// <param name="payTarget"></param>
        /// <param name="startPaymentTime"></param>
        /// <param name="endPaymentTime"></param>
        /// <param name="startPaymentTime2"></param>
        /// <param name="endPaymentTime2"></param>
        /// <param name="accountId"></param>
        /// <returns></returns>
        public async Task<decimal> GetOrderStatisticsAmountAsync(long mallID, string id, string combineOrderId, string orderno, string transactionid, PayState payState, IEnumerable<int> payChannel, int? payTarget, DateTime? startPaymentTime, DateTime? endPaymentTime, DateTime? startPaymentTime2, DateTime? endPaymentTime2, string accountId, string payeeAccount)
        {
            //支付成功金额
            decimal paymentAmount = 0;

            //非支付成功状态，直接返回0
            if ((int)payState > 0 && payState != PayState.Success)
            {
                return paymentAmount;
            }
            var whereSql = new StringBuilder(" where  MallId=@MallId");
            var paramers = new List<MySqlParameter>();
            paramers.Add(new MySqlParameter("@MallId", mallID));

            if (!string.IsNullOrEmpty(id))
            {
                whereSql.Append(" And Id=@Id ");
                paramers.Add(new MySqlParameter("@Id", id));
            }
            if (!string.IsNullOrEmpty(combineOrderId))
            {
                whereSql.Append(" And CombineOrderId=@CombineOrderId ");
                paramers.Add(new MySqlParameter("@CombineOrderId", combineOrderId));
            }
            if (!string.IsNullOrEmpty(orderno))
            {
                whereSql.Append(" And OrderNo=@OrderNo ");
                paramers.Add(new MySqlParameter("@OrderNo", orderno));
            }
            if (!string.IsNullOrWhiteSpace(transactionid))
            {
                whereSql.Append(" And TransactionId=@TransactionId ");
                paramers.Add(new MySqlParameter("@TransactionId", transactionid));
            }
            if (startPaymentTime.HasValue)
            {
                whereSql.Append(" And CreateTime>=@startPaymentTime ");
                paramers.Add(new MySqlParameter("@startPaymentTime", startPaymentTime.Value));
            }
            if (endPaymentTime.HasValue)
            {
                whereSql.Append(" And CreateTime<=@endPaymentTime ");
                paramers.Add(new MySqlParameter("@endPaymentTime", endPaymentTime.Value));
            }

            if (startPaymentTime2.HasValue)
            {
                whereSql.Append(" And PaymentTime>=@startPaymentTime2 ");
                paramers.Add(new MySqlParameter("@startPaymentTime2", startPaymentTime2.Value));
            }
            if (endPaymentTime2.HasValue)
            {
                whereSql.Append(" And PaymentTime<=@endPaymentTime2 ");
                paramers.Add(new MySqlParameter("@endPaymentTime2", endPaymentTime2.Value));
            }
            if (payTarget.HasValue && payTarget.Value > 0)
            {
                whereSql.Append(" And PayTarget=@PayTarget ");
                paramers.Add(new MySqlParameter("@PayTarget", payTarget));
            }
            if (payChannel != null && payChannel.Count() > 0)
            {
                string channel = string.Join(",", payChannel);
                whereSql.Append(" And  FIND_IN_SET(Channel,@Channel) ");
                paramers.Add(new MySqlParameter("@Channel", channel));
            }
            if (!string.IsNullOrEmpty(accountId))
            {
                whereSql.Append(" And AccountId=@AccountId ");
                paramers.Add(new MySqlParameter("@AccountId", accountId));
            }

            if (!string.IsNullOrEmpty(payeeAccount))
            {
                whereSql.Append(" And SellerId=@SellerId ");
                paramers.Add(new MySqlParameter("@SellerId", payeeAccount));
            }

            whereSql.Append(" And PayState=3 ");

            using (var context = CreateContext())
            {
                //只有点击查询或页面载入时需要计算金额
                var sumString = "select sum(Amount) SumAmount  from  paymentorder " + whereSql;
                return context.Database.SqlQueryRaw<decimal>(sumString, paramers.ToArray()).ToList().FirstOrDefault();
            }
        }

        class OrderStatisticsAmount
        {
            public decimal SumAmount { get; set; }
        }

        /// <summary>
        /// 获取多个支付订单
        /// </summary>
        /// <param name="oids"></param>
        /// <returns></returns>
        public async Task<List<PaymentQueryModel>> GetOrdersByOrderIds(IEnumerable<string> oids)
        {

            string orderIdList = "'" + string.Join("','", oids) + "'";
            using (var context = CreateContext())
            {
                string sql = "select id,PaymentTime  from  paymentorder where id in(" + orderIdList + ")";
                var list = context.Database.SqlQueryRaw<PaymentQueryModel>(sql).ToList();
                return list.Distinct().ToList();
            }
        }

        /// <summary>
        /// 根据Ids获取支付中心订单列表
        /// </summary>
        /// <param name="orderIds"></param>
        /// <returns></returns>
        public List<PaymentOrder> GetListByOrderIds(List<string> orderIds)
        {
            using (var context = CreateContext())
            {
                var dbSet = context.EntitySet;
                IQueryable<PaymentOrder> iQueryable = dbSet.Where(x => orderIds.Contains(x.Id) && x.MainOrderFlag == 0);
                return iQueryable.OrderByDescending(o => o.CreateTime).ToList();
            }
        }
    }
}
