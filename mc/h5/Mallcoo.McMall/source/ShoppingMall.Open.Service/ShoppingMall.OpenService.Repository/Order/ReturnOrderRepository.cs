using EntityFramework.Repository;
using Mallcoo.Lib.Enum;
using MySql.Data.MySqlClient;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.OpenService.Repository
{
    public class ReturnOrderRepository : EFRepository<ReturnOrder, long>
    {
        public ReturnOrderRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
            : base(context, readOnlyContextList)
        {

        }

        /// <summary>
        /// 根据订单Id获取其对应的最新一条退款申请信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public ReturnOrder GetByOrderId(long mallID, long uid, long orderId)
        {
            return base.GetList(x => x.MallID == mallID && x.UID == uid && x.OrderID == orderId && x.Status == Status.Normal).OrderByDescending(x => x.ID).FirstOrDefault();
        }

        /// <summary>
        /// 更新第三方退单状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="tpStatus"></param>
        /// <param name="updateID"></param>
        /// <param name="updateName"></param>
        public void UpdateTPStatus(long id, ThirdPartyReturnOrderStatus tpStatus, long updateID, string updateName)
        {
            var updateSql = "update `order_return` set ThirdPartyReturnOrderStatus=@tpStatus, updatorId=@uid,updateTime=@updateTime,updator=@updator where id=@id";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@id",id),
                new MySqlParameter("@tpStatus",(int)tpStatus),
                new MySqlParameter("@uid",updateID),
                new MySqlParameter("@updator",updateName),
                new MySqlParameter("@updateTime",DateTime.Now) };
            context.Database.ExecuteSqlCommand(updateSql, parms);
        }
    }
}
