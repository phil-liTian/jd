using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mc.PayCenter.BaseRepository.EntityFramework;
using Mc.PayCenter.Data.MySqlRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;
using System.Text;
using Dapper;
using Mc.PayCenter.Entity.Models;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(IManualRefundOrderRepository))]
    public class ManualRefundOrderRepository : PayCenterRepositoryBase<ManualRefundOrder>, IManualRefundOrderRepository
    {
        static string columns;
        static ManualRefundOrderRepository()
        {
            columns = GetMySqlColumns(typeof(ManualRefundOrder));
        }


        public async Task<IEnumerable<ManualRefundOrder>> GetOrderByIds(IEnumerable<string> ids)
        {
            var strIds = ids.ToList().Select(a => $"'{a}'").ToList();
            var idstr = string.Join(",", strIds);
            return await base.GetList("*", $"id in ({idstr})", "id", null);
        }

        /// <summary>
        /// 查询退款单的数量
        /// </summary>
        /// <param name="searchModel"></param>
        /// <returns></returns>
        public async Task<long> CountAsync(ManualRefundOrder searchModel)
        {
            DynamicParameters paramer;
            var sql = GetWhereSql(searchModel, out paramer);
            using (var conn = new PayCenterConnection())
            {
                return await conn.CountAsync<ManualRefundOrder>(sql, paramer);
            }
        }

        private string GetWhereSql(ManualRefundOrder entity, out DynamicParameters paramer)
        {
            var whereSb = new StringBuilder();
            paramer = new DynamicParameters();
            #region 拼接查询条件
            whereSb.Append(" MallId=@MallId ");
            paramer.Add("@MallID", entity.MallID);
            if (!string.IsNullOrEmpty(entity.Id))
            {
                whereSb.Append(" and Id=@id ");
                paramer.Add("@id", entity.Id);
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
            if (entity.State != Enum.ManualRefundState.None)
            {
                whereSb.Append(" and State=@State ");
                paramer.Add("@State", (int)entity.State);
            }

            if (!string.IsNullOrEmpty(entity.RefundTransactionId))
            {
                whereSb.Append(" and RefundTransactionId=@RefundTransactionId ");
                paramer.Add("@RefundTransactionId", entity.RefundTransactionId);
            }

            return whereSb.ToString();

            #endregion
        }
        #region 导出相关
        /// <summary>
        /// 查询导出退款单的数量
        /// </summary>
        /// <param name="searchModel"></param>
        /// <returns></returns>
        public async Task<long> ExportCountAsync(SearchManualRefundOrderModel searchModel)
        {
            DynamicParameters paramer;
            var sql = ExportGetWhereSql(searchModel, out paramer);
            using (var conn = new PayCenterConnection())
            {
                return await conn.CountAsync<ManualRefundOrder>(sql, paramer);
            }
        }


        /// <summary>
        /// 导出查询数据
        /// </summary>
        /// <param name="model"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        public async Task<IEnumerable<ManualRefundOrder>> ExportGetPage(SearchManualRefundOrderModel model, int pageSize, int pageIndex)
        {
            DynamicParameters paramer;
            var sql = ExportGetWhereSql(model, out paramer);

            return await base.GetPage(columns, sql, "id", paramer, pageSize, pageIndex);
        }

        /// <summary>
        /// 拼接Sql
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="paramer"></param>
        /// <returns></returns>
        private string ExportGetWhereSql(SearchManualRefundOrderModel entity, out DynamicParameters paramer)
        {
            var whereSb = new StringBuilder();
            paramer = new DynamicParameters();
            #region 拼接查询条件
            whereSb.Append(" MallId=@MallId ");
            paramer.Add("@MallID", entity.MallID);
            //退款单号
            if (!string.IsNullOrEmpty(entity.RefundOrderId))
            {
                whereSb.Append(" and Id=@id ");
                paramer.Add("@id", entity.RefundOrderId);
            }
            if (!string.IsNullOrEmpty(entity.PayOrderId))
            {
                whereSb.Append(" and OrderNo=@OrderNo ");
                paramer.Add("@OrderNo", entity.PayOrderId);
            }
            if (entity.DisposeState != Enum.ManualRefundState.None)
            {
                whereSb.Append(" and State=@State ");
                paramer.Add("@State", (int)entity.DisposeState);
            }
            //支付渠道
            if (!string.IsNullOrEmpty(entity.Channel) && entity.Channel != "0")
            {
                whereSb.Append(" And  FIND_IN_SET(Channel,@Channel) ");
                paramer.Add("@Channel", entity.Channel);
            }
            //第三方交易单号
            if (!string.IsNullOrEmpty(entity.TransactionId))
            {
                whereSb.Append(" and TransactionId=@TransactionId ");
                paramer.Add("@TransactionId", entity.TransactionId);
            }

            return whereSb.ToString();

            #endregion
        }
        #endregion
    }
}
