using Dapper;
using Mc.PayCenter.BaseRepository.EntityFramework;
using Mc.PayCenter.Entity.OffLineModels;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using NPOI.SS.Formula.Functions;
using System.Text;

namespace Mc.PayCenter.Data.DorisRepositorys
{
    /// <summary>
    /// 消费积分表查询 - doris仓储
    /// </summary>
    [DependencyIoc(typeof(IOffLineConsumeOrderDorisRepository))]
    public class OffLineConsumeOrderDorisRepository : IOffLineConsumeOrderDorisRepository
    {
        Type type;
        public OffLineConsumeOrderDorisRepository()
        {
            type = typeof(OffLineConsumeOrder);
        }

        /// <summary>
        /// 获取最新的一条数据 - 监控告警使用
        /// </summary>
        /// <returns></returns>
        public async Task<OffLineConsumeOrder> GetLastUpdateOrder() 
        {
            StringBuilder sql = new StringBuilder();
            sql.Append($"SELECT `id`,`UpdateTime` FROM {type.Name.ToLower()} ORDER BY UpdateTime DESC LIMIT 1");

            IEnumerable<OffLineConsumeOrder> offLineConsumeOrders = null;
            using (var con = DorisConnection.CreateConnection())
            {
                offLineConsumeOrders = await con.QueryAsync<OffLineConsumeOrder>(sql.ToString(), null);
            }

            if (offLineConsumeOrders != null)
            {
                return offLineConsumeOrders.ToList().First(); 
            }
            return null;
        }

        /// <summary>
        /// 查询线下消费订单列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <param name="channelUserId"></param>
        /// <param name="shopId"></param>
        /// <param name="channelShopId"></param>
        /// <param name="shopName"></param>
        /// <param name="tradeNo"></param>
        /// <param name="status"></param>
        /// <param name="platformType"></param>
        /// <param name="productType"></param>
        /// <param name="tradeStartTime"></param>
        /// <param name="tradeEndTime"></param>
        /// <param name="createStartTime"></param>
        /// <param name="createEndTime"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        public async Task<Tuple<List<OffLineConsumeOrder>, long>> QueryConsumeOrderList(long mallId, string channelMallId, long userId, string channelUserId, long shopId, string channelShopId, string shopName, string tradeNo, string status, string platformType, string productType, string tradeStartTime, string tradeEndTime, string createStartTime, string createEndTime, string commitType, int pageSize, int pageIndex)
        {
            //取得查询条件
            QueryModel queryModel = GetSelectWhere(mallId, channelMallId, userId, channelUserId, shopId, channelShopId, shopName, tradeNo, status, platformType, productType, tradeStartTime, tradeEndTime, createStartTime, createEndTime, commitType);

            //获取总数量
            string sqlCount = $"SELECT COUNT(*) FROM {type.Name.ToLower()} " + queryModel.Sql;
            long count = 0;
            using (var con = DorisConnection.CreateConnection())
            {
                count = con.QuerySingle<long>(sql: sqlCount, param: queryModel.Paras);
            }
            //获取列表
            int skip = (pageIndex - 1) * pageSize;
            queryModel.Sql += $" order by ID desc limit {skip},{pageSize} ";
            queryModel.Sql = $"SELECT ID,PlatformType,PayChannel,MallId,ChannelMallId,Amount,TradeNo,ChannelUserId,UserId,ChannelShopId,ShopId,ShopName,ProductType,CommitType,Status,FailReason,TradeTime,CreateTime,UpdateTime,ConsumeItemId FROM {type.Name.ToLower()} " + queryModel.Sql;

            IEnumerable<OffLineConsumeOrder> offLineConsumeOrders = null;
            using (var con = DorisConnection.CreateConnection())
            {
                offLineConsumeOrders = await con.QueryAsync<OffLineConsumeOrder>(queryModel.Sql, queryModel.Paras);
            }

            if (offLineConsumeOrders == null)
            {
                return new Tuple<List<OffLineConsumeOrder>, long>(new List<OffLineConsumeOrder>(), count);
            }
            return new Tuple<List<OffLineConsumeOrder>, long>(offLineConsumeOrders.ToList(), count);
        }

        /// <summary>
        /// 汇总线下消费订单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <param name="channelUserId"></param>
        /// <param name="shopId"></param>
        /// <param name="channelShopId"></param>
        /// <param name="shopName"></param>
        /// <param name="tradeNo"></param>
        /// <param name="status"></param>
        /// <param name="platformType"></param>
        /// <param name="productType"></param>
        /// <param name="tradeStartTime"></param>
        /// <param name="tradeEndTime"></param>
        /// <param name="createStartTime"></param>
        /// <param name="createEndTime"></param>
        /// <returns></returns>
        public long CountConsumeOrder(long mallId, string channelMallId, long userId, string channelUserId, long shopId, string channelShopId, string shopName, string tradeNo, string status, string platformType, string productType, string tradeStartTime, string tradeEndTime, string createStartTime, string createEndTime, string commitType)
        {
            //取得查询条件
            QueryModel queryModel = GetSelectWhere(mallId, channelMallId, userId, channelUserId, shopId, channelShopId, shopName, tradeNo, status, platformType, productType, tradeStartTime, tradeEndTime, createStartTime, createEndTime, commitType);
            //获取总数量
            string sqlCount = $"SELECT COUNT(*) FROM {type.Name.ToLower()} " + queryModel.Sql;
            long count = 0;
            using (var con = DorisConnection.CreateConnection())
            {
                count = con.QuerySingle<long>(sql: sqlCount, param: queryModel.Paras);
            }
            return count;
        }

        /// <summary>
        /// 分页查询线下消费订单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <param name="channelUserId"></param>
        /// <param name="shopId"></param>
        /// <param name="channelShopId"></param>
        /// <param name="shopName"></param>
        /// <param name="tradeNo"></param>
        /// <param name="status"></param>
        /// <param name="platformType"></param>
        /// <param name="productType"></param>
        /// <param name="tradeStartTime"></param>
        /// <param name="tradeEndTime"></param>
        /// <param name="createStartTime"></param>
        /// <param name="createEndTime"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        public async Task<List<OffLineConsumeOrder>> PageConsumeOrder(long mallId, string channelMallId, long userId, string channelUserId, long shopId, string channelShopId, string shopName, string tradeNo, string status, string platformType, string productType, string tradeStartTime, string tradeEndTime, string createStartTime, string createEndTime, string commitType, int pageSize, int pageIndex)
        {
            //取得查询条件
            QueryModel queryModel = GetSelectWhere(mallId, channelMallId, userId, channelUserId, shopId, channelShopId, shopName, tradeNo, status, platformType, productType, tradeStartTime, tradeEndTime, createStartTime, createEndTime, commitType);
            //获取列表
            int skip = (pageIndex - 1) * pageSize;
            queryModel.Sql += $" order by ID desc limit {skip},{pageSize} ";
            queryModel.Sql = $"SELECT ID,PlatformType,PayChannel,MallId,ChannelMallId,Amount,TradeNo,ChannelUserId,UserId,ChannelShopId,ShopId,ShopName,ProductType,CommitType,Status,FailReason,TradeTime,CreateTime,UpdateTime,ConsumeItemId FROM {type.Name.ToLower()} " + queryModel.Sql;

            IEnumerable<OffLineConsumeOrder> offLineConsumeOrders = null;
            using (var con = DorisConnection.CreateConnection())
            {
                offLineConsumeOrders = await con.QueryAsync<OffLineConsumeOrder>(queryModel.Sql, queryModel.Paras);
            }

            if (offLineConsumeOrders == null)
            {
                return new List<OffLineConsumeOrder>();
            }
            return offLineConsumeOrders.ToList();
        }

        public QueryModel GetSelectWhere(long mallId, string channelMallId, long userId, string channelUserId, long shopId, string channelShopId, string shopName, string tradeNo, string status, string platformType, string productType, string tradeStartTime, string tradeEndTime, string createStartTime, string createEndTime, string commitType)
        {
            StringBuilder sql = new StringBuilder();
            DynamicParameters paras = new DynamicParameters();

            sql.Insert(0, " where ");
            sql.Append($" {nameof(OffLineConsumeOrder.MallId)} = @MallId");
            paras.Add("@MallId", mallId);

            if (!string.IsNullOrEmpty(channelMallId))
            {
                sql.Append($" and {nameof(OffLineConsumeOrder.ChannelMallId)} = @ChannelMallId");
                paras.Add("@ChannelMallId", channelMallId);
            }
            if (userId > 0)
            {
                sql.Append($" and {nameof(OffLineConsumeOrder.UserId)} = @UserId");
                paras.Add("@UserId", userId);
            }
            if (!string.IsNullOrEmpty(channelUserId))
            {
                sql.Append($" and {nameof(OffLineConsumeOrder.ChannelUserId)} = @ChannelUserId");
                paras.Add("@ChannelUserId", channelUserId);
            }

            if (!string.IsNullOrWhiteSpace(platformType))
            {
                sql.Append($" and {nameof(OffLineConsumeOrder.PlatformType)} = @PlatformType");
                paras.Add("@PlatformType", (OffLinePlatformType)int.Parse(platformType));
            }
            if (!string.IsNullOrWhiteSpace(productType))
            {
                sql.Append($" and {nameof(OffLineConsumeOrder.ProductType)} = @ProductType");
                paras.Add("@ProductType", (OffLineProductType)int.Parse(productType));
            }

            if (!string.IsNullOrWhiteSpace(tradeNo))
            {
                sql.Append($" and {nameof(OffLineConsumeOrder.TradeNo)} = @TradeNo");
                paras.Add("@TradeNo", tradeNo);
            }
            if (shopId > 0)
            {
                sql.Append($" and {nameof(OffLineConsumeOrder.ShopId)} = @ShopId");
                paras.Add("@ShopId", shopId);
            }
            if (!string.IsNullOrEmpty(channelShopId))
            {
                sql.Append($" and {nameof(OffLineConsumeOrder.ChannelShopId)} = @ChannelShopId");
                paras.Add("@ChannelShopId", channelShopId);
            }
            if (!string.IsNullOrEmpty(shopName))
            {
                sql.Append($" and {nameof(OffLineConsumeOrder.ShopName)} like '%{shopName}%'");
            }
            if (!string.IsNullOrEmpty(status))
            {
                sql.Append($" and {nameof(OffLineConsumeOrder.Status)} = @Status");
                paras.Add("@Status", (OffLineSyncStatus)int.Parse(status));
            }

            if (!string.IsNullOrEmpty(commitType))
            {
                sql.Append($" and {nameof(OffLineConsumeOrder.CommitType)} = @CommitType");
                paras.Add("@CommitType", (OffLineCommitType)int.Parse(commitType));
            }

            if (!string.IsNullOrEmpty(tradeStartTime))
            {
                DateTime beginTime = DateTime.MinValue;
                if (DateTime.TryParse(tradeStartTime, out beginTime))
                {
                    sql.Append($" and {nameof(OffLineConsumeOrder.TradeTime)} >= @TradeTimeStart");
                    paras.Add("@TradeTimeStart", beginTime);
                }
            }
            if (!string.IsNullOrEmpty(tradeEndTime))
            {
                DateTime endTime = DateTime.MinValue;
                if (DateTime.TryParse(tradeEndTime, out endTime))
                {
                    sql.Append($" and {nameof(OffLineConsumeOrder.TradeTime)} <= @TradeTimeEnd");
                    paras.Add("@TradeTimeEnd", endTime);
                }
            }
            if (!string.IsNullOrEmpty(createStartTime))
            {
                DateTime beginTime = DateTime.MinValue;
                if (DateTime.TryParse(createStartTime, out beginTime))
                {
                    sql.Append($" and {nameof(OffLineConsumeOrder.CreateTime)} >= @CreateTimeStart");
                    paras.Add("@CreateTimeStart", beginTime);
                }
            }
            if (!string.IsNullOrEmpty(createEndTime))
            {
                DateTime endTime = DateTime.MinValue;
                if (DateTime.TryParse(createEndTime, out endTime))
                {
                    sql.Append($" and {nameof(OffLineConsumeOrder.CreateTime)} <= @CreateTimeEnd");
                    paras.Add("@CreateTimeEnd", endTime);
                }
            }
            return new QueryModel(sql.ToString(), paras);
        }
    }

    /// <summary>
    /// 查询对象
    /// </summary>
    public class QueryModel
    {
        public QueryModel(string sql, DynamicParameters paras)
        {
            this.Sql = sql;
            this.Paras = paras;
        }

        /// <summary>
        /// sql语句
        /// </summary>
        public string Sql { get; set; }

        /// <summary>
        /// sql语句中的占位符的值
        /// </summary>
        public DynamicParameters Paras { get; set; }
    }
}
