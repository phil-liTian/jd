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
    /// 海库ECM发货单查询
    /// </summary>
    public class HKECMOrderQueryService : HKECMService<HKECMOrderQueryResponse, HKECMOrderQueryRequest>
    {
        #region GetInstance
        private static Lazy<HKECMOrderQueryService> _instance = new Lazy<HKECMOrderQueryService>(() => new HKECMOrderQueryService());
        public static HKECMOrderQueryService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private string apiName = "查询发货单";
        private string msgType = "ecm_deliveryorder_query";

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
