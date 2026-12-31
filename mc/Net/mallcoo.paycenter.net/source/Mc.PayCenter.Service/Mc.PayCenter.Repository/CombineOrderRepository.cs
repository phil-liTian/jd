using Dapper;
using Mc.PayCenter.BaseRepository.EntityFramework;
using Mc.PayCenter.Data;
using Mc.PayCenter.Data.MySqlRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Models;
using Mc.PayCenter.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(ICombineOrderRepository))]
    public class CombineOrderRepository : PayCenterRepositoryBase<CombinePaymentOrder>, ICombineOrderRepository
    {
        static string columns;
        static CombineOrderRepository()
        {
            columns = GetMySqlColumns(typeof(CombinePaymentOrder));
        }

        public async Task<bool> Exists(string orderNo, int appid)
        {
            using (var conn = new PayCenterConnection())
            {
                var sql = " CombineOrderNo =@OrderNo AND PayTarget=@AppId ";
                var paramer = new DynamicParameters();
                paramer.Add("@OrderNo", orderNo);
                paramer.Add("@AppId", appid);
                return await conn.Exists<CombinePaymentOrder>(sql, paramer);
            }
        }


        public async Task<CombinePaymentOrder> GetByOrderNo(string orderId)
        {
            CombinePaymentOrder combineOrder = await base.GetOne(columns, "Id=@Id", "CreateTime Desc", new { Id = orderId });
            if (combineOrder != null)
            {
                using (var conn = new PayCenterConnection())
                {
                    var sql = $"select * from paymentorder where combineorderId='" + orderId + "'";
                    combineOrder.PaymentOrderList = await conn.Query<PaymentOrder>(sql, null);
                }
            }
            return combineOrder;
        }

        /// <summary>
        /// 通过业务订单号查询订单数据
        /// </summary>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        public async Task<CombinePaymentOrder> GetCombineOrderByOrderNo(string orderNo)
        {
            CombinePaymentOrder combineOrder = await base.GetOne(columns, "CombineOrderNo=@orderNo", "CreateTime Desc", new { orderNo = orderNo });
            if (combineOrder != null)
            {
                using (var conn = new PayCenterConnection())
                {
                    var sql = $"select * from paymentorder where combineorderId='" + combineOrder.Id + "'";
                    combineOrder.PaymentOrderList = await conn.Query<PaymentOrder>(sql, null);

                }
            }
            return combineOrder;
        }

        /// <summary>
        /// 获取订单相关信息
        /// </summary>
        /// <param name="orderNo"></param>
        /// <param name="appid"></param>
        /// <returns></returns>
        public Task<CombinePaymentOrder> GetByOrderNoAndAppid(string combineOrderNo, int appid)
        {
            return base.GetOne(columns, "CombineOrderNo=@combineOrderNo And PayTarget=@AppId", "CreateTime Desc", new { combineOrderNo = combineOrderNo, AppId = appid });
        }

        //Task<CombinePaymentOrder> ICombineOrderRepository.GetByOrderNo(string orderNo)
        //{
        //    return base.GetOne(columns, "CombineOrderNo=@combineOrderNo", "CreateTime Desc", new { combineOrderNo = orderNo });
        //}

        /// <summary>
        /// 分页查询
        /// </summary>
        /// <param name="model"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        public async Task<IEnumerable<CombinePaymentOrder>> GetPage(SearchCombineOrderModel model, int pageSize, int pageIndex)
        {
            DynamicParameters paramer;
            var sql = GetWhereSql(model, out paramer);

            return await base.GetPage(columns, sql, "CreateTime", paramer, pageSize, pageIndex);
        }


        public async Task<long> CountAsync(SearchCombineOrderModel entity)
        {
            DynamicParameters paramer;
            var sql = GetWhereSql(entity, out paramer);
            using (var conn = new PayCenterConnection())
            {
                return await conn.CountAsync<PaymentOrder>(sql, paramer);
            }
        }

        /// <summary>
        /// 拼接查询条件
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="paramer"></param>
        /// <returns></returns>
        private string GetWhereSql(SearchCombineOrderModel entity, out DynamicParameters paramer)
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
            if (entity.StartCreateTime.HasValue)
            {
                whereSb.Append(" and CreateTime>@StartTime ");
                paramer.Add("@StartTime", entity.StartCreateTime);
            }
            if (entity.EndCreateTime.HasValue)
            {
                whereSb.Append(" and CreateTime<@EndTime ");
                paramer.Add("@EndTime", entity.EndCreateTime);
            }
            if (!string.IsNullOrEmpty(entity.CombineOrderNo))
            {
                whereSb.Append(" and CombineOrderNo=@CombineOrderNo ");
                paramer.Add("@CombineOrderNo", entity.CombineOrderNo);
            }
            return whereSb.ToString();

            #endregion
        }

        public async Task<IEnumerable<CombinePaymentOrder>> GetByOrderIds(IEnumerable<string> oids)
        {
            var oidStr = oids.Select(a => $"'{a}'");
            var paramer = string.Join(",", oidStr);
            return await base.GetList(columns, $"id in ({paramer}) ", "id", null);
        }
    }
}
