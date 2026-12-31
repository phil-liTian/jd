using Jd.Api;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.RawDTO
{
    public class VopAfsCreateAfsApplyRequest : JdRequestBase<VopAfsCreateAfsApplyResponse>
    {
        public ApplyAfterSaleOpenReq applyAfterSaleOpenReq { get; set; }

        public override string ApiName
        {
            get { return "jingdong.vop.afs.createAfsApply"; }
        }
        protected override void PrepareParam(IDictionary<String, Object> parameters)
        {
            parameters.Add("applyAfterSaleOpenReq", this.applyAfterSaleOpenReq);
        }
    }
}
