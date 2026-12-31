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
    /// <summary>
    /// 商品明细
    /// </summary>
    public class ProductDescRepository : EFRepository<ProductDesc, long>
    {
        public ProductDescRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
            : base(context, readOnlyContextList)
        {
        }

        /// <summary>
        /// 根据商品ID获取商品明细
        /// </summary>
        /// <param name="pid"></param>
        /// <returns></returns>
        public ProductDesc GetByPID(long pid)
        {
            return base.Get(x => x.ProductID == pid);
        }
    }
}
