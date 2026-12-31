using Jd.Api;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.RawDTO
{
    public class VopMessageQueryTransByVopNormalRequest : JdRequestBase<VopMessageQueryTransByVopNormalResponse>
    {
        public string type { get; set; }

        public int? readType { get; set; }

        public override string ApiName => "jingdong.vop.message.queryTransByVopNormal";

        protected override void PrepareParam(IDictionary<string, object> parameters)
        {
            parameters.Add("type", type);
            parameters.Add("readType", readType);
        }
    }
}
