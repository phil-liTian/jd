using ShoppingMall.ThirdParty.Service.Model.JD;
using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_AFSSale;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDCPT.Service
{
    public class GetAfsServiceDetailService : JDCPTBaseService<JDCPTResponseBase<CPT_GetAfsServiceDetailResponse>, CPT_GetAfsServiceDetailRequest>
    {
        #region GetInstance
        private static Lazy<GetAfsServiceDetailService> _instance = new Lazy<GetAfsServiceDetailService>(() => new GetAfsServiceDetailService());
        public static GetAfsServiceDetailService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion
        public override string ApiName { get => "获取售后服务单详情API"; set => throw new NotImplementedException(); }
        public override string APIMethod { get => "jingdong.ctp.afs.servicenbill.getAfsServiceDetail"; set => throw new NotImplementedException(); }
        public override bool NeedAccessToken { get => true; set => throw new NotImplementedException(); }
    }
}
