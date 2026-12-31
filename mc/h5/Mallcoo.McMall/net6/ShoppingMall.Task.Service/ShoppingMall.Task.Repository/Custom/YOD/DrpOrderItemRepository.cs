using EntityFramework.Repository;
using MySql.Data.MySqlClient;
using ShoppingMall.Entity.Custom.YOD;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository.Custom.YOD
{
    /// <summary>
    /// 分销单明细
    /// </summary>
    public class DrpOrderItemRepository : EFRepository<DrpOrderItem, long>
    {
        public DrpOrderItemRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
       : base(context, readOnlyContextList)
        { }

        /// <summary>
        /// 更新分销订单明细
        /// </summary>
        /// <param name="item"></param>
        /// <param name="backQuantity"></param>
        /// <param name="banckAmount"></param>
        /// <param name="work"></param>
        /// <returns></returns>
        public bool UpdateReturnItemData(DrpOrderItem item, int backQuantity, decimal banckAmount, UnitOfWork work)
        {
            string sqlStr = "update `drp_customer_order_item` set return_qty =return_qty+@backQuantity,return_amt=return_amt+@banckAmount,update_time=@updateTime where id=@id;";

            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@backQuantity",backQuantity),
                new MySqlParameter("@banckAmount",banckAmount),
                new MySqlParameter("@updateTime",DateTime.Now),
                new MySqlParameter("@id",item.ID)
           };
            return work.context.Database.ExecuteSqlCommand(sqlStr, parms) > 0;
        }
    }
}
