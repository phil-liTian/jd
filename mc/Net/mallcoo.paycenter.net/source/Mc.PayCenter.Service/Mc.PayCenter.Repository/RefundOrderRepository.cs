using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Mc.PayCenter.BaseRepository.EntityFramework;
using Mc.PayCenter.Data;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Models;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(IRefundOrderRepository))]
    public class RefundOrderRepository : PayCenterRepositoryBase<RefundOrder>, IRefundOrderRepository
    {
        static string columns;
        static RefundOrderRepository()
        {
            columns = GetMySqlColumns(typeof(RefundOrder));
        }

        public async Task<long> CountAsync(SearchRefundOrderModel model)
        {
            DynamicParameters paramer;
            var sql = GetWhereSql(model, out paramer);
            using (var conn = new PayCenterConnection())
            {
                return await conn.CountAsync<RefundOrder>(sql, paramer);
            }
        }
        public async Task<IEnumerable<RefundOrder>> GetPage(SearchRefundOrderModel model, int pageSize, int pageIndex)
        {
            DynamicParameters paramer;
            var sql = GetWhereSql(model, out paramer);
            return await base.GetPage(columns, sql, "id", paramer, pageSize, pageIndex);
        }

        public async Task<IEnumerable<RefundOrder>> GetPreRefundOrder(RefundState state)
        {
            return await base.GetList(columns, "State=@State", " Id ", new { State = (int)state });
        }

        public async Task<IEnumerable<RefundOrder>> GetRefundOrderByState(RefundState state, int pageSize, string lastId)
        {
            var where = "State=@State ";
            where += string.IsNullOrEmpty(lastId) ? "" : "And Id>@Id";
            return await GetList(columns, where, $"Id limit {pageSize}", new { State = state, Id = lastId });
        }

        public async Task<IEnumerable<RefundOrder>> GetRefundOrderByOrderNo(string orderNo, long mallId)
        {
            return await base.GetList(columns, "MallId=@MallId AND PayOrderId=@OrderNo ", "Id", new { OrderNo = orderNo, MallId = mallId });
        }

        public async Task<IEnumerable<RefundOrder>> GetAutoRefundOrder(int channel, string orderNo)
        {
            return await base.GetList("*", "PayOrderId=@OrderNo and RefundType=@RefundType And Channel=@Channel", "Id",
                new { OrderNo = orderNo, RefundType = (int)RefundType.Auto, Channel = channel });
        }

        public async Task<IEnumerable<RefundOrder>> GetRefundOrderByIds(IEnumerable<string> oids)
        {
            var strIds = oids.Select(a => $"'{a}'").ToList();
            var idStr = string.Join(",", strIds);
            return await base.GetList(columns, $" id in ({idStr})", "id", null);
        }

        public async Task<IEnumerable<RefundOrder>> GetRefundOrderByOrderIds(IEnumerable<string> oids)
        {
            var strIds = oids.Select(a => $"'{a}'").ToList();
            var idStr = string.Join(",", strIds);
            return await base.GetList(columns, $" PayOrderId in ({idStr})", "id", null);
        }

        public Task<RefundOrder> GetByRefundNo(string refundNo, long mallId = 0, string payOrderId = "")
        {
            var whereSb = new StringBuilder();
            DynamicParameters paramer = new DynamicParameters();
            whereSb.Append(" RefundNo=@RefundNo ");
            paramer.Add("@RefundNo", refundNo);

            if (mallId > 0)
            {
                whereSb.Append(" AND MallId=@MallId  ");
                paramer.Add("@MallId", mallId);
            }
            if (!string.IsNullOrEmpty(payOrderId))
            {
                whereSb.Append(" AND PayOrderId=@PayOrderId  ");
                paramer.Add("@PayOrderId", payOrderId);
            }
            return base.GetOne(columns, whereSb.ToString(), "CreateTime desc", paramer);
        }

        private string GetWhereSql(SearchRefundOrderModel entity, out DynamicParameters paramer)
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

            if (!string.IsNullOrEmpty(entity.PayOrderId))
            {
                whereSb.Append(" and PayOrderId=@PayOrderId ");
                paramer.Add("@PayOrderId", entity.PayOrderId);
            }

            if ((int)entity.RefundState > 0)
            {
                whereSb.Append(" and State=@State ");
                paramer.Add("@State", (int)entity.RefundState);
            }
            if (!string.IsNullOrEmpty(entity.Channel) && entity.Channel != "0")
            {
                whereSb.Append(" And  FIND_IN_SET(Channel,@Channel) ");
                paramer.Add("@Channel", entity.Channel);
            }
            if ((int)entity.RefundType > 0)
            {
                whereSb.Append(" and RefundType=@RefundType ");
                paramer.Add("@RefundType", (int)entity.RefundType);
            }
            if (entity.PayTarget > 0)
            {
                whereSb.Append(" and PayTarget=@PayTarget ");
                paramer.Add("@PayTarget", entity.PayTarget);
            }


            if (!string.IsNullOrEmpty(entity.RefundNo))
            {
                whereSb.Append(" and RefundNo=@RefundNo ");
                paramer.Add("@RefundNo", entity.RefundNo);
            }
            if (!string.IsNullOrEmpty(entity.OrderNo))
            {
                whereSb.Append(" and OrderNo=@OrderNo ");
                paramer.Add("@OrderNo", entity.OrderNo);
            }

            if (!string.IsNullOrEmpty(entity.RefundTransaction))
            {
                whereSb.Append(" and RefundTransactionId=@RefundTransactionId ");
                paramer.Add("@RefundTransactionId", entity.RefundTransaction);
            }
            if (!string.IsNullOrEmpty(entity.StartCreateTime))
            {
                whereSb.Append(" and CreateTime>=@StartTime ");
                paramer.Add("@StartTime", entity.StartCreateTime);
            }
            if (!string.IsNullOrEmpty(entity.EndCreateTime))
            {
                whereSb.Append(" and CreateTime<@EndTime ");
                paramer.Add("@EndTime", entity.EndCreateTime);
            }
            return whereSb.ToString();

            #endregion
        }


        /// <summary>
        /// 根据accountId和时间查询退款订单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="accountId"></param>
        /// <returns></returns>
        public async Task<IEnumerable<RefundOrder>> GetOrdersByAccountIdAndTime(long mallId, string beginTime, string endTime, string accountId)
        {
            var whereSb = new StringBuilder();
            var paramer = new DynamicParameters();
            #region 拼接查询条件
            whereSb.Append(" MallId=@MallId ");
            paramer.Add("@MallID", mallId);
            //创建时间
            DateTime createStartTime = DateTime.MinValue;
            DateTime createEndTime = DateTime.MinValue;

            if (!string.IsNullOrEmpty(beginTime) && DateTime.TryParse(beginTime + " 00:00:00", out createStartTime))
            {
                whereSb.Append(" AND CreateTime>@StartTime ");
                paramer.Add("@StartTime", createStartTime);
            }
            else
            {
                return null;
            }
            if (!string.IsNullOrEmpty(endTime) && DateTime.TryParse(endTime + " 23:59:59", out createEndTime))
            {
                whereSb.Append(" AND CreateTime<@EndTime ");
                paramer.Add("@EndTime", createEndTime);
            }
            else
            {
                return null;
            }
            //添加AccountId
            whereSb.Append(" AND AccountId=@AccountId  AND State=3");
            paramer.Add("@AccountId", accountId);

            #endregion
            return await base.GetList(columns, whereSb.ToString(), "CreateTime", paramer);
        }


    }
}
