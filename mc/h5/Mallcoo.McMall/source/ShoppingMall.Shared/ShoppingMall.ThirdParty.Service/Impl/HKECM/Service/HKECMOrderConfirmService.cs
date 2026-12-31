using ShoppingMall.ThirdParty.Service.Impl.HKECM.Request;
using ShoppingMall.ThirdParty.Service.Impl.HKECM.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.HKECM.Service
{
    /// <summary>
    /// 海库ECM发货单确认服务
    /// </summary>
    public class HKECMOrderConfirmService : HKECMService<HKECMOrderConfirmResponse, HKECMOrderConfirmRequest>
    {
        #region GetInstance
        private static Lazy<HKECMOrderConfirmService> _instance = new Lazy<HKECMOrderConfirmService>(() => new HKECMOrderConfirmService());
        public static HKECMOrderConfirmService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private string apiName = "确认发货单";
        private string msgType = "ecm_deliveryorder_confirm";

        public override string ApiName
        {
            get => apiName;
            set => apiName = value;
        }

        public override string MsgType
        {
            get => msgType;
            set => msgType = value;
        }
    }
}
