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
    /// 海库ECM发货单取消服务
    /// </summary>
    public class HKECMOrderCancelService : HKECMService<HKECMOrderCancelResponse, HKECMOrderCancelRequest>
    {
        #region GetInstance
        private static Lazy<HKECMOrderCancelService> _instance = new Lazy<HKECMOrderCancelService>(() => new HKECMOrderCancelService());
        public static HKECMOrderCancelService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private string apiName = "取消发货单";
        private string msgType = "ecm_order_cancel";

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
