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
    [DependencyIoc(typeof(IRefundFlowRepository))]
    public class RefundFlowRepository:PayCenterRepositoryBase<RefundFlow>,IRefundFlowRepository
    {
        static string columns;
        static RefundFlowRepository()
        {
            columns = GetMySqlColumns(typeof(RefundFlow));
        }

        public async Task<long> CountAsync(SearchRefundFlowModel model)
        {
            DynamicParameters paramers;
            var sql = GetWhereSql(model, out paramers);
            using (var conn = new PayCenterConnection())
            {
                return await conn.CountAsync<RefundFlow>(sql, paramers);
            }
        }

        public async Task<IEnumerable<RefundFlow>> GetPage(SearchRefundFlowModel model, int pageSize, int pageIndex)
        {
            DynamicParameters paramer;
            var sql = GetWhereSql(model, out paramer);
            return await base.GetPage(columns, sql, "id", paramer, pageSize, pageIndex);
        }

        private string GetWhereSql(SearchRefundFlowModel entity,out DynamicParameters paramer)
        {
            var whereSb = new StringBuilder();
            paramer = new DynamicParameters();
            whereSb.Append(" MallId=@MallId ");
            paramer.Add("@MallId", entity.MallID);
            if (!string.IsNullOrEmpty(entity.ID))
            {
                whereSb.Append(" and Id=@id ");
                paramer.Add("@id", entity.ID);
            }
            if (entity.PayTarget > 0)
            {
                whereSb.Append(" and PayTarget=@PayTarget ");
                paramer.Add("@PayTarget", entity.PayTarget);
            }

            if (!string.IsNullOrEmpty(entity.RefundOrderId))
            {
                whereSb.Append(" and RefundOrderId=@RefundOrderId ");
                paramer.Add("@RefundOrderId", entity.RefundOrderId);
            }
            if (!string.IsNullOrEmpty(entity.Channel) && entity.Channel != "0")
            {
                whereSb.Append(" And  FIND_IN_SET(PayChannel,@Channel) ");
                paramer.Add("@Channel", entity.Channel);
            }
            if (entity.StartRefundTime.HasValue)
            {
                whereSb.Append(" and RefundTime >=@StartTime ");
                paramer.Add("@StartTime", entity.StartRefundTime);
            }
            if (entity.EndRefundTime.HasValue)
            {
                whereSb.Append(" and RefundTime <=@EndTime ");
                paramer.Add("@EndTime", entity.EndRefundTime);
            }

            if (!string.IsNullOrEmpty(entity.RefundTradeNo))
            {
                whereSb.Append(" and RefundTradeNo=@RefundTradeNo ");
                paramer.Add("@RefundTradeNo", entity.RefundTradeNo);
            }

            return whereSb.ToString();
        }
    }
}
