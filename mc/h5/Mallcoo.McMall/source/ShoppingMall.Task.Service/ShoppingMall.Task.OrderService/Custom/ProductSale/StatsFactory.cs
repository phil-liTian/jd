using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.Custom.ProductSale
{
    public static class StatsFactory
    {
        public static IStatsBase GetService(SaleType type) {
            IStatsBase service = null;
            switch (type)
            {
                case SaleType.Order:
                    service = OrderStatusService.GetInstance;
                    break;
                case SaleType.Refund:
                    service = RefundStatsService.GetInstance;
                    break;
                case SaleType.Send:
                    service = SendStatsService.GetInstance;
                    break;
                default:
                    break;
            }
            return service;
        }
    }
}
