using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Repository.EntityFramework;
using Mc.PayCenter.Repository.MySqlRepository;
using Mc.PayCenter.Util;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
using System.Data.Entity;
using System.Text;

namespace Mc.PayCenter.Repository
{
    /// <summary>
    /// 退款单仓储
    /// </summary>
    [DependencyIoc(typeof(RefundOrderRepository))]
    public class RefundOrderRepository : EFRepositoryBase<RefundOrder>, IRefundOrderRepository
    {
        static RefundOrderRepository _instance;
        public static RefundOrderRepository Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (typeof(RefundOrderRepository))
                        _instance = new RefundOrderRepository();
                }
                return _instance;
            }
        }
        /// <summary>
        /// 查询列表
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="id">id</param>
        /// <param name="payOrderId">支付单ID</param>
        /// <param name="state">退款状态</param>
        /// <param name="channel">支付渠道</param>
        /// <param name="refundType">退款类型</param>
        /// <param name="payTarget">应用类型</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据</param>
        /// <returns></returns>
        public Tuple<List<RefundOrder>, long> GetList_Sync(long mallId, string id, string refundno, string orderno, string payOrderId, RefundState state, IEnumerable<int> channel, RefundType refundType, int? payTarget, string refundTransaction, string startCreateTime, string endCreateTime, int pageIndex = 1, int pageSize = 10)
        {
            using (var context = CreateContext())
            {
                var dbSet = context.EntitySet;
                IQueryable<RefundOrder> iQueryable = dbSet.Where(x => x.MallId == mallId);
                if (!string.IsNullOrEmpty(id))
                {
                    iQueryable = iQueryable.Where(x => x.Id == id);
                }
                if (!string.IsNullOrEmpty(refundno))
                    iQueryable = iQueryable.Where(x => x.RefundNo == refundno);
                if (!string.IsNullOrEmpty(orderno))
                    iQueryable = iQueryable.Where(x => x.OrderNo == orderno);

                if (!string.IsNullOrEmpty(payOrderId))
                {
                    iQueryable = iQueryable.Where(x => x.PayOrderId == payOrderId);
                }
                if (payTarget.HasValue && payTarget.Value > 0)
                {
                    iQueryable = iQueryable.Where(x => x.PayTarget == payTarget.Value);
                }
                if (state > 0)
                {
                    iQueryable = iQueryable.Where(x => x.State == state);
                }
                if (channel != null)
                {
                    iQueryable = iQueryable.Where(x => channel.Contains(x.Channel));
                }
                if (refundType > 0)
                {
                    iQueryable = iQueryable.Where(x => x.RefundType == refundType);
                }
                if (!string.IsNullOrEmpty(refundTransaction))
                {
                    iQueryable = iQueryable.Where(l => l.RefundTransactionId == refundTransaction);
                }

                if (!string.IsNullOrEmpty(startCreateTime))
                {
                    DateTime beginTime = DateTime.Now;
                    if (DateTime.TryParse(startCreateTime, out beginTime))
                    {
                        iQueryable = iQueryable.Where(x => x.CreateTime >= beginTime);
                    }
                }
                if (!string.IsNullOrEmpty(endCreateTime))
                {
                    DateTime endTime = DateTime.Now;
                    if (DateTime.TryParse(endCreateTime, out endTime))
                    {
                        iQueryable = iQueryable.Where(x => x.CreateTime <= endTime);
                    }
                }
                var count = iQueryable.Count();
                var list = iQueryable.OrderByDescending(o => o.CreateTime).Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
                return new Tuple<List<RefundOrder>, long>(list, count);
            }
            //long count = base.Count_Sync(filterExp);
            //var list = base.GetList_Sync(predicate: filterExp, orderby: x => x.OrderByDescending(o => o.CreateTime), isPage: true, pageIndex: pageIndex, pageSize: pageSize);
            //return new Tuple<List<RefundOrder>, long>(list, count);
        }

        /// <summary>
        /// 根据ID查询
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        public RefundOrder Get_Sync(string id)
        {
            using (var context = CreateContext())
            {
                return context.EntitySet.FirstOrDefault(x => x.Id == id);
            }
        }

        /// <summary>
        /// 获取退款订单列表
        /// </summary>
        /// <param name="orderIds"></param>
        /// <returns></returns>
        public async Task<List<string>> GetRefundOrderList(List<string> orderIds)
        {
            if (orderIds == null || orderIds.Count() < 1)
            {
                return new List<string>();
            }
            string orderIdList = "'" + string.Join("','", orderIds) + "'";
            using (var context = CreateContext())
            {
                string sql = "select PayOrderId from refundorder where PayOrderId in(" + orderIdList + ")";
                //var paramers = new List<MySqlParameter>();
                //paramers.Add(new MySqlParameter("@orderIdList", orderIdList));
                //列表
                var list = context.Database.SqlQueryRaw<string>(sql).ToList();
                return list.Distinct().ToList();
            }
        }

        /// <summary>
        /// 获取订单失败的订单
        /// </summary>
        /// <returns></returns>
        public async Task<List<string>> GetOrderNotExistOrders()
        {
            using (var context = CreateContext())
            {
                string sql = @" select PayOrderId from refundorder where ErrCode='ORDERNOTEXIST' 
                                and latest_time<'2021-11-22 16:20:18' and latest_time > '2020-09-11 00:00:00' ";
                var list = context.Database.SqlQueryRaw<string>(sql).ToList();
                return list.Distinct().ToList();
            }
        }


        /// <summary>
        /// 获取退单统计金额
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="id"></param>
        /// <param name="refundno"></param>
        /// <param name="orderno"></param>
        /// <param name="payOrderId"></param>
        /// <param name="state"></param>
        /// <param name="channel"></param>
        /// <param name="refundType"></param>
        /// <param name="payTarget"></param>
        /// <param name="refundTransaction"></param>
        /// <param name="startCreateTime"></param>
        /// <param name="endCreateTime"></param>
        /// <returns></returns>
        public async Task<decimal> GetRefundOrderStatisticsAmountAsync(long mallId, string id, string refundno, string orderno, string payOrderId, RefundState state, IEnumerable<int> channel, RefundType refundType, int? payTarget, string refundTransaction, string startCreateTime, string endCreateTime)
        {
            //退款成功金额
            decimal refundAmount = 0;
            //非退款成功状态，直接返回0
            if ((int)state > 0 && state != RefundState.Refunded)
            {
                return refundAmount;
            }
            var whereSql = new StringBuilder(" where  MallId=@MallId");
            var paramers = new List<MySqlParameter>();
            paramers.Add(new MySqlParameter("@MallId", mallId));

            if (!string.IsNullOrEmpty(id))
            {
                whereSql.Append(" And Id=@Id ");
                paramers.Add(new MySqlParameter("@Id", id));
            }
            if (!string.IsNullOrEmpty(refundno))
            {
                whereSql.Append(" And RefundNo=@RefundNo ");
                paramers.Add(new MySqlParameter("@RefundNo", refundno));
            }
            if (!string.IsNullOrEmpty(orderno))
            {
                whereSql.Append(" And OrderNo=@OrderNo ");
                paramers.Add(new MySqlParameter("@OrderNo", orderno));
            }

            if (!string.IsNullOrEmpty(payOrderId))
            {
                whereSql.Append(" And PayOrderId=@PayOrderId ");
                paramers.Add(new MySqlParameter("@PayOrderId", payOrderId));
            }
            if (payTarget.HasValue && payTarget.Value > 0)
            {
                whereSql.Append(" And PayTarget=@PayTarget ");
                paramers.Add(new MySqlParameter("@PayTarget", payTarget.Value));
            }

            if (channel != null)
            {
                string channelList = "'" + string.Join("','", channel) + "'";
                string cahnnelStr = " And Channel  in(" + channelList + ")";
                whereSql.Append(cahnnelStr);
            }
            if (refundType > 0)
            {
                whereSql.Append(" And RefundType=@RefundType ");
                paramers.Add(new MySqlParameter("@RefundType", refundType));
            }
            if (!string.IsNullOrEmpty(refundTransaction))
            {

                whereSql.Append(" And RefundTransactionId=@RefundTransactionId ");
                paramers.Add(new MySqlParameter("@RefundTransactionId", refundTransaction));
            }

            if (!string.IsNullOrEmpty(startCreateTime))
            {
                DateTime beginTime = DateTime.Now;
                if (DateTime.TryParse(startCreateTime, out beginTime))
                {
                    whereSql.Append(" And CreateTime>=@startCreateTime ");
                    paramers.Add(new MySqlParameter("@startCreateTime", beginTime));
                }
            }
            if (!string.IsNullOrEmpty(endCreateTime))
            {
                DateTime endTime = DateTime.Now;
                if (DateTime.TryParse(endCreateTime, out endTime))
                {
                    whereSql.Append(" And CreateTime<=@endCreateTime ");
                    paramers.Add(new MySqlParameter("@endCreateTime", endTime));
                }
            }
            whereSql.Append(" And State= 3");
            using (var context = CreateContext())
            {
                string sql = @" select sum(RefundAmount) SumRefundAmount  from refundorder " + whereSql.ToString();

                var refundAmountResult = context.Database.SqlQueryRaw<decimal?>(sql, paramers.ToArray()).ToList().FirstOrDefault();
                return Convert.ToDecimal(refundAmountResult);
            }
        }

        /// <summary>
        /// 根据支付单号获取退款单列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="orderIds"></param>
        /// <returns></returns>
        public List<RefundOrder> GetListByOrderIds(List<string> orderIds)
        {
            using (var context = CreateContext())
            {
                var dbSet = context.EntitySet;
                IQueryable<RefundOrder> iQueryable = dbSet.Where(x => orderIds.Contains(x.PayOrderId));
                return iQueryable.OrderByDescending(o => o.CreateTime).ToList();
            }
        }
    }
}
