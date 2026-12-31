using EntityFramework.Repository;
using ShoppingMall.Entity.Custom.Curve;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.EF.Curve
{
    public class ProductSaleDailyRepository : EFRepository<ProductSaleDaily, long>
    {
        public ProductSaleDailyRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
          : base(context, readOnlyContextList)
        { }
    }
}
