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
    /// 海库ECM创建发货单服务
    /// </summary>
    public class HKECMOrderCreateService : HKECMService<HKECMOrderCreateResponse, HKECMOrderCreateRequest>
    {
        #region GetInstance
        private static Lazy<HKECMOrderCreateService> _instance = new Lazy<HKECMOrderCreateService>(() => new HKECMOrderCreateService());
        public static HKECMOrderCreateService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private string apiName = "创建发货单";
        private string msgType = "ecm_deliveryorder_create";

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
