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
    public class ProductPropertyValueRepository : EFRepository<ProductPropertyValue, long>
    {
        public ProductPropertyValueRepository(DbContext context)
            : base(context)
        {

        }
    }
}
