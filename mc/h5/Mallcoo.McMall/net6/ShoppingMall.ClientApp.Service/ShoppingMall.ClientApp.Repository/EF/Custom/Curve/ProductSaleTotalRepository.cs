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
    /// <summary>
    /// 商品销量累计
    /// </summary>
    public class ProductSaleTotalRepository : EFRepository<ProductSaleTotal, long>
    {
        public ProductSaleTotalRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
        : base(context, readOnlyContextList)
        { }
    }
}
