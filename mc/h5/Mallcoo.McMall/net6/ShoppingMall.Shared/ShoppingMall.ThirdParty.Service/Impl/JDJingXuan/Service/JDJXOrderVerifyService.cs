using ShoppingMall.ThirdParty.Service.Impl.JDJingXuan.Request;
using ShoppingMall.ThirdParty.Service.Impl.JDJingXuan.Response;

namespace ShoppingMall.ThirdParty.Service.Impl.JDJingXuan.Service
{
    /// <summary>
    /// PLUS权益对外校验
    /// </summary>
    public class JDJXOrderVerifyService : JDJXService<JDJXOrderVerifyModel, JDJXOrderVerifyRequest>
    {
        #region GetInstance

        private static Lazy<JDJXOrderVerifyService> _instance = new Lazy<JDJXOrderVerifyService>(() => new JDJXOrderVerifyService());
        public static JDJXOrderVerifyService GetInstance => _instance.Value;

        private JDJXOrderVerifyService()
        { }
        #endregion
        protected override string ActionUrl => "activity-front/act/tob/platform/orderVerify";

        protected override string ApiName => "PLUS权益对外校验";
    }
}
