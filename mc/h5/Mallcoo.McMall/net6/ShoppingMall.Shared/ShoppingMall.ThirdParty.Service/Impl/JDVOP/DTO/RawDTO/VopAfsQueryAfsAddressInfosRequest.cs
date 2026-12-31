using Jd.Api;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.RawDTO
{
    public class VopAfsQueryAfsAddressInfosRequest : JdRequestBase<VopAfsQueryAfsAddressInfosResponse>
    {
        public string thirdApplyId { get; set; }

        public long? orderId { get; set; }

        public string customerPin { get; set; }

        public override string ApiName => "jingdong.vop.afs.queryAfsAddressInfos";

        protected override void PrepareParam(IDictionary<string, object> parameters)
        {
            parameters.Add("thirdApplyId", thirdApplyId);
            parameters.Add("orderId", orderId);
            parameters.Add("customerPin", customerPin);
        }
    }
}
