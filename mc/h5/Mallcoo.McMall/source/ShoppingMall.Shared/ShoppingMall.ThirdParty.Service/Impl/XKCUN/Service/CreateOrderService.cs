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
    /// 创建订单
    /// </summary>
    public class CreateOrderService : XKCUNService<CreateOrderDto, CreateOrderRequest>
    {

        #region GetInstance
        private static Lazy<CreateOrderService> _instance = new Lazy<CreateOrderService>(() => new CreateOrderService());
        public static CreateOrderService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private string _ActionUrl = "?s=openapiCreateOrder";

        private string _ApiName = "创建订单";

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
