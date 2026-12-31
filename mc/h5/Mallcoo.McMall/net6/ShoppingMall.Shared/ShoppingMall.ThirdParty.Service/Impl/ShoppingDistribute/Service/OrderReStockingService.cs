using ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Service
{
    /// <summary>
    /// 补货通知
    /// </summary>
    public class OrderReStockingService : DistributeService<object, OrderReStockingRequest>
    {
        #region GetInstance

        private static Lazy<OrderReStockingService> _instance = new Lazy<OrderReStockingService>(() => new OrderReStockingService());
        public static OrderReStockingService GetInstance => _instance.Value;
        private OrderReStockingService()
        { }
        #endregion

        public override string ActionUrl { get => "/customer/order/reStocking"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "补货通知"; set => throw new NotImplementedException(); }
    }
}
