using EntityFramework.Repository;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository
{
    public class ProductAuthRepository : EFRepository<ProductAuth, long>
    {
        public ProductAuthRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
            : base(context, readOnlyContextList)
        {

        }

        #region 获取指定商品+指定商场的会员权限配置
        /// <summary>
        /// 获取指定商品+指定商场的会员权限配置
        /// </summary>
        /// <param name="productID">商品ID</param>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public IQueryable<ProductAuth> GetAuthByProductAndMallID(IEnumerable<long> productIDs, long mallID)
        {
            return GetList(A => productIDs.Contains(A.ProductID) && A.MallID == mallID && A.Status == Mallcoo.Lib.Enum.Status.Normal);
        }
        #endregion
    }
}
