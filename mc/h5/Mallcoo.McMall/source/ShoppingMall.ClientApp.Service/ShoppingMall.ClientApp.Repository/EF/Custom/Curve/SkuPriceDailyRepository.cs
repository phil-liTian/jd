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
    /// 商品SKU价格每日记录
    /// </summary>
    public class SkuPriceDailyRepository : EFRepository<SkuPriceDaily, long>
    {
        public SkuPriceDailyRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
            : base(context, readOnlyContextList)
        { }
    }
}
