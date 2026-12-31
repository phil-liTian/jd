using ShoppingMall.ThirdParty.Service.Impl.XKCUN.Request;
using ShoppingMall.ThirdParty.Service.Impl.XKCUN.Response;
using System;

namespace ShoppingMall.ThirdParty.Service.Impl.XKCUN.Service
{
    /// <summary>
    /// 券码退款申请
    /// </summary>
    public class OrderCodeRefundService: XKCUNService<OrderCodeRefundDto, OrderCodeRefundRequest>
    {
        #region GetInstance
        private static Lazy<OrderCodeRefundService> _instance = new Lazy<OrderCodeRefundService>(() => new OrderCodeRefundService());
        public static OrderCodeRefundService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private string _ActionUrl = "?s=openapiOrderCodeRefund";
        private string _ApiName = "券码退款申请";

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
