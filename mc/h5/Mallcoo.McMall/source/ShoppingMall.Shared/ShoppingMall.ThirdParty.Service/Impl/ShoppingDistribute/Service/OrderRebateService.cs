using ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Service
{
    /// <summary>
    /// 积分返点
    /// </summary>
    public class OrderRebateService : DistributeService<object, OrderRebateRequest>
    {
        #region GetInstance
        
        private static Lazy<OrderRebateService> _instance = new Lazy<OrderRebateService>(() => new OrderRebateService());
        public static OrderRebateService GetInstance => _instance.Value;

       

        private OrderRebateService()
        { }
        #endregion

        public override string ActionUrl { get => "/customer/order/rebate"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "积分返点"; set => throw new NotImplementedException(); }
    }
}
