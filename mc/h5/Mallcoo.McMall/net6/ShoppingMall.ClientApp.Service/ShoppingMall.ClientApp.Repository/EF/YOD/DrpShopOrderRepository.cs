using EntityFramework.Repository;
using MySql.Data.MySqlClient;
using ShoppingMall.Entity.Custom.YOD;
using System;
using System.Collections.Generic;
using System.Data.Entity;

namespace ShoppingMall.ClientApp.Repository.EF.YOD
{
    /// <summary>
    /// 电商订单与分销单的关系
    /// </summary>
    public class DrpShopOrderRepository : EFRepository<DrpShopOrder, long>
    {
        public DrpShopOrderRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
        : base(context, readOnlyContextList)
        { }

        /// <summary>
        /// 更新分销订单发票状态
        /// </summary>
        /// <param name="work"></param>
        /// <param name="invoiceStatus"></param>
        /// <param name="invoiceShopID"></param>
        public void UpdateInvoice(UnitOfWork work, long orderID, int invoiceStatus, long invoiceShopID)
        {
            string sqlStr = "update `drp_shop_order` set invoice_status = @invoiceStatus, invoice_shop_id = @invoiceShopID  where ref_order_id = @orderID ;";

            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@orderID",orderID),
                new MySqlParameter("@invoiceStatus",invoiceStatus),
                new MySqlParameter("@invoiceShopID",invoiceShopID),
           };
            var count = work.context.Database.ExecuteSqlCommand(sqlStr, parms);
            work.Save();
        }
    }
}
