using Jd.Api;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.RawDTO
{
    public class VopAfsUpdateSendInfoRequest : JdRequestBase<VopAfsUpdateSendInfoResponse>
    {
        public UpdateAfterSaleWayBillOpenReq updateAfterSaleWayBillOpenReq { get; set; }

        public override string ApiName
        {
            get { return "jingdong.vop.afs.updateSendInfo"; }
        }
        protected override void PrepareParam(IDictionary<String, Object> parameters)
        {
            parameters.Add("updateAfterSaleWayBillOpenReq", this.updateAfterSaleWayBillOpenReq);
        }
    }
}
