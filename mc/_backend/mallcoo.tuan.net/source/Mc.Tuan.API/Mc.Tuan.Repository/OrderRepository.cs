using Mc.Mall.Enum;
using Mc.Tuan.BaseRepository.Ado;
using Mc.Tuan.Entity;
using Mc.Tuan.Entity.TaskModel;
using Mc.Tuan.Entity.ViewModels;
using Mc.Tuan.Enum;
using Mc.Tuan.Repository.Abstract;
using Mc.Tuan.Util;
using System.Text;


namespace Mc.Tuan.Repository
{
    using Dapper;
    using System.Drawing.Printing;

    [DependencyIoc(typeof(IOrderRepository))]
    public class OrderRepository : /*EFRepositoryBase<Order, OrderConfig>,*/ IOrderRepository
    {
        static string _selectById;
        static string _selectUserOrders;
        static string _selectUserOrdersCreateTime;
        static string _selectUserOrdersSortById;
        static string _selectUserOrdersCutId;
        static string _selectAll;
        static string _selectUserWxMinOrdersSortById;
        static string _selectUserWxMinOrdersCutId;

        static OrderRepository()
        {
            var type = typeof(Order);
            var _orderColumns = AdoTypeHelper.GetMySqlColumns(type);
            _selectById = AdoTypeHelper.GetBySql(type, nameof(Order.ID), _orderColumns);
            _selectUserOrders = $"select {_orderColumns} from {AdoTypeHelper.GetTableName(type)} where {AdoTypeHelper.GetMySqlColumnNameEqualValue(nameof(Order.MallId))} and {AdoTypeHelper.GetMySqlColumnNameEqualValue(nameof(Order.UserId))} order by {AdoTypeHelper.GetMySqlColumnName(nameof(Order.CreateTimestamp))} desc limit 0,{AdoTypeHelper.GetMySqlParmeterName("count")}";
            _selectUserOrdersCreateTime = $"select {_orderColumns} from {AdoTypeHelper.GetTableName(type)} where {AdoTypeHelper.GetMySqlColumnNameEqualValue(nameof(Order.MallId))} and {AdoTypeHelper.GetMySqlColumnNameEqualValue(nameof(Order.UserId))} and {AdoTypeHelper.GetMySqlCondition(nameof(Order.CreateTimestamp), AdoTypeHelper.LessThanCompare)} order by {AdoTypeHelper.GetMySqlColumnName(nameof(Order.CreateTimestamp))} desc limit 0,{AdoTypeHelper.GetMySqlParmeterName("count")}";
            _selectAll = $"select {_orderColumns} from {AdoTypeHelper.GetTableName(type)} ";
            _selectUserOrdersSortById = $"select {_orderColumns} from {AdoTypeHelper.GetTableName(type)} where {AdoTypeHelper.GetMySqlColumnNameEqualValue(nameof(Order.MallId))} and {AdoTypeHelper.GetMySqlColumnNameEqualValue(nameof(Order.UserId))}  and {AdoTypeHelper.GetMySqlColumnNameEqualValue(nameof(Order.UsedScore))} " + "{0}" + $" order by {AdoTypeHelper.GetMySqlColumnName(nameof(Order.ID))} desc limit {AdoTypeHelper.GetMySqlParmeterName("count")}";
            _selectUserOrdersCutId = $"select {_orderColumns} from {AdoTypeHelper.GetTableName(type)} where {AdoTypeHelper.GetMySqlColumnNameEqualValue(nameof(Order.MallId))} and {AdoTypeHelper.GetMySqlColumnNameEqualValue(nameof(Order.UserId))} and {AdoTypeHelper.GetMySqlCondition(nameof(Order.ID), AdoTypeHelper.LessThanCompare)}  and {AdoTypeHelper.GetMySqlColumnNameEqualValue(nameof(Order.UsedScore))}  " + "{0}" + $" order by {AdoTypeHelper.GetMySqlColumnName(nameof(Order.ID))} desc limit {AdoTypeHelper.GetMySqlParmeterName("count")}";

            _selectUserWxMinOrdersSortById = $"select {_orderColumns} from {AdoTypeHelper.GetTableName(type)} where {AdoTypeHelper.GetMySqlColumnNameEqualValue(nameof(Order.MallId))} and {AdoTypeHelper.GetMySqlColumnNameEqualValue(nameof(Order.UserId))} " + "{0}" + $" order by {AdoTypeHelper.GetMySqlColumnName(nameof(Order.ID))} desc limit {AdoTypeHelper.GetMySqlParmeterName("count")}";
            _selectUserWxMinOrdersCutId = $"select {_orderColumns} from {AdoTypeHelper.GetTableName(type)} where {AdoTypeHelper.GetMySqlColumnNameEqualValue(nameof(Order.MallId))} and {AdoTypeHelper.GetMySqlColumnNameEqualValue(nameof(Order.UserId))} and {AdoTypeHelper.GetMySqlCondition(nameof(Order.ID), AdoTypeHelper.LessThanCompare)}  " + "{0}" + $" order by {AdoTypeHelper.GetMySqlColumnName(nameof(Order.ID))} desc limit {AdoTypeHelper.GetMySqlParmeterName("count")}";


        }

        public Order GetOrder(string id)
        {
            if (string.IsNullOrEmpty(id))
                return null;
            using (var con = ConnectionFactory.CreateConnection())
            {
                return con.QueryFirstOrDefault<Order>(_selectById, new { ID = id });
            }
        }

        public async Task<Order> GetOrderAsync(string id)
        {
            if (string.IsNullOrEmpty(id))
                return null;
            using (var con = ConnectionFactory.CreateConnection())
            {
                return await con.QueryFirstOrDefaultAsync<Order>(_selectById, new { ID = id });
            }

            //using (var context = CreateContext())
            //{
            //    return await context.EntitySet.FirstOrDefaultAsync(o => o.ID == id);
            //}
        }

        public async Task<List<Order>> GetUserOrdersAsync(long mallId, long userId, int count, long lastCreateTimestamp)
        {
            IEnumerable<Order> orders = null;
            var par = new { MallId = mallId, UserId = userId, CreateTimestamp = lastCreateTimestamp, count };
            using (var con = ConnectionFactory.CreateConnection())
            {
                if (lastCreateTimestamp > 0)
                    orders = await con.QueryAsync<Order>(_selectUserOrdersCreateTime, par);
                else
                    orders = await con.QueryAsync<Order>(_selectUserOrders, par);
            }
            return orders?.ToList();

            //using (var context = CreateContext())
            //{
            //    var query = context.EntitySet.Where(o => o.MallId == mallId && o.UserId == userId);
            //    if (lastCreateTimestamp > 0)
            //    {
            //        query = query.Where(o => o.CreateTimestamp < lastCreateTimestamp);
            //    }
            //    return await query.OrderByDescending(o => o.CreateTimestamp).Take(count).AsNoTracking().ToListAsync().ConfigureAwait(false);
            //}
        }


        public async Task<List<Order>> GetUserOrdersSortByIdAsync(long mallId, long userId, int count, string cutId, List<OrderStatus> orderstatus, int pageIndex, bool isWxMin)
        {
            IEnumerable<Order> orders = null;
            var par = new { MallId = mallId, UserId = userId, ID = cutId, count, LimitCount = (pageIndex - 1) * count, PageSize = count, UsedScore = 0 };
            string querySql = "";
            string orderConditionSql = "";
            if (orderstatus.Count > 0)
            {
                orderConditionSql = " and OrderStatus in ( " + string.Join(",", orderstatus.Cast<int>()) + "  )    ";
            }
            //小程序里
            if (isWxMin)
            {
                if (string.IsNullOrEmpty(cutId))
                {
                    querySql = string.Format(_selectUserWxMinOrdersSortById, orderConditionSql);
                }
                else
                {
                    querySql = string.Format(_selectUserWxMinOrdersCutId, orderConditionSql);
                }
            }
            else
            {
                //拼团仅在小程序内展示，添加团购状态筛选
                List<TuanType> tuanTypeList = new List<TuanType>();

                tuanTypeList.Add(TuanType.Common);
                tuanTypeList.Add(TuanType.Flash);

                orderConditionSql += " and TuanType in ( " + string.Join(",", tuanTypeList.Cast<int>()) + "  )    ";
                if (string.IsNullOrEmpty(cutId))
                {
                    querySql = string.Format(_selectUserOrdersSortById, orderConditionSql);
                }
                else
                {
                    querySql = string.Format(_selectUserOrdersCutId, orderConditionSql);
                }
            }
            using (var con = ConnectionFactory.CreateConnection())
            {
                orders = await con.QueryAsync<Order>(querySql, par);
            }
            return orders?.ToList();
        }

        /// <summary>
        /// 通过条件查询用户订单信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <param name="count"></param>
        /// <param name="cutId"></param>
        /// <returns></returns>
        public async Task<List<Order>> GetUserOrders(long mallId, long userId, string cutId, List<TuanOffer> tuans, List<OrderStatus> orderstatus, int count = 10)
        {
            var result = new List<Order>();

            StringBuilder sb = new StringBuilder();
            sb.Append(_selectAll);
            sb.Append(" where MallId=@MallId and UserId=@UserId ");
            if (!string.IsNullOrEmpty(cutId))
            {
                sb.Append(" and ID< @ID ");
            }

            if (tuans != null && tuans.Count > 0)
            {
                sb.Append(" and TuanId in (" + string.Join(",", tuans.Select(l => l.ID)) + ") ");
            }

            if (orderstatus != null && orderstatus.Count > 0)
            {
                sb.Append(" and OrderStatus in ( " + string.Join(",", orderstatus.Cast<int>()) + "  )    ");
            }

            sb.Append(" order by ID  DESC limit @Count ");

            DynamicParameters paras = new DynamicParameters();
            paras.Add("MallId", mallId);
            paras.Add("UserId", userId);
            paras.Add("Count", count);
            paras.Add("ID", cutId);

            using (var con = ConnectionFactory.CreateConnection())
            {
                result = (await con.QueryAsync<Order>(sb.ToString(), paras)).ToList();
                return result;
            }
        }

        public async Task<List<OrderViewModel>> GetOrdersByQueryExportModel(OrderQueryModel model, int pageIndex, int limit)
        {
            //var sql = new StringBuilder(_selectAll);
            var sql = new StringBuilder("SELECT t.*,o.ID as OrderItemId,o.OrderPayNumber as OrderPayNumber,o.RefundStatus as RefundStatus,o.ItemCash ItemCash,o.ItemScore ItemScore FROM `order` t join orderitem o on t.ID = o.OrderId");
            DynamicParameters paras = new DynamicParameters();
            sql.Append(" and t.MallId=@MallId ");
            paras.Add("@MallId", model.MallId);
            if (model.BeginCreateTime.HasValue)
            {
                sql.Append(" and t.CreateTime >=@StartCreateTime ");
                paras.Add("@StartCreateTime", model.BeginCreateTime.Value);
            }
            if (model.EndCreateTime.HasValue)
            {
                sql.Append(" and t.CreateTime <@EndCreateTime ");
                paras.Add("@EndCreateTime", model.EndCreateTime.Value.AddDays(1));
            }
            if (model.BeginPayTime.HasValue)
            {
                sql.Append(" and t.PayTime >=@BeginPayTime ");
                paras.Add("@BeginPayTime", model.BeginPayTime.Value);
            }
            if (model.EndPayTime.HasValue)
            {
                sql.Append(" and t.PayTime <@EndPayTime ");
                paras.Add("@EndPayTime", model.EndPayTime.Value.AddDays(1));
            }
            if (!string.IsNullOrWhiteSpace(model.Id))
            {
                sql.Append(" and t.Id like @Id ");
                paras.Add("@Id", $"%{model.Id}%");
            }
            if (!string.IsNullOrWhiteSpace(model.TuanId))
            {
                sql.Append(" and t.TuanId = @TuanId ");
                paras.Add("@TuanId", model.TuanId);
            }
            if (!string.IsNullOrEmpty(model.PayType))
            {
                int pt = int.Parse(model.PayType);
                sql.Append(" and t.PayChannel = @PayChannel ");
                paras.Add("@PayChannel", pt);
            }
            if (!string.IsNullOrEmpty(model.Keyword))
            {
                sql.Append(" and t.UserMobile like @UserMobile ");
                paras.Add("@UserMobile", $"%{model.Keyword}%");
            }
            if (!string.IsNullOrEmpty(model.OrderName))
            {
                sql.Append(" and t.TuanName like @TuanName ");
                paras.Add("@TuanName", $"%{model.OrderName}%");
            }
            if (!string.IsNullOrEmpty(model.TuanType))
            {
                TuanType tt = (TuanType)int.Parse(model.TuanType);
                sql.Append(" and t.TuanType = @TuanType ");
                paras.Add("@TuanType", tt);
            }
            if (!string.IsNullOrWhiteSpace(model.OrderStatus))
            {
                OrderStatus os = (OrderStatus)int.Parse(model.OrderStatus);
                List<int> oss = new List<int> { (int)os };
                switch (os)
                {
                    case OrderStatus.Created:
                        break;
                    case OrderStatus.UserCanceled:
                        oss.Add((int)OrderStatus.Expire);
                        break;
                    case OrderStatus.Payed:
                        oss.Add((int)OrderStatus.WaitDelivery);
                        oss.Add((int)OrderStatus.Deliveried);
                        oss.Add((int)OrderStatus.DeliveryFailed);
                        break;
                    default:
                        break;
                }
                sql.Append($" and t.OrderStatus in ({string.Join(",", oss)}) ");
            }

            if (!string.IsNullOrEmpty(model.GroupStatus))
            {
                GroupStatus gs = (GroupStatus)int.Parse(model.GroupStatus);
                List<int> gss = new List<int> { (int)gs };
                switch (gs)
                {
                    case GroupStatus.SpellSuccess:
                        gss.Add((int)GroupStatus.SpellSuccess);
                        break;
                    case GroupStatus.SpellFailed:
                        gss.Add((int)GroupStatus.SpellFailed);
                        break;
                    case GroupStatus.Spelling:
                        gss.Add((int)GroupStatus.Spelling);
                        gss.Add((int)GroupStatus.WaitOpen);
                        break;
                    default:
                        break;
                }
                sql.Append($" and t.GroupStatus in ({string.Join(",", gss)}) ");
            }
            if (!string.IsNullOrEmpty(model.ScoreStatus))
            {
                OrderResourceStatus ss = (OrderResourceStatus)int.Parse(model.ScoreStatus);
                sql.Append(" and t.ScoreStatus = @ScoreStatus ");
                paras.Add("@ScoreStatus", ss);
            }
            //活动id
            if (!string.IsNullOrEmpty(model.ActivityId))
            {
                long aid = long.Parse(model.ActivityId);

                string activityInfo = "#" + aid + "#";
                sql.Append(" and t.ActivityInfo like @ActivityId ");
                paras.Add("@ActivityId", $"%{activityInfo}%");
            }
            //拼团id
            if (!string.IsNullOrEmpty(model.GId))
            {
                long gid = long.Parse(model.GId);
                sql.Append(" and t.GroupId = @GroupId ");
                paras.Add("@GroupId", gid);
            }
            //用户id
            if (!string.IsNullOrEmpty(model.UserId))
            {
                long uid = long.Parse(model.UserId);
                sql.Append(" and t.UserId = @UserId ");
                paras.Add("@UserId", uid);
            }
            //发券状态
            if (!string.IsNullOrEmpty(model.SendCouponStatus))
            {
                SendCouponStatus ss = (SendCouponStatus)int.Parse(model.SendCouponStatus);
                sql.Append(" and t.SendCouponStatus = @SendCouponStatus ");
                paras.Add("@SendCouponStatus", ss);
            }

            sql.Append(" ORDER BY t.`CreateTime`  DESC limit  @Skip,@Limit ");
            paras.Add("@Limit", limit);
            paras.Add("@Skip", pageIndex * limit);
            using (var con = ConnectionFactory.CreateConnection())
            {
                return (await con.QueryAsync<OrderViewModel>(sql.ToString(), paras)).ToList();
            }
        }

        public async Task<List<OrderViewModel>> GetOrdersByQueryModel(OrderQueryModel model, int pageIndex, int limit)
        {
            var sql = new StringBuilder(_selectAll);
            DynamicParameters paras = new DynamicParameters();
            sql.Append(" where MallId=@MallId ");
            paras.Add("@MallId", model.MallId);
            if (model.BeginCreateTime.HasValue)
            {
                sql.Append(" and CreateTime >=@StartCreateTime ");
                paras.Add("@StartCreateTime", model.BeginCreateTime.Value);
            }
            if (model.EndCreateTime.HasValue)
            {
                sql.Append(" and CreateTime <@EndCreateTime ");
                paras.Add("@EndCreateTime", model.EndCreateTime.Value.AddDays(1));
            }
            if (model.BeginPayTime.HasValue)
            {
                sql.Append(" and PayTime >=@BeginPayTime ");
                paras.Add("@BeginPayTime", model.BeginPayTime.Value);
            }
            if (model.EndPayTime.HasValue)
            {
                sql.Append(" and PayTime <@EndPayTime ");
                paras.Add("@EndPayTime", model.EndPayTime.Value.AddDays(1));
            }
            if (!string.IsNullOrWhiteSpace(model.Id))
            {
                sql.Append(" and Id like @Id ");
                paras.Add("@Id", $"%{model.Id}%");
            }
            if (!string.IsNullOrWhiteSpace(model.TuanId))
            {
                sql.Append(" and TuanId = @TuanId ");
                paras.Add("@TuanId", model.TuanId);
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
            if (!string.IsNullOrWhiteSpace(model.OrderStatus))
            {
                OrderStatus os = (OrderStatus)int.Parse(model.OrderStatus);
                List<int> oss = new List<int> { (int)os };
                switch (os)
                {
                    case OrderStatus.Created:
                        break;
                    case OrderStatus.UserCanceled:
                        oss.Add((int)OrderStatus.Expire);
                        break;
                    case OrderStatus.Payed:
                        oss.Add((int)OrderStatus.WaitDelivery);
                        oss.Add((int)OrderStatus.Deliveried);
                        oss.Add((int)OrderStatus.DeliveryFailed);
                        break;
                    default:
                        break;
                }
                sql.Append($" and OrderStatus in ({string.Join(",", oss)}) ");
            }

            if (!string.IsNullOrEmpty(model.GroupStatus))
            {
                GroupStatus gs = (GroupStatus)int.Parse(model.GroupStatus);
                List<int> gss = new List<int> { (int)gs };
                switch (gs)
                {
                    case GroupStatus.SpellSuccess:
                        gss.Add((int)GroupStatus.SpellSuccess);
                        break;
                    case GroupStatus.SpellFailed:
                        gss.Add((int)GroupStatus.SpellFailed);
                        break;
                    case GroupStatus.Spelling:
                        gss.Add((int)GroupStatus.Spelling);
                        gss.Add((int)GroupStatus.WaitOpen);
                        break;
                    default:
                        break;
                }
                sql.Append($" and GroupStatus in ({string.Join(",", gss)}) ");
            }
            if (!string.IsNullOrEmpty(model.ScoreStatus))
            {
                OrderResourceStatus ss = (OrderResourceStatus)int.Parse(model.ScoreStatus);
                sql.Append(" and ScoreStatus = @ScoreStatus ");
                paras.Add("@ScoreStatus", ss);
            }
            //活动id
            if (!string.IsNullOrEmpty(model.ActivityId))
            {
                long aid = long.Parse(model.ActivityId);

                string activityInfo = "#" + aid + "#";
                sql.Append(" and ActivityInfo like @ActivityId ");
                paras.Add("@ActivityId", $"%{activityInfo}%");
            }
            //拼团id
            if (!string.IsNullOrEmpty(model.GId))
            {
                long gid = long.Parse(model.GId);
                sql.Append(" and GroupId = @GroupId ");
                paras.Add("@GroupId", gid);
            }
            //用户id
            if (!string.IsNullOrEmpty(model.UserId))
            {
                long uid = long.Parse(model.UserId);
                sql.Append(" and UserId = @UserId ");
                paras.Add("@UserId", uid);
            }
            //发券状态
            if (!string.IsNullOrEmpty(model.SendCouponStatus))
            {
                SendCouponStatus ss = (SendCouponStatus)int.Parse(model.SendCouponStatus);
                sql.Append(" and SendCouponStatus = @SendCouponStatus ");
                paras.Add("@SendCouponStatus", ss);
            }

            sql.Append(" ORDER BY `CreateTime`  DESC limit  @Skip,@Limit ");
            paras.Add("@Limit", limit);
            paras.Add("@Skip", pageIndex * limit);
            using (var con = ConnectionFactory.CreateConnection())
            {
                return (await con.QueryAsync<OrderViewModel>(sql.ToString(), paras)).ToList();
            }
        }



        /// <summary>
        /// 获取拼团下所有支付订单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tuanId"></param>
        /// <param name="groupId"></param>
        /// <param name="orderIdList"></param>
        /// <returns></returns>
        public List<Order> GetGroupOrder(long mallId, long tuanId, long groupId, List<string> orderIdList)
        {
            var result = new List<Order>();

            if (mallId <= 0 || tuanId <= 0 || groupId <= 0)
                return result;
            StringBuilder sb = new StringBuilder();
            sb.Append(_selectAll);
            sb.Append(" where  MallId=@MallId  ");
            if (tuanId > 0)
            {
                sb.Append(" and TuanId = @TuanId ");
            }
            if (groupId > 0)
            {
                sb.Append(" and GroupId = @GroupId ");
            }

            List<int> oss = new List<int>();
            oss.Add((int)OrderStatus.Payed);
            oss.Add((int)OrderStatus.Created);
            oss.Add((int)OrderStatus.Paying);
            sb.Append($" and OrderStatus in ({string.Join(",", oss)}) ");

            sb.Append(" order by ID  ");

            DynamicParameters paras = new DynamicParameters();
            paras.Add("MallId", mallId);
            paras.Add("TuanId", tuanId);
            paras.Add("GroupId", groupId);

            using (var con = ConnectionFactory.CreateConnection())
            {
                result = con.Query<Order>(sb.ToString(), paras).ToList();
                return result;
            }
        }

        /// <summary>
        /// 通过条件查询用户订单信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <param name="count"></param>
        /// <param name="cutId"></param>
        /// <returns></returns>
        public async Task<List<Order>> GetUserOrdersByCreateTime(long mallId, long userId, List<long> tuanIds, List<OrderStatus> orderstatus, DateTime beginCreateTime, DateTime endCreateTime)
        {
            var result = new List<Order>();

            StringBuilder sb = new StringBuilder();
            sb.Append(_selectAll);
            sb.Append(" where MallId=@MallId and UserId=@UserId ");

            if (tuanIds != null && tuanIds.Count > 0)
            {
                sb.Append(" and TuanId in (" + string.Join(",", tuanIds) + ") ");
            }

            if (orderstatus != null && orderstatus.Count > 0)
            {
                sb.Append(" and OrderStatus in ( " + string.Join(",", orderstatus.Cast<int>()) + "  )    ");
            }

            DynamicParameters paras = new DynamicParameters();
            paras.Add("MallId", mallId);
            paras.Add("UserId", userId);

            sb.Append(" and CreateTime >=@StartCreateTime ");
            paras.Add("@StartCreateTime", beginCreateTime);

            sb.Append(" and CreateTime <@EndCreateTime ");
            paras.Add("@EndCreateTime", endCreateTime);

            sb.Append(" order by ID ");

            using (var con = ConnectionFactory.CreateConnection())
            {
                result = (await con.QueryAsync<Order>(sb.ToString(), paras)).ToList();
                return result;
            }
        }

        /// <summary>
        /// 查询商场订单列表
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="startTime">支付开始时间</param>
        /// <param name="endTime">支付结束时间</param>
        /// <param name="pageingID">倒序-分页ID最小值</param>
        /// <param name="pageSize">每页查询数量</param>
        /// <returns></returns>
        public async Task<List<MallOrderListViewModel>> GetMallOrderListAsync(List<long> mallIdList, DateTime? startTime, DateTime? endTime, string pageingID,long tuanID,string orderId,string orderItemId, int pageSize = 20)
        {
            var result = new List<MallOrderListViewModel>();
            var sql = new StringBuilder("select o.MallId,o.TuanId,od.TuanName,o.OrderId,o.ID,od.PayTime,o.UserMobile,o.UserName,o.NickName,o.ItemCash,o.ItemScore,o.OrderStatus,o.CashPayStatus,o.RefundOrderId,o.RefundTime from orderitem o left join `order` od on o.OrderId = od.ID");
            DynamicParameters paras = new DynamicParameters();
            if(mallIdList.Count> 1)
            {
                sql.Append($" where (");
                var index = 0;
                foreach(var mallId in mallIdList)
                {
                    if (index != 0)
                    {
                        sql.Append($" or");
                    }
                    sql.Append($" o.MallId ={mallId} ");                    
                    index++;
                }
                sql.Append($" )");
            }
            else
            {
                sql.Append($" where o.MallId = {mallIdList[0]}");
            }
            //sql.Append($" where o.MallId in({string.Join(",", mallIdList)})"); //很慢
            if (!string.IsNullOrEmpty(orderId))
            {
                sql.Append(" and o.OrderId = @orderId ");
                paras.Add("@orderId", $"{orderId}");
            }
            if (!string.IsNullOrEmpty(orderItemId))
            {
                sql.Append(" and o.id = @orderItemId ");
                paras.Add("@orderItemId", $"{orderItemId}");
            }
            if (startTime != null && startTime.HasValue)
            {
                sql.Append(" and o.PayTime >=@startTime ");
                paras.Add("@startTime", startTime.Value);
            }
            if (endTime != null && endTime.HasValue)
            {
                sql.Append(" and o.PayTime <@endTime ");
                paras.Add("@endTime", endTime.Value);
            }
            if (tuanID > 0)
            {
                sql.Append($" and o.TuanId  = {tuanID} ");
            }
            if (!string.IsNullOrEmpty(pageingID) && pageingID != "0")
            {
                sql.Append(" and o.ID < @pageingID ");
                paras.Add("@pageingID", pageingID);
            }
            sql.Append(" ORDER BY o.ID  DESC limit @Limit ");
            paras.Add("@Limit", pageSize);
            using (var con = ConnectionFactory.CreateConnection())
            {
                result = (await con.QueryAsync<MallOrderListViewModel>(sql.ToString(), paras)).ToList();
                return result;
            }
        }

        public async Task<List<RefundOrder>> GetMallRefundOrderListAsync(List<long> mallIdList, DateTime? startTime, DateTime? endTime, string pageingID, long tuanID, string orderId, int pageSize = 20)
        {
            var result = new List<RefundOrder>();
            var sql = new StringBuilder("select o.ID from refundorder o ");
            DynamicParameters paras = new DynamicParameters();
            if (mallIdList.Count > 1)
            {
                sql.Append($" where (");
                var index = 0;
                foreach (var mallId in mallIdList)
                {
                    if (index != 0)
                    {
                        sql.Append($" or");
                    }
                    sql.Append($" o.MallId ={mallId} ");
                    index++;
                }
                sql.Append($" )");
            }
            else
            {
                sql.Append($" where o.MallId = {mallIdList[0]}");
            }
            if (startTime != null && startTime.HasValue)
            {
                sql.Append(" and o.RefundTime >=@startTime ");
                paras.Add("@startTime", startTime.Value);
            }
            if (endTime != null && endTime.HasValue)
            {
                sql.Append(" and o.RefundTime <@endTime ");
                paras.Add("@endTime", endTime.Value);
            }
            if (tuanID > 0)
            {
                sql.Append($" and o.TuanId  = {tuanID} ");
            }
            if (!string.IsNullOrEmpty(orderId))
            {
                sql.Append(" and o.OrderId = @orderId ");
                paras.Add("@orderId", $"{orderId}");
            }
            if (!string.IsNullOrEmpty(pageingID) && pageingID != "0")
            {
                sql.Append(" and o.ID < @pageingID ");
                paras.Add("@pageingID", pageingID);
            }
            sql.Append(" ORDER BY o.ID  DESC limit @Limit ");
            paras.Add("@Limit", pageSize);
            using (var con = ConnectionFactory.CreateConnection())
            {
                result = (await con.QueryAsync<RefundOrder>(sql.ToString(), paras)).ToList();
                return result;
            }
        }


        public async Task<List<MallOrderListViewModel>> GetMallOrderListByRefundIdAsync(List<string> refundIdList)
        {
            var result = new List<MallOrderListViewModel>();
            var sql = new StringBuilder("select o.MallId,o.TuanId,od.TuanName,o.OrderId,o.ID,od.PayTime,o.UserMobile,o.UserName,o.NickName,o.ItemCash,o.ItemScore,o.OrderStatus,o.CashPayStatus,o.RefundOrderId,o.RefundTime from orderitem o left join `order` od on o.OrderId = od.ID");
            DynamicParameters paras = new DynamicParameters();
            if (refundIdList.Count > 1)
            {
               // sql.Append($" where o.RefundOrderId in {refundIdList}");

                sql.Append($" where (");
                var index = 0;
                foreach (var mallId in refundIdList)
                {
                    if (index != 0)
                    {
                        sql.Append($" or");
                    }
                    sql.Append($" o.RefundOrderId ='{mallId}' ");
                    index++;
                }
                sql.Append($" )");
            }
            else
            {
                sql.Append($" where o.RefundOrderId = '{refundIdList[0]}'");
            }
            sql.Append(" ORDER BY o.ID  DESC");          
            using (var con = ConnectionFactory.CreateConnection())
            {
                result = (await con.QueryAsync<MallOrderListViewModel>(sql.ToString(), paras)).ToList();
                return result;
            }
        }
    }
}
