using ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Service
{
    /// <summary>
    /// 退款通知
    /// </summary>
    public class OrderRefundNotifyService : DistributeService<object, OrderRefundNotifyRequest>
    {
        #region GetInstance


        private static Lazy<OrderRefundNotifyService> _instance = new Lazy<OrderRefundNotifyService>(() => new OrderRefundNotifyService());
        public static OrderRefundNotifyService GetInstance => _instance.Value;


        private OrderRefundNotifyService()
        { }
        #endregion

        public override string ActionUrl { get => "/customer/order/refund"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "退款通知"; set => throw new NotImplementedException(); }
    }
}
