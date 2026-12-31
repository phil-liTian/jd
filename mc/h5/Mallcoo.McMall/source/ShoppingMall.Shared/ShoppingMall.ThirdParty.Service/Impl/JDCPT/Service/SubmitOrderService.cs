using ShoppingMall.ThirdParty.Service.Model.JD;
using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDCPT.Service
{
    public class SubmitOrderService : JDCPTBaseService<JDCPTResponseBase<CPT_SubmitOrderResponse>, CPT_SubmitOrderRequest>
    {
        #region GetInstance
        private static Lazy<SubmitOrderService> _instance = new Lazy<SubmitOrderService>(() => new SubmitOrderService());
        public static SubmitOrderService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion
        public override string ApiName { get => "订单创建API"; set => throw new NotImplementedException(); }
        public override string APIMethod { get => "jingdong.ctp.order.submitOrder"; set => throw new NotImplementedException(); }
        public override bool NeedAccessToken { get => true; set => throw new NotImplementedException(); }
    }
}
