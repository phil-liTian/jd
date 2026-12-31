using EntityFramework.Repository;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Repository
{
    /// <summary>
    /// 商品类型属性
    /// </summary>
    public class ProductPropertyRepository : EFRepository<ProductProperty, long>
    {
        public ProductPropertyRepository(DbContext context)
            : base(context)
        {

        }
    }
}
