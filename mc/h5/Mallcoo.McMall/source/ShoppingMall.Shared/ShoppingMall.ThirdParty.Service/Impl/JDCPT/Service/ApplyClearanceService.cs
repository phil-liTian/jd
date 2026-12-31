using ShoppingMall.Enum;
using ShoppingMall.ThirdParty.Service.Impl.JD;
using ShoppingMall.ThirdParty.Service.Model.JD;
using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDCPT.Service
{
    public class ApplyClearanceService : JDCPTBaseService<JDCPTResponseBase<CPT_ApplyClearanceResponse>, CPT_ApplyClearanceRequest>
    {
        #region GetInstance
        private static Lazy<ApplyClearanceService> _instance = new Lazy<ApplyClearanceService>(() => new ApplyClearanceService());
        public static ApplyClearanceService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion
        public override string ApiName { get => "申请清关接口"; set => throw new NotImplementedException(); }
        public override string APIMethod { get => "jingdong.ctp.order.applyClearance"; set => throw new NotImplementedException(); }
        public override bool NeedAccessToken { get => true; set => throw new NotImplementedException(); }

        public CPT_ApplyClearanceRequest GetRequest(ApiClearanceParam param, ThirdApiType thirdApiType)
        {
            CPT_ApplyClearanceRequest request = new CPT_ApplyClearanceRequest()
            {
                protocol = JDCPTService.GetInstance.GetProtocol(thirdApiType),
                param = param
            };
            return request;
        }
    }
}
