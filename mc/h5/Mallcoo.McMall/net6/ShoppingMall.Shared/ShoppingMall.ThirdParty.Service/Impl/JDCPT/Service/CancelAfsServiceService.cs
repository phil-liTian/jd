using ShoppingMall.ThirdParty.Service.Model.JD;
using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_AFSSale;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDCPT.Service
{
    public class CancelAfsServiceService : JDCPTBaseService<JDCPTResponseBase<CPT_CancelAfsServiceResponse>, CPT_CancelAfsServiceRequest>
    {
        #region GetInstance
        private static Lazy<CancelAfsServiceService> _instance = new Lazy<CancelAfsServiceService>(() => new CancelAfsServiceService());
        public static CancelAfsServiceService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion
        public override string ApiName { get => "售后服务单取消API"; set => throw new NotImplementedException(); }
        public override string APIMethod { get => "jingdong.ctp.afs.servicenbill.cancelAfsService"; set => throw new NotImplementedException(); }
        public override bool NeedAccessToken { get => true; set => throw new NotImplementedException(); }
    }
}
