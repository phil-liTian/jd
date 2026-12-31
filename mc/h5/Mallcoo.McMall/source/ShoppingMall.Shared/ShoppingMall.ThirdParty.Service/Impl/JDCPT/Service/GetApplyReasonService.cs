using ShoppingMall.ThirdParty.Service.Model.JD;
using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_AFSSale;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDCPT.Service
{
    public class GetApplyReasonService : JDCPTBaseService<JDCPTResponseBase<List<CPT_GetApplyReasonResponse>>, CPT_GetApplyReasonRequest>
    {
        #region GetInstance
        private static Lazy<GetApplyReasonService> _instance = new Lazy<GetApplyReasonService>(() => new GetApplyReasonService());
        public static GetApplyReasonService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion
        public override string ApiName { get => "获取售后申请原因列表API"; set => throw new NotImplementedException(); }
        public override string APIMethod { get => "jingdong.ctp.afs.operate.apply.getApplyReason"; set => throw new NotImplementedException(); }
        public override bool NeedAccessToken { get => true; set => throw new NotImplementedException(); }
    }
}
