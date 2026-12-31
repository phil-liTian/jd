using Jd.Api;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.RawDTO
{
    public class VopOrderConfirmReceiveByOrderRequest : JdRequestBase<VopOrderConfirmReceiveByOrderResponse>
    {
        public string thirdOrderId { get; set; }

        public long? jdOrderId { get; set; }

        public override string ApiName => "jingdong.vop.order.confirmReceiveByOrder";

        protected override void PrepareParam(IDictionary<string, object> parameters)
        {
            parameters.Add("thirdOrderId", thirdOrderId);
            parameters.Add("jdOrderId", jdOrderId);
        }
    }
}
