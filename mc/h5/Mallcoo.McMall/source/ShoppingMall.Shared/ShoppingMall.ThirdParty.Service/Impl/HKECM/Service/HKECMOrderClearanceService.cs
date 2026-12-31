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
    /// 海库ECM发货单清关状态服务
    /// </summary>
    public class HKECMOrderClearanceService : HKECMService<HKECMOrderClearanceResponse, HKECMOrderClearanceRequest>
    {
        #region GetInstance
        private static Lazy<HKECMOrderClearanceService> _instance = new Lazy<HKECMOrderClearanceService>(() => new HKECMOrderClearanceService());
        public static HKECMOrderClearanceService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private string apiName = "发货单清关状态";
        private string msgType = "ecm_customs_clearance";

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
