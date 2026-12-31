using ShoppingMall.ThirdParty.Service.Model.JD;
using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_AFSSale;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDCPT.Service
{
    public class GetLogisticsAddressService : JDCPTBaseService<JDCPTResponseBase<CPT_GetLogisticsAddressResponse>, CPT_GetLogisticsAddressRequest>
    {
        #region GetInstance
        private static Lazy<GetLogisticsAddressService> _instance = new Lazy<GetLogisticsAddressService>(() => new GetLogisticsAddressService());
        public static GetLogisticsAddressService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion
        public override string ApiName { get => "获取售后服务单回寄地址API"; set => throw new NotImplementedException(); }
        public override string APIMethod { get => "jingdong.ctp.afs.logistics.getLogisticsAddress"; set => throw new NotImplementedException(); }
        public override bool NeedAccessToken { get => true; set => throw new NotImplementedException(); }
    }
}
