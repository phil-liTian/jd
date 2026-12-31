using ShoppingMall.ThirdParty.Service.Impl.JDJingXuan.Request;
using ShoppingMall.ThirdParty.Service.Impl.JDJingXuan.Response;

namespace ShoppingMall.ThirdParty.Service.Impl.JDJingXuan.Service
{
    /// <summary>
    /// 权益包订单查询接口
    /// </summary>
    public class JDJXQueryPackageOrderService : JDJXService<JDJXQueryPackageOrderModel, JDJXQueryPackageOrderRequest>
    {
        #region GetInstance

        private static Lazy<JDJXQueryPackageOrderService> _instance = new Lazy<JDJXQueryPackageOrderService>(() => new JDJXQueryPackageOrderService());
        public static JDJXQueryPackageOrderService GetInstance => _instance.Value;



        private JDJXQueryPackageOrderService()
        { }
        #endregion


        protected override string ActionUrl => "activity-front/act/tob/platform/queryPackageOrder";

        protected override string ApiName => " 权益包订单查询接口";
    }
}
