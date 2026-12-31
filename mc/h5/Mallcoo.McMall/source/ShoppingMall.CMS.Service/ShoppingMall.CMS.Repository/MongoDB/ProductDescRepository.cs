using EntityFramework.Repository;
using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository
{
    public class ProductDescRepository :  EFRepository<ProductDesc, long>
    {
        public ProductDescRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
            : base(context,readOnlyContextList)
        {
 
        }
    }
}
