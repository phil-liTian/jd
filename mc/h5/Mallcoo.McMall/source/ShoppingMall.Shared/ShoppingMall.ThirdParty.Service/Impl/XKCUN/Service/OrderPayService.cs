using ShoppingMall.ThirdParty.Service.Impl.XKCUN.Request;
using ShoppingMall.ThirdParty.Service.Impl.XKCUN.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.XKCUN.Service
{
    /// <summary>
    /// 订单支付
    /// </summary>
    public class OrderPayService : XKCUNService<OrderPayDto, OrderPayRequest>
    {

        #region GetInstance
        private static Lazy<OrderPayService> _instance = new Lazy<OrderPayService>(() => new OrderPayService());
        public static OrderPayService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private string _ActionUrl = "?s=openapiOrderPay";

        private string _ApiName = "订单支付";

        public override string ActionUrl
        {
            get => _ActionUrl;
            set => _ActionUrl = value;
        }

        public override string ApiName
        {
            get => _ApiName;
            set => _ApiName = value;
        }
    }
}
