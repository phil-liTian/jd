using EntityFramework.Repository;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.EF
{
    /// <summary>
    /// 商品分类关系表
    /// </summary>
    public class ProductCategoryRepository : EFRepository<ProductCategory, long>
    {
        public ProductCategoryRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
         : base(context, readOnlyContextList)
        {

        }
    }
}
