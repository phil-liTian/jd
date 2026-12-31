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
    /// 商品明细
    /// </summary>
    public class ProductDescRepository : EFRepository<ProductDesc, long>
    {
        public ProductDescRepository(DbContext context)
            : base(context)
        {
        }
    }
}
