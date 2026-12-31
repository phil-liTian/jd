using Jd.Api;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.RawDTO
{
    public class QueryAfterSaleAddressOpenRequest : JdRequestBase<QueryAfterSaleAddressOpenResponse>
    {
        public QueryAfterSaleAddressOpenReq queryAfterSaleAddressOpenReq { get; set; }

        public override string ApiName
        {
            get { return "jingdong.vop.afs.queryAfsAddressInfos"; }
        }
        protected override void PrepareParam(IDictionary<String, Object> parameters)
        {
            parameters.Add("queryAfterSaleAddressOpenReq", this.queryAfterSaleAddressOpenReq);
        }
    }
}
