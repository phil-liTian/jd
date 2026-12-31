using ShoppingMall.Entity.Custom.Curve;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.Custom.ProductSale
{
    public interface IStatsBase
    {
        void StatsProductSale(ProductSaleTask task);
    }
}
