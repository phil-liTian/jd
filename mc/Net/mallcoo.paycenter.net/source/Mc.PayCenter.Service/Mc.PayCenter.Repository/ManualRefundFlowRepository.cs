using Mc.PayCenter.BaseRepository.EntityFramework;
using Mc.PayCenter.Data.MySqlRepositorys;
using Mc.PayCenter.Entity;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.Entity.Models;
using Dapper;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(IManualRefundFlowRepository))]
    public class ManualRefundFlowRepository : PayCenterRepositoryBase<ManualRefundFlow>, IManualRefundFlowRepository
    {
        static string columns;
        static ManualRefundFlowRepository()
        {
            columns = GetMySqlColumns(typeof(ManualRefundFlow));
        }

        public async Task<long> CountAsync(SearchManualRefundFlowModel searchModel)
        {
            DynamicParameters paramer;
            var sql = GetWhereSql(searchModel, out paramer);
            using (var conn = new PayCenterConnection())
            {
                return await conn.CountAsync<ManualRefundFlow>(sql, paramer);
            }
        }

        public async Task<IEnumerable<ManualRefundFlow>> GetPage(SearchManualRefundFlowModel model, int pageSize, int pageIndex)
        {
            DynamicParameters paramer;
            var sql = GetWhereSql(model, out paramer);

            return await base.GetPage(columns, sql, "id", paramer, pageSize, pageIndex);
        }

        private string GetWhereSql(SearchManualRefundFlowModel entity, out DynamicParameters paramer)
        {
            var whereSb = new StringBuilder();
            paramer = new DynamicParameters();
            #region 拼接查询条件
            whereSb.Append(" MallId=@MallId ");
            paramer.Add("@MallID", entity.MallID);
            if (!string.IsNullOrEmpty(entity.ID))
            {
                whereSb.Append(" and Id=@id ");
                paramer.Add("@id", entity.ID);
            }
            if (entity.PayTarget > 0)
            {
                whereSb.Append(" and AppId=@PayTarget ");
                paramer.Add("@PayTarget", entity.PayTarget);
            }
            if (!string.IsNullOrEmpty(entity.OrderNo))
            {
                whereSb.Append(" and OrderNo=@OrderNo ");
                paramer.Add("@OrderNo", entity.OrderNo);
            }
            if (!string.IsNullOrEmpty(entity.RefundSeller))
            {
                whereSb.Append(" and RefundSeller=@RefundSeller ");
                paramer.Add("@RefundSeller", entity.RefundSeller);
            }
            if (!string.IsNullOrEmpty(entity.RefundTransactionId))
            {
                whereSb.Append(" and RefundTransactionId=@RefundTransactionId ");
                paramer.Add("@RefundTransactionId", entity.RefundTransactionId);
            }

            return whereSb.ToString();

            #endregion
        }
    }
}
