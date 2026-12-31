using ShoppingMall.Enum;
using ShoppingMall.ThirdParty.Service.Impl.JD;
using ShoppingMall.ThirdParty.Service.Model.JD;
using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Product;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDCPT.Service
{
    public class GetTaxInfoService : JDCPTBaseService<JDCPTResponseBase<CPT_GetTaxInfoResponse>, CPT_GetTaxInfoRequest>
    {
        #region GetInstance
        private static Lazy<GetTaxInfoService> _instance = new Lazy<GetTaxInfoService>(() => new GetTaxInfoService());
        public static GetTaxInfoService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion
        public override string ApiName { get => "获取税费信息API"; set => throw new NotImplementedException(); }
        public override string APIMethod { get => "jingdong.ctp.order.getTaxInfo"; set => throw new NotImplementedException(); }
        public override bool NeedAccessToken { get => true; set => throw new NotImplementedException(); }

        public CPT_GetTaxInfoRequest GetRequest(ApiTaxParam param, ThirdApiType thirdApiType)
        {
            param.pin = ConfigurationManager.AppSettings["JDCPTOrder_Pin"];
            CPT_GetTaxInfoRequest request = new CPT_GetTaxInfoRequest()
            {
                ctpProtocol = JDCPTService.GetInstance.GetProtocol(thirdApiType),
                param = param
            };

            return request;
        }
    }
}
