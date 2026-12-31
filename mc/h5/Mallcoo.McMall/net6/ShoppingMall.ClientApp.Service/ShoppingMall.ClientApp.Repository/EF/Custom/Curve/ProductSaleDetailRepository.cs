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
    /// 商品销量记录明细
    /// </summary>
    public class ProductSaleDetailRepository : EFRepository<ProductSaleDetail, long>
    {
        public ProductSaleDetailRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
           : base(context, readOnlyContextList)
        { }

    }
}
