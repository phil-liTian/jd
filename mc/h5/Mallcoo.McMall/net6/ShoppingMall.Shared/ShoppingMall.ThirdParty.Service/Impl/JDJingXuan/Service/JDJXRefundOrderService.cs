using ShoppingMall.ThirdParty.Service.Impl.JDJingXuan.Request;
using ShoppingMall.ThirdParty.Service.Impl.JDJingXuan.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDJingXuan.Service
{
    /// <summary>
    /// 权益对外退单接口
    /// </summary>
    public class JDJXRefundOrderService : JDJXService<JDJXRefundOrderModel, JDJXRefundOrderRequest>
    {
        #region GetInstance

        private static Lazy<JDJXRefundOrderService> _instance = new Lazy<JDJXRefundOrderService>(() => new JDJXRefundOrderService());
        public static JDJXRefundOrderService GetInstance => _instance.Value;

        private JDJXRefundOrderService()
        { }
        #endregion

        protected override string ActionUrl => "activity-front/act/tob/platform/refundOrder";

        protected override string ApiName => "权益对外退单接口";
    }
}
