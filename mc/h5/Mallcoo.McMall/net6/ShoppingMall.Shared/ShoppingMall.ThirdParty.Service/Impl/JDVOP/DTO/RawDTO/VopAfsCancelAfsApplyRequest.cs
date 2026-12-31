using Jd.Api;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.RawDTO
{
    public class VopAfsCancelAfsApplyRequest : JdRequestBase<VopAfsCancelAfsApplyResponse>
    {
        public string thirdApplyId { get; set; }

        public string remark { get; set; }

        public long? orderId { get; set; }

        public override string ApiName => "jingdong.vop.afs.cancelAfsApply";

        protected override void PrepareParam(IDictionary<string, object> parameters)
        {
            parameters.Add("thirdApplyId", thirdApplyId);
            parameters.Add("remark", remark);
            parameters.Add("orderId", orderId);
        }
    }
}
