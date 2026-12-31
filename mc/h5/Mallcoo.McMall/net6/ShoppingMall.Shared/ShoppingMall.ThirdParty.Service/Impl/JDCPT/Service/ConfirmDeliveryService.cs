using ShoppingMall.ThirdParty.Service.Model.JD;
using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDCPT.Service
{
    public class ConfirmDeliveryService : JDCPTBaseService<JDCPTResponseBase<CPT_ConfirmDeliveryResponse>, CPT_ConfirmDeliveryRequest>
    {
        #region GetInstance
        private static Lazy<ConfirmDeliveryService> _instance = new Lazy<ConfirmDeliveryService>(() => new ConfirmDeliveryService());
        public static ConfirmDeliveryService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion
        public override string ApiName { get => "订单确认收货API"; set => throw new NotImplementedException(); }
        public override string APIMethod { get => "jingdong.ctp.order.confirmDelivery"; set => throw new NotImplementedException(); }
        public override bool NeedAccessToken { get => true; set => throw new NotImplementedException(); }
    }
}
