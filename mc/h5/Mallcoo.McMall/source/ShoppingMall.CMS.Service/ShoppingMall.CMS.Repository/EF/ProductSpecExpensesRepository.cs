using EntityFramework.Repository;
using Mallcoo.Lib.Enum;
using MySql.Data.MySqlClient;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository
{
    public class ProductSpecExpensesRepository : EFRepository<ProductSpecExpenses, long>
    {
        public ProductSpecExpensesRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
            : base(context, readOnlyContextList)
        {

        }

        /// <summary>
        /// 删除指定商场的公共库同步的所有商品价格提醒
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public int DeletePCLForMallID(long mallID)
        {
            string sqlDeleteMany = string.Format("delete from `product_spec_expenses` where MallID = {0} and TemplateSpecExpensesID > 0", mallID);
            int count = context.Database.ExecuteSqlCommand(sqlDeleteMany, new SqlParameter[0]);

            return count;
        }

        #region 获取商场自己指定规格集合下的所有对应售价配置
        /// <summary>
        /// 获取商场自己指定规格集合下的所有对应售价配置
        /// </summary>
        /// <param name="mallID">商场ID，公共商品传0</param>
        /// <param name="productID">商品ID</param>
        /// <param name="specIDs">规格ID</param>
        /// <returns></returns>
        public IQueryable<ProductSpecExpenses> GetListBySpecIDs(long mallID, long productID, IEnumerable<long> specIDs)
        {
            return GetList(x => x.MallID == mallID && x.ProductID == productID && specIDs.Contains(x.ProductSpecID) && x.Status == Status.Normal);
        }
        #endregion

        #region 获取商场下指定规格集合对应的价格集合
        /// <summary>
        /// 获取商场下指定规格集合对应的价格集合
        /// </summary>
        /// <param name="mallID">商场ID，公共商品传0</param>
        /// <param name="productID">商品ID</param>
        /// <param name="specIDs">规格ID</param>
        /// <returns></returns>
        public IQueryable<ProductSpecExpenses> GetListBySpecIDs(long mallID, IEnumerable<long> specIDs)
        {
            return GetList(x => x.MallID == mallID && specIDs.Contains(x.ProductSpecID) && x.Status == Status.Normal);
        }
        #endregion


        /// <summary>
        /// 删除指定的商品规格ID对应的价格（包含公共库商品规格其它商场的所有价格）
        /// </summary>
        /// <param name="id"></param>
        /// <param name="productId"></param>
        /// <param name="updateId"></param>
        /// <param name="updateName"></param>
        public int DelForSpecId(long specId, long productId, long updateId, string updateName)
        {
            string sql = $" update `product_spec_expenses` set `Status` = @Status,UpdatorID=@UpdatorID,Updator=@Updator,UpdateTime=@UpdateTime where ProductSpecID=@ProductSpecID and ProductID = @ProductID and Status != @QueryStatus  ;";
            var parms = new MySqlParameter[] {
                new MySqlParameter("@Status",(int)Status.Deleted),
                new MySqlParameter("@UpdatorID",updateId),
                new MySqlParameter("@Updator",updateName),
                new MySqlParameter("@UpdateTime",DateTime.Now),
                new MySqlParameter("@ProductSpecID",specId),
                new MySqlParameter("@ProductID",productId),
                new MySqlParameter("@QueryStatus",(int)Status.Deleted),
            };
            return context.Database.ExecuteSqlCommand(sql, parms);
        }
    }
}
