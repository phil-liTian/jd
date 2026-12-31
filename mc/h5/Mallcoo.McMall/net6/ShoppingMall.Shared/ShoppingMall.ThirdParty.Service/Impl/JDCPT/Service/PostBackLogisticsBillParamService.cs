using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_AFSSale;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDCPT.Service
{
    public class PostBackLogisticsBillParamService : JDCPTBaseService<CPT_PostBackLogisticsBillParamResponse, CPT_PostBackLogisticsBillParamRequest>
    {
        #region GetInstance
        private static Lazy<PostBackLogisticsBillParamService> _instance = new Lazy<PostBackLogisticsBillParamService>(() => new PostBackLogisticsBillParamService());
        public static PostBackLogisticsBillParamService GetInstance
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
    }
}
