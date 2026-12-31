using EntityFramework.Repository;
using Mallcoo.Lib.Enum;
using MySql.Data.MySqlClient;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository
{
    public class ProductPropertyValueRepository : EFRepository<ProductPropertyValue, long>
    {
        public ProductPropertyValueRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
            : base(context, readOnlyContextList)
        {

        }


        #region 获取指定商品下所有的规格集合
        /// <summary>
        /// 获取指定商场下，获取指定商品下所有的规格集合
        /// </summary>
        /// <param name="productID">商品ID</param>
        /// <returns></returns>
        public IQueryable<ProductPropertyValue> GetListByProductID(long productID)
        {
            return GetList(x => x.ProductID == productID && x.Status == Status.Normal, readPreference: ReadPreference.Primary);
        }
        #endregion



        /// <summary>
        /// 删除指定的商品规格值
        /// </summary>
        /// <param name="id"></param>
        /// <param name="productId"></param>
        /// <param name="updateId"></param>
        /// <param name="updateName"></param>
        public int DelForId(long id, long productId, long updateId, string updateName)
        {
            string sql = $" update `product_property_value` set `Status` = @Status,UpdatorID = @UpdatorID,Updator=@Updator,UpdateTime=@UpdateTime where id=@id and ProductID = @ProductID and Status != @QueryStatus  ;";
            var parms = new MySqlParameter[] {
                new MySqlParameter("@Status",(int)Status.Deleted),
                new MySqlParameter("@UpdatorID",updateId),
                new MySqlParameter("@Updator",updateName),
                new MySqlParameter("@UpdateTime",DateTime.Now),
                new MySqlParameter("@id",id),
                new MySqlParameter("@ProductID",productId),
                new MySqlParameter("@QueryStatus",(int)Status.Deleted),
            };
            return context.Database.ExecuteSqlCommand(sql, parms);
        }
    }
}
