using Jd.Api;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.RawDTO
{
    public class VopOrderSubmitOrderRequest : JdRequestBase<VopOrderSubmitOrderResponse>
    {
        public SubmitOrderOpenReq submitOrderOpenReq { get; set; }

        public override string ApiName
        {
            get { return "jingdong.vop.order.submitOrder"; }
        }
        protected override void PrepareParam(IDictionary<String, Object> parameters)
        {
            parameters.Add("submitOrderOpenReq", this.submitOrderOpenReq);
        }
    }
}
