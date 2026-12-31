using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Mc.PayCenter.BaseRepository.EntityFramework;
using Mc.PayCenter.Entity;
using System.Threading.Tasks;
using Dapper;
using Mc.PayCenter.Data;
using Mc.PayCenter.Entity.Models;
using Mc.PayCenter.Util;
using Mc.PayCenter.Enum;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(IPaymentOrderRepository))]
    public class PaymentOrderRepository : PayCenterRepositoryBase<PaymentOrder>, IPaymentOrderRepository
    {
        static string columns;
        static PaymentOrderRepository()
        {
            columns = GetMySqlColumns(typeof(PaymentOrder));
        }

        public async Task<bool> CloseOrderAsync()
        {
            var setSql = " paystate=@state ,updatetime=@Time,`version`=(`version`+1) ";
            var whereSql = " id in (select t.id from (select id from paymentorder where PayState in (@State1,@State2) and ExpireTime<@Time limit 1000) as t)" +
                           " AND PayState in (@State1,@State2) and ExpireTime<@Time ";
            using (var conn = new PayCenterConnection())
                return await conn.UpdateMany<PaymentOrder>(setSql, whereSql, new { state = 4, State1 = 1, State2 = 2, Time = DateTime.Now });
        }

        public Task CloseOrderByIds(IEnumerable<string> ids)
        {
            var setSql = " paystate=@state ,updatetime=@Time,`version`=(`version`+1) ";
            var whereSql = " id in @Ids AND PayState in (@State1,@State2) and ExpireTime<=@Time ";
            var para = new DynamicParameters();
            para.Add("@Ids", ids.ToArray());
            para.Add("@state", 4);
            para.Add("@State1", 1);
            para.Add("@State2", 2);
            para.Add("@Time", DateTime.Now);

            using (var conn = new PayCenterConnection())
                return conn.UpdateMany<PaymentOrder>(setSql, whereSql, para);
        }

        public Task<bool> CloseOrderById(string id)
        {
            var setSql = " paystate=@state ,updatetime=@Time,`version`=(`version`+1) ";
            var whereSql = " id =@Id AND PayState in (@State1,@State2) and ExpireTime<=@Time ";
            var para = new DynamicParameters();
            para.Add("@Id", id);
            para.Add("@state", 4);
            para.Add("@State1", 1);
            para.Add("@State2", 2);
            para.Add("@Time", DateTime.Now);

            using (var conn = new PayCenterConnection())
                return conn.UpdateMany<PaymentOrder>(setSql, whereSql, para);
        }

        public async Task<long> CountAsync(SearchPaymentOrderModel entity)
        {
            DynamicParameters paramer;
            var sql = GetWhereSql(entity, out paramer);
            using (var conn = new PayCenterConnection())
            {
                return await conn.CountAsync<PaymentOrder>(sql, paramer);
            }
        }

        public async Task<IEnumerable<PaymentOrder>> GetPage(SearchPaymentOrderModel model, int pageSize, int pageIndex)
        {
            DynamicParameters paramer;
            var sql = GetWhereSql(model, out paramer);

            return await base.GetPage(columns, sql, "CreateTime", paramer, pageSize, pageIndex);
        }

        public async Task<IEnumerable<PaymentOrder>> GetOrdersByNo(IEnumerable<string> oids)
        {
            var oidStr = oids.Select(a => $"'{a}'");
            var paramer = string.Join(",", oidStr);
            return await base.GetList(columns, $"id in ({paramer}) ", "id", null);
        }

        public Task<PaymentOrder> GetByOrderNo(string orderNo)
        {
            return base.GetOne(columns, "OrderNo=@OrderNo", "CreateTime Desc", new { OrderNo = orderNo });
        }

        public Task<PaymentOrder> GetByOrderNo(string orderNo, int mainOrderFlag)
        {
            return base.GetOne(columns, "OrderNo=@OrderNo and MainOrderFlag=@MainOrderFlag", "CreateTime Desc", new { OrderNo = orderNo, MainOrderFlag = mainOrderFlag });
        }

        public Task<PaymentOrder> GetByOrderNoAndAppid(string orderNo, int appid)
        {
            return base.GetOne(columns, "OrderNo=@OrderNo And PayTarget=@AppId", "CreateTime Desc", new { OrderNo = orderNo, AppId = appid });
        }

        public Task<IEnumerable<PaymentOrder>> GetOrdersExceptNo(IEnumerable<string> oids, string lastId, int pageSize)
        {
            if (!oids.Any() && string.IsNullOrEmpty(lastId))
                return base.GetList(columns, " ", "id", null, pageSize);
            var whereStr = "where ";
            if (oids.Any())
            {
                var oidStr = oids.Select(a => $"'{a}'");
                var paramer = string.Join(",", oidStr);
                whereStr += $" id not in ({paramer}) and";
            }
            if (!string.IsNullOrEmpty(lastId))
                whereStr += $" id > '{lastId}'";
            return base.GetList(columns, whereStr.TrimEnd("and".ToCharArray()), "id", null, pageSize);
        }

        public Task<bool> Exists(string orderNo, int appid)
        {
            using (var conn = new PayCenterConnection())
            {
                var sql = " OrderNo =@OrderNo AND PayTarget=@AppId ";
                var paramer = new DynamicParameters();
                paramer.Add("@OrderNo", orderNo);
                paramer.Add("@AppId", appid);
                return conn.Exists<PaymentOrder>(sql, paramer);
            }
        }

        private string GetWhereSql(SearchPaymentOrderModel entity, out DynamicParameters paramer)
        {
            var whereSb = new StringBuilder();
            paramer = new DynamicParameters();
            #region 拼接查询条件
            whereSb.Append(" MallId=@MallId ");
            whereSb.Append(" and MainOrderFlag=0 ");
            paramer.Add("@MallID", entity.MallID);
            if (!string.IsNullOrEmpty(entity.ID))
            {
                whereSb.Append(" and Id=@id ");
                paramer.Add("@id", entity.ID);
            }
            if ((int)entity.PayState > 0)
            {
                whereSb.Append(" and PayState=@PayState ");
                paramer.Add("@PayState", (int)entity.PayState);
            }
            if (!string.IsNullOrEmpty(entity.Channel) && entity.Channel != "0")
            {
                whereSb.Append(" And  FIND_IN_SET(Channel,@Channel) ");
                paramer.Add("@Channel", entity.Channel);
            }
            if (entity.PayTarget > 0)
            {
                whereSb.Append(" and PayTarget=@PayTarget ");
                paramer.Add("@PayTarget", entity.PayTarget);
            }
            //MP页面改为创建时间
            if (entity.StartPaymentTime.HasValue)
            {
                whereSb.Append(" and CreateTime>@StartTime ");
                paramer.Add("@StartTime", entity.StartPaymentTime);
            }
            if (entity.EndPaymentTime.HasValue)
            {
                whereSb.Append(" and CreateTime<@EndTime ");
                paramer.Add("@EndTime", entity.EndPaymentTime);
            }
            if (!string.IsNullOrEmpty(entity.OrderNo))
            {
                whereSb.Append(" and OrderNo=@OrderNo ");
                paramer.Add("@OrderNo", entity.OrderNo);
            }

            if (!string.IsNullOrEmpty(entity.TransactionId))
            {
                whereSb.Append(" and TransactionId=@TransactionId ");
                paramer.Add("@TransactionId", entity.TransactionId);
            }
            if (!string.IsNullOrEmpty(entity.CombineOrderId))
            {
                whereSb.Append(" and CombineOrderId=@CombineOrderId ");
                paramer.Add("@CombineOrderId", entity.CombineOrderId);
            }

            if (!string.IsNullOrEmpty(entity.AccountId))
            {
                whereSb.Append(" and AccountId=@AccountId ");
                paramer.Add("@AccountId", entity.AccountId);
            }

            if (!string.IsNullOrEmpty(entity.PayeeAccount))
            {
                whereSb.Append(" and SellerId=@SellerId ");
                paramer.Add("@SellerId", entity.PayeeAccount);
            }
            return whereSb.ToString();

            #endregion
        }


        /// <summary>
        /// 根据accountId和时间查询支付订单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="accountId"></param>
        /// <returns></returns>
        public async Task<IEnumerable<PaymentOrder>> GetOrdersByAccountIdAndTime(long mallId, string beginTime, string endTime, string accountId)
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
                whereSb.Append(" and PaymentTime>@StartTime ");
                paramer.Add("@StartTime", createStartTime);
            }
            else
            {
                return null;
            }
            if (!string.IsNullOrEmpty(endTime) && DateTime.TryParse(endTime + " 23:59:59", out createEndTime))
            {
                whereSb.Append(" and PaymentTime<@EndTime ");
                paramer.Add("@EndTime", createEndTime);
            }
            else
            {
                return null;
            }
            //添加AccountId
            whereSb.Append(" and AccountId=@AccountId  and  PayState=3 ");
            paramer.Add("@AccountId", accountId);

            #endregion
            return await base.GetList(columns, whereSb.ToString(), "CreateTime", paramer);
        }

        /// <summary>
        /// 根据渠道获取支付订单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="accountId"></param>
        /// <param name="payChannel"></param>
        /// <returns></returns>
        public async Task<IEnumerable<PaymentOrder>> GetOrdersByAccountIdTimeAndChannel(long mallId, string beginTime, string endTime, string accountId, int payChannel)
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
                whereSb.Append(" and PaymentTime>@StartTime ");
                paramer.Add("@StartTime", createStartTime);
            }
            else
            {
                return null;
            }
            if (!string.IsNullOrEmpty(endTime) && DateTime.TryParse(endTime + " 23:59:59", out createEndTime))
            {
                whereSb.Append(" and PaymentTime<@EndTime ");
                paramer.Add("@EndTime", createEndTime);
            }
            else
            {
                return null;
            }
            //支付渠道
            if (payChannel != (int)PayChannel.None)
            {
                whereSb.Append(" and Channel=@Channel ");
                paramer.Add("@Channel", payChannel);
            }

            //添加AccountId
            whereSb.Append(" and AccountId=@AccountId  and  PayState=3 ");
            paramer.Add("@AccountId", accountId);

            #endregion
            return await base.GetList("`Id`,`OrderNo`,`MallId`,`CreateTime`,`Channel`,`TransactionId`,`PayState`,`Amount`", whereSb.ToString(), "CreateTime", paramer);
        }

        /// <summary>
        /// 删除通联主订单
        /// </summary>
        public Task<bool> DeleteMainOrder(string id)
        {
            using (var conn = new PayCenterConnection())
            {
                var sql = $"DELETE FROM paymentorder WHERE MainOrderFlag=1 AND Id=id";
                return conn.ExcuteAsync(sql);
            }
        }
    }
}
