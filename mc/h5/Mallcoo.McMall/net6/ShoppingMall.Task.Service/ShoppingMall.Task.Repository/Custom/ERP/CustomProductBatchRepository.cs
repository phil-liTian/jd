using EntityFramework.Repository;
using MySql.Data.MySqlClient;
using ShoppingMall.Entity.Custom.ERP;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository.Custom.ERP
{
    /// <summary>
    /// 商品批次信息
    /// </summary>
    public class CustomProductBatchRepository : EFRepository<CustomProductBatch, long>
    {
        public CustomProductBatchRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
         : base(context, readOnlyContextList)
        { }

        public void UpdateSaleOver(UnitOfWork work, long mallID, string batch, long wineBodyId)
        {
            string sql = "update  product_batch  set sale_over=1 where mall_id=@mallId and batch=@batch and winebody_id=@winebodyId; ";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@mallId",mallID),
                new MySqlParameter("@batch",batch),
                new MySqlParameter("@winebodyId",wineBodyId),
                new MySqlParameter("@update_time",DateTime.Now),
           };
            work.context.Database.ExecuteSqlCommand(sql, parms);
        }
    }
}
