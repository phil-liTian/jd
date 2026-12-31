using Jd.Api;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.RawDTO
{
    public class VopAfsGetComponentUrlRequest : JdRequestBase<VopAfsGetComponentUrlResponse>
    {
        public string ext { get; set; }

        public int? componentType { get; set; }

        public override string ApiName => "jingdong.vop.afs.getComponentUrl";

        protected override void PrepareParam(IDictionary<string, object> parameters)
        {
            parameters.Add("ext", ext);
            parameters.Add("componentType", componentType);
        }
    }
}
