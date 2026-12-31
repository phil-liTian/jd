using Mc.Mall.Enum;
using Mc.Tuan.BaseRepository.Ado;
using Mc.Tuan.Entity;
using Mc.Tuan.Entity.TaskModel;
using Mc.Tuan.Entity.ViewModels;
using Mc.Tuan.Enum;
using Mc.Tuan.Repository.Abstract;
using System.Text;

namespace Mc.Tuan.Repository
{
    using Dapper;
    using Mc.Tuan.Util;

    [DependencyIoc(typeof(IRefundOrderRepository))]
    public class RefundOrderRepository : /*EFRepositoryBase<RefundOrder, RefundOrderConfig>,*/ IRefundOrderRepository
    {
        static string _getById;
        static string _getByRefundNumber;
        static string _deleteRefundOrder;
        static string _selectAll;

        static string _getByMallIdOrderId;

        static string _getByMallIdAndOrderIds;

        /// <summary>
        /// 获取统计个数
        /// </summary>
        static string _getStatisticsCount;
        static RefundOrderRepository()
        {
            var type = typeof(RefundOrder);
            string columns = AdoTypeHelper.GetMySqlColumns(type);
            _getById = AdoTypeHelper.GetBySql(type, nameof(RefundOrder.ID), columns);
            _getByRefundNumber = AdoTypeHelper.GetBySql(type, nameof(RefundOrder.RefundNumber), columns);
            _selectAll = $"select {columns} from {AdoTypeHelper.GetTableName(type)}  ";
            _deleteRefundOrder = $"delete from {AdoTypeHelper.GetTableName(type)} where {AdoTypeHelper.GetMySqlColumnNameEqualValue(nameof(RefundOrder.ID))}";
            _getByMallIdOrderId = $"select {columns} from {AdoTypeHelper.GetTableName(type)} where {AdoTypeHelper.GetMySqlColumnNameEqualValue(nameof(RefundOrder.MallId))} and {AdoTypeHelper.GetMySqlColumnNameEqualValue(nameof(RefundOrder.OrderId))} ";

            _getByMallIdAndOrderIds = $"select {columns} from {AdoTypeHelper.GetTableName(type)} where {AdoTypeHelper.GetMySqlColumnNameEqualValue(nameof(RefundOrder.MallId))} and {AdoTypeHelper.GetMySqlCondition(nameof(RefundOrder.OrderId), AdoTypeHelper.InCompare)} ";

            _getStatisticsCount = $"select count(*) from {AdoTypeHelper.GetTableName(type)}  ";
        }

        public RefundOrder GetRefundOrder(string id)
        {
            if (string.IsNullOrEmpty(id))
                return null;
            using (var con = ConnectionFactory.CreateConnection())
            {
                return con.QueryFirstOrDefault<RefundOrder>(_getById, new { ID = id });
            }
        }

        public async Task<RefundOrder> GetRefundOrderAsync(string id)
        {
            if (string.IsNullOrEmpty(id))
                return null;
            using (var con = ConnectionFactory.CreateConnection())
            {
                return await con.QueryFirstOrDefaultAsync<RefundOrder>(_getById, new { ID = id });
            }
        }

        public async Task<RefundOrder> GetRefundOrderByRefundNumberAsync(string refundNumber)
        {
            if (string.IsNullOrEmpty(refundNumber))
                return null;
            using (var con = ConnectionFactory.CreateConnection())
            {
                return await con.QueryFirstOrDefaultAsync<RefundOrder>(_getByRefundNumber, new { RefundNumber = refundNumber });
            }
        }

        public async Task<List<RefundOrderViewModel>> GetRefundOrdersByModel(RefundOrderQueryModel model, int pageIndex, int limit)
        {
            var sql=new StringBuilder(_selectAll);
            DynamicParameters paras=new DynamicParameters();
            sql.Append(" where MallId=@MallId ");
            paras.Add("@MallId",model.MallId);
            if (model.BeginCreateTime.HasValue)
            {
                sql.Append(" and ApplyTime >=@StartCreateTime ");
                paras.Add("@StartCreateTime", model.BeginCreateTime.Value);
            }
            if (model.EndCreateTime.HasValue)
            {
                sql.Append(" and ApplyTime <@EndCreateTime ");
                paras.Add("@EndCreateTime", model.EndCreateTime.Value);
            }
            if (model.BeginRefundTime.HasValue)
            {
                sql.Append(" and RefundTime >=@BeginRefundTime ");
                paras.Add("@BeginRefundTime", model.BeginRefundTime.Value);
            }
            if (model.EndRefundTime.HasValue)
            {
                sql.Append(" and RefundTime <@EndRefundTime ");
                paras.Add("@EndRefundTime", model.EndRefundTime.Value);
            }
            if (!string.IsNullOrWhiteSpace(model.Id))
            {
                sql.Append(" and Id like @Id ");
                paras.Add("@Id", $"%{model.Id}%");
            }
            if (!string.IsNullOrWhiteSpace(model.TuanId) )
            {
                sql.Append(" and TuanId = @TuanId ");
                paras.Add("@TuanId", model.TuanId);
            }

            //退状态
            if (!string.IsNullOrEmpty(model.OrderRefundStatus))
            {

                if (model.OrderRefundStatus.IndexOf('-') > 0)
                {
                    var scoreStatusValue = Convert.ToInt32(model.OrderRefundStatus.Split('-')[1]);
                    if (scoreStatusValue > 0)
                    {
                        var scorreStatus = (OrderResourceStatus)scoreStatusValue;
                        sql.Append(" and ScoreRefundStatus = @ScoreRefundStatus ");
                        paras.Add("@ScoreRefundStatus", scorreStatus);
                    }
                }
                else
                {
                    OrderRefundStatus ors = (OrderRefundStatus)int.Parse(model.OrderRefundStatus);
                    //退款成功表示积分和金额都已经退款成功了
                    if (ors == OrderRefundStatus.Refunded)
                    {
                        sql.Append(" and RefundStatus = @RefundStatus ");
                        paras.Add("@RefundStatus", ors);

                        List<OrderResourceStatus> ScoreRefundStatusList = new List<OrderResourceStatus>();
                        ScoreRefundStatusList.Add(OrderResourceStatus.Returned);
                        ScoreRefundStatusList.Add(OrderResourceStatus.None);

                        sql.Append(" and ScoreRefundStatus in (" + string.Join(",", ScoreRefundStatusList.Cast<int>()) +") ");                      
                    }
                    //等待退款  需要关联退款审核中、退款审核成功和积分退还中这三个状态
                    else if (ors == OrderRefundStatus.WaitRefund)
                    {
                        List<OrderRefundStatus> refundStatusList = new List<OrderRefundStatus>();
                        refundStatusList.Add(OrderRefundStatus.Auditing);
                        refundStatusList.Add(OrderRefundStatus.AuditSuccess);

                        sql.Append(" and ( RefundStatus in (" + string.Join(",", refundStatusList.Cast<int>()) + ")  OR ScoreRefundStatus= @ScoreRefundStatus)");
                        paras.Add("@RefundStatus", refundStatusList);
                        paras.Add("@ScoreRefundStatus", OrderResourceStatus.Returning);
                    }
                    else
                    {
                        sql.Append(" and RefundStatus = @RefundStatus ");
                        paras.Add("@RefundStatus", ors);
                    }
                }

            }
            if (!string.IsNullOrEmpty(model.PayType))
            {
                int pt = int.Parse(model.PayType);
                sql.Append(" and PayChannel = @PayChannel ");
                paras.Add("@PayChannel", pt);
            }
            if (!string.IsNullOrEmpty(model.Keyword))
            {
                sql.Append(" and UserMobile like @UserMobile ");
                paras.Add("@UserMobile", $"%{model.Keyword}%");
            }
            if (!string.IsNullOrEmpty(model.OrderName))
            {
                sql.Append(" and TuanName like @TuanName ");
                paras.Add("@TuanName", $"%{model.OrderName}%");
            }
            if (!string.IsNullOrEmpty(model.TuanType))
            {
                TuanType tt = (TuanType)int.Parse(model.TuanType);
                sql.Append(" and TuanType = @TuanType ");
                paras.Add("@TuanType", tt);
            }
            if (!string.IsNullOrEmpty(model.OrderId))
            {
                sql.Append(" and OrderId like @OrderId ");
                paras.Add("@OrderId", $"%{model.OrderId}%");
            }
            sql.Append(" ORDER BY `ApplyTime`  DESC  limit  @Skip,@Limit ");
            paras.Add("@Limit", limit);
            paras.Add("@Skip", pageIndex * limit);
            using (var con = ConnectionFactory.CreateConnection())
            {
                return (await con.QueryAsync<RefundOrderViewModel>(sql.ToString(), paras)).ToList();
            }
        }

        public async Task DeleteRefundOrder(string id)
        {
            using (var con = ConnectionFactory.CreateConnection())
            {
                await con.ExecuteAsync(_deleteRefundOrder, new { ID = id });
            }
        }

        /// <summary>
        /// 获取待审核数量
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<int> GetAudingCount(long mallID)
        {
            var sql = new StringBuilder(_getStatisticsCount);
            var paras = new DynamicParameters();
            sql.Append(" where MallId=@MallId ");
            paras.Add("@MallId", mallID);

            sql.Append(" and RefundStatus = @RefundStatus ");
            paras.Add("@RefundStatus", OrderRefundStatus.Auditing);

            using (var con = ConnectionFactory.CreateConnection())
            {
                var statisticsCount = (await con.QueryAsync<int>(sql.ToString(), paras)).ToList().FirstOrDefault();
                return statisticsCount;
            }
        }
        /// <summary>
        /// 根据订单号获取退款单
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public async Task<List<RefundOrder>> GetRefundOrderByMallIdOrderId(string orderId,long mallId)
        {
            IEnumerable<RefundOrder> refundOrders = null;

            if (string.IsNullOrEmpty(orderId))
                return null;
            using (var con = ConnectionFactory.CreateConnection())
            {
                refundOrders= await con.QueryAsync<RefundOrder>(_getByMallIdOrderId, new { OrderId = orderId, MallId= mallId });
            }
            return refundOrders?.ToList();
        }
        /// <summary>
        /// 根据mallId和订单号ids获取退款单
        /// </summary>
        /// <param name="orderIds"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<List<RefundOrder>> GetRefundOrderByMallIdAndOrderIds(IEnumerable<string> orderIds, long mallId)
        {
            IEnumerable<RefundOrder> refundOrders = null;

            if (orderIds==null || orderIds.Count()<=0)
                return null;
            using (var con = ConnectionFactory.CreateConnection())
            {
                refundOrders = await con.QueryAsync<RefundOrder>(_getByMallIdAndOrderIds, new { OrderId = orderIds, MallId = mallId });
            }
            return refundOrders?.ToList();
        }
    }
}
