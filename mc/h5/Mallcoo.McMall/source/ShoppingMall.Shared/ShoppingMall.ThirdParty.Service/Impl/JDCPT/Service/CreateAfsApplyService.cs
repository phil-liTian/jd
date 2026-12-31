using ShoppingMall.Enum;
using ShoppingMall.ThirdParty.Service.Impl.JD;
using ShoppingMall.ThirdParty.Service.Model.JD;
using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_AFSSale;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDCPT.Service
{
    public class CreateAfsApplyService : JDCPTBaseService<JDCPTResponseBase<CPT_CreateAfsApplyResponse>, CPT_CreateAfsApplyRequest>
    {
        #region GetInstance
        private static Lazy<CreateAfsApplyService> _instance = new Lazy<CreateAfsApplyService>(() => new CreateAfsApplyService());
        public static CreateAfsApplyService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion
        public override string ApiName { get => "售后服务单申请API"; set => throw new NotImplementedException(); }
        public override string APIMethod { get => "jingdong.ctp.afs.operate.apply.createAfsApply"; set => throw new NotImplementedException(); }
        public override bool NeedAccessToken { get => true; set => throw new NotImplementedException(); }

        public CPT_CreateAfsApplyRequest GetRequest(AfsApplyParam param, ThirdApiType thirdApiType)
        {
            CPT_CreateAfsApplyRequest request = new CPT_CreateAfsApplyRequest()
            {
                ctpProtocol = JDCPTService.GetInstance.GetProtocol(thirdApiType),
                afsApplyParam = param
            };
            return request;
        }
    }
}
