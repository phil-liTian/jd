using EntityFramework.Repository;
using MySql.Data.MySqlClient;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
{
    public class ReturnOrderRepository : EFRepository<ReturnOrder, long>
    {
        public ReturnOrderRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
            : base(context, readOnlyContextList)
        {

        }

        /// <summary>
        /// 根据第三方申请单ID获取其对应的退单信息
        /// </summary>
        /// <param name="thirdApplyID"></param>
        /// <returns></returns>
        public ReturnOrder GetByThirdApplyID(long thirdApplyID)
        {
            return Get(x => x.ID == thirdApplyID);
        }

        /// <summary>
        /// 根据ID获取对应退单信息
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public ReturnOrder GetById(long id)
        {
            return Get(id);
        }

        /// <summary>
        /// 更新第三方退单状态
        /// </summary>
        /// <param name="id">主键ID</param>
        /// <param name="tpStatus">第三方退单状态</param>
        public void UpdateTPStatus(long id, ThirdPartyReturnOrderStatus tpStatus)
        {
            var updateSql = "update `order_return` set ThirdPartyReturnOrderStatus=@tpStatus, updatorId=@uid,updateTime=@updateTime,updator=@updator where id=@id";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@id",id),
                new MySqlParameter("@tpStatus",(int)tpStatus),
                new MySqlParameter("@uid",0),
                new MySqlParameter("@updator","系统"),
                new MySqlParameter("@updateTime",DateTime.Now) };
            context.Database.ExecuteSqlCommand(updateSql, parms);
        }

        public void UpdateReturnType(long id, ReturnOrderType returnOrderType)
        {
            var updateSql = "update `order_return` set returnOrderType=@returnOrderType,updateTime=@updateTime where id=@id";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@id",id),
                new MySqlParameter("@returnOrderType",(int)returnOrderType),
                new MySqlParameter("@updateTime",DateTime.Now) };
            context.Database.ExecuteSqlCommand(updateSql, parms);
        }
    }
}
