using EntityFramework.Repository;
using MySql.Data.MySqlClient;
using ShoppingMall.Entity.Custom.Curve;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository.Custom.Curve
{
    public class ProductSaleDailyRepository : EFRepository<ProductSaleDaily, long>
    {
        public ProductSaleDailyRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
          : base(context, readOnlyContextList)
        { }

        public int UpdateQty(UnitOfWork work, string skuId, string batch, string dateStr, int d_qty,int s_qty)
        {
            string sqlStr = "update product_sale_daily set deposit_qty=deposit_qty-@d_qty,sale_qty=sale_qty-@s_qty,update_time=@updateTime where sku_id=@skuId and batch=@batch and date_str=@dateStr; ";

            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@d_qty",d_qty),
                new MySqlParameter("@s_qty",s_qty),
                new MySqlParameter("@skuId",skuId),
                new MySqlParameter("@batch",batch),
                new MySqlParameter("@dateStr",dateStr),
                new MySqlParameter("@updateTime",DateTime.Now) };
            return work.context.Database.ExecuteSqlCommand(sqlStr, parms);
        }

        
    }
}
