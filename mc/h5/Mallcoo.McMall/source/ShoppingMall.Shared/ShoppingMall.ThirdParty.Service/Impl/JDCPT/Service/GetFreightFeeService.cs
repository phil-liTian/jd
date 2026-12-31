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
    public class GetFreightFeeService : JDCPTBaseService<JDCPTResponseBase<CPT_GetFreightFeeResponse>, CPT_GetFreightFeeRequest>
    {
        #region GetInstance
        private static Lazy<GetFreightFeeService> _instance = new Lazy<GetFreightFeeService>(() => new GetFreightFeeService());
        public static GetFreightFeeService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion
        public override string ApiName { get => "获取运费API"; set => throw new NotImplementedException(); }
        public override string APIMethod { get => "jingdong.ctp.order.getFreightFee"; set => throw new NotImplementedException(); }
        public override bool NeedAccessToken { get => true; set => throw new NotImplementedException(); }

        public CPT_GetFreightFeeRequest GetRequest(ApiFreightFeeParam param, ThirdApiType thirdApiType)
        {
            CPT_GetFreightFeeRequest request = new CPT_GetFreightFeeRequest()
            {
                protocol = JDCPTService.GetInstance.GetProtocol(thirdApiType),
                apiFreightFeeParam = param
            };
            return request;
        }
    }
}
