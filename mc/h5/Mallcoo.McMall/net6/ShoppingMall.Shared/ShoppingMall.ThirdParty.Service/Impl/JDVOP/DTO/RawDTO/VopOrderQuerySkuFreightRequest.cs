using Jd.Api;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.RawDTO
{
    public class VopOrderQuerySkuFreightRequest : JdRequestBase<VopOrderQuerySkuFreightResponse>
    {
        public FreightQueryOpenReq freightQueryOpenReq { get; set; }

        public override string ApiName
        {
            get { return "jingdong.vop.order.querySkuFreight"; }
        }
        protected override void PrepareParam(IDictionary<String, Object> parameters)
        {
            parameters.Add("freightQueryOpenReq", this.freightQueryOpenReq);
        }
    }
}
