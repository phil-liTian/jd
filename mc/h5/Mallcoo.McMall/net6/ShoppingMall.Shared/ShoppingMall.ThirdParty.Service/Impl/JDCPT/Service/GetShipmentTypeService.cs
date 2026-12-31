using ShoppingMall.ThirdParty.Service.Model.JD;
using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDCPT.Service
{
    public class GetShipmentTypeService : JDCPTBaseService<JDCPTResponseBase<CPT_GetShipmentTypeResponse>, CPT_GetShipmentTypeRequest>
    {
        #region GetInstance
        private static Lazy<GetShipmentTypeService> _instance = new Lazy<GetShipmentTypeService>(() => new GetShipmentTypeService());
        public static GetShipmentTypeService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion
        public override string ApiName { get => "获取配送方式API"; set => throw new NotImplementedException(); }
        public override string APIMethod { get => "jingdong.ctp.order.getShipmentType"; set => throw new NotImplementedException(); }
        public override bool NeedAccessToken { get => true; set => throw new NotImplementedException(); }
    }
}
