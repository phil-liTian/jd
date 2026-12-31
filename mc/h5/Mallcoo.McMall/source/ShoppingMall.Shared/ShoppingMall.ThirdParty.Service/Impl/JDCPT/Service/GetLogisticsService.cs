using ShoppingMall.ThirdParty.Service.Model.JD;
using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDCPT.Service
{
    public class GetLogisticsService : JDCPTBaseService<JDCPTResponseBase<List<CPT_GetLogisticsResponse>>, CPT_GetLogisticsRequest>
    {
        #region GetInstance
        private static Lazy<GetLogisticsService> _instance = new Lazy<GetLogisticsService>(() => new GetLogisticsService());
        public static GetLogisticsService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion
        public override string ApiName { get => "获取订单物流轨迹API"; set => throw new NotImplementedException(); }
        public override string APIMethod { get => "jingdong.ctp.order.getLogistics"; set => throw new NotImplementedException(); }
        public override bool NeedAccessToken { get => true; set => throw new NotImplementedException(); }
    }
}
