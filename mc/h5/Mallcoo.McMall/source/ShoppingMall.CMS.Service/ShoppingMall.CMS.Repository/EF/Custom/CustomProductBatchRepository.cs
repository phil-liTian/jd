using EntityFramework.Repository;
using MySql.Data.MySqlClient;
using ShoppingMall.Entity.Custom.ERP;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.EF.Custom
{
    /// <summary>
    /// 商品批次信息
    /// </summary>
    public class CustomProductBatchRepository : EFRepository<CustomProductBatch, long>
    {
        public CustomProductBatchRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
          : base(context, readOnlyContextList)
        { }

        /// <summary>
        /// 更新批次生成的数量
        /// </summary>
        /// <param name="id"></param>
        /// <param name="count"></param>
        public void UpdateTotal(long id, long count)
        {
            var sql = "update product_batch set total=total+@count,update_time=@now where id=@id;";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@count",count),
                new MySqlParameter("@id",id),
                new MySqlParameter("@now",DateTime.Now),
           };
            context.Database.ExecuteSqlCommand(sql, parms);
        }
    }
}
