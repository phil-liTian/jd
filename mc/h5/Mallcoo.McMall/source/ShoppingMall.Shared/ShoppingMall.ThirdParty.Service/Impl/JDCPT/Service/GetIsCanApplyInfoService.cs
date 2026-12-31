using ShoppingMall.ThirdParty.Service.Model.JD;
using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_AFSSale;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDCPT.Service
{
    public class GetIsCanApplyInfoService : JDCPTBaseService<JDCPTResponseBase<CPT_GetIsCanApplyInfoResponse>, CPT_GetIsCanApplyInfoRequest>
    {
        #region GetInstance
        private static Lazy<GetIsCanApplyInfoService> _instance = new Lazy<GetIsCanApplyInfoService>(() => new GetIsCanApplyInfoService());
        public static GetIsCanApplyInfoService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion
        public override string ApiName { get => "查询订单是否可申请售后API"; set => throw new NotImplementedException(); }
        public override string APIMethod { get => "jingdong.ctp.afs.operate.apply.getIsCanApplyInfo"; set => throw new NotImplementedException(); }
        public override bool NeedAccessToken { get => true; set => throw new NotImplementedException(); }
    }
}
