using EntityFramework.Repository;
using MySql.Data.MySqlClient;
using ShoppingMall.Entity.Custom.Curve;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository.Custom.Curve
{
    /// <summary>
    /// 商品销量累计
    /// </summary>
    public class ProductSaleTotalRepository : EFRepository<ProductSaleTotal, long>
    {
        public ProductSaleTotalRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
        : base(context, readOnlyContextList)
        { }

        public int UpdateQty(UnitOfWork work, string skuId, string batch, int d_qty,int s_qty)
        {
            string sqlStr = "update product_sale_total set deposit_qty=deposit_qty-@d_qty,sale_qty=sale_qty-@s_qty,update_time=@updateTime where sku_id=@skuId and batch=@batch";
            if (d_qty > 0) {
                sqlStr += " and deposit_qty>=@d_qty ";
            }
            if (s_qty > 0) {
                sqlStr += " and sale_qty>=@s_qty";
            }
            sqlStr += ";";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@d_qty",d_qty),
                new MySqlParameter("@s_qty",s_qty),
                new MySqlParameter("@skuId",skuId),
                new MySqlParameter("@batch",batch),
                new MySqlParameter("@updateTime",DateTime.Now) };
            return work.context.Database.ExecuteSqlCommand(sqlStr, parms);
        }
    }
}
