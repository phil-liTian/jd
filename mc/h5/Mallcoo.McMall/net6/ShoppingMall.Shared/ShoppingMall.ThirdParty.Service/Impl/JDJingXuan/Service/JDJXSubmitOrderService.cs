using ShoppingMall.ThirdParty.Service.Impl.JDJingXuan.Request;
using ShoppingMall.ThirdParty.Service.Impl.JDJingXuan.Response;

namespace ShoppingMall.ThirdParty.Service.Impl.JDJingXuan.Service
{
    /// <summary>
    /// 权益包下单接口
    /// </summary>
    public class JDJXSubmitOrderService : JDJXService<JDJXSubmitOrderModel, JDJXSubmitOrderRequest>
    {

        #region GetInstance

        private static Lazy<JDJXSubmitOrderService> _instance = new Lazy<JDJXSubmitOrderService>(() => new JDJXSubmitOrderService());
        public static JDJXSubmitOrderService GetInstance => _instance.Value;



        private JDJXSubmitOrderService()
        { }
        #endregion

        protected override string ActionUrl => "activity-front/act/tob/platform/submitOrder";

        protected override string ApiName => "权益包下单接口";
    }
}
