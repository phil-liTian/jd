using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Mc.PayCenter.BaseRepository.EntityFramework;
using Mc.PayCenter.Data.MySqlRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Models;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(ITradeFlowRepository))]
    public class TradeFlowRepository:PayCenterRepositoryBase<TradeFlow>,ITradeFlowRepository
    {
        static string columns;
        static TradeFlowRepository()
        {
            columns = GetMySqlColumns(typeof(TradeFlow));
        }

        public async Task<long> CountAsync(SearchTradeFlowModel model)
        {
            DynamicParameters paramer;
            var sql = GetWhereSql(model, out paramer);
            using (var conn = new PayCenterConnection())
            {
                return await conn.CountAsync<TradeFlow>(sql, paramer);
            }
        }

        public async Task<IEnumerable<TradeFlow>> GetPage(SearchTradeFlowModel model, int pageSize, int pageIndex)
        {
            DynamicParameters paramer;
            var sql = GetWhereSql(model, out paramer);
            return await base.GetPage(columns, sql, "id", paramer, pageSize, pageIndex);
        }

        private string GetWhereSql(SearchTradeFlowModel entity,out DynamicParameters paramer)
        {
            var whereSb = new StringBuilder();
            paramer = new DynamicParameters();
            whereSb.Append(" MallId=@MallId ");
            paramer.Add("@MallID", entity.MallID);
            #region 拼接查询条件
            if (!string.IsNullOrEmpty(entity.ID))
            {
                whereSb.Append(" AND Id=@Id ");
                paramer.Add("@Id",entity.ID);
            }
            if (!string.IsNullOrEmpty(entity.PayOrderId))
            {
                whereSb.Append(" AND PayOrderId=@PayOrderId ");
                paramer.Add("@PayOrderId", entity.PayOrderId);
            }
            if (!string.IsNullOrEmpty(entity.Channel)&&entity.Channel!="0")
            {
                whereSb.Append(" And  FIND_IN_SET(PayChannel,@Channel) ");
                paramer.Add("@Channel", entity.Channel);
            }
            if (entity.PayTarget > 0)
            {
                whereSb.Append(" AND PayTarget=@PayTarget ");
                paramer.Add("@PayTarget", entity.PayTarget);
            }
            if(!string.IsNullOrEmpty(entity.TransactionId))
            {
                whereSb.Append(" AND TransactionId=@TransactionId ");
                paramer.Add("@TransactionId", entity.TransactionId);
            }
            if (entity.StartTradeTime.HasValue)
            {
                whereSb.Append(" AND TradeTime>=@StartTradeTime ");
                paramer.Add("@StartTradeTime", entity.StartTradeTime.Value);
            }
            if (entity.EndTradeTime.HasValue)
            {
                whereSb.Append(" AND TradeTime<=@EndTradeTime ");
                paramer.Add("@EndTradeTime", entity.EndTradeTime.Value);
            }
            return whereSb.ToString();

            #endregion
        }
    }
}
