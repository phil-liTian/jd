using Jd.Api;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.RawDTO
{
    public class VopOrderCheckAccountBalanceRequest : JdRequestBase<VopOrderCheckAccountBalanceResponse>
    {
        public override string ApiName => "jingdong.vop.order.checkAccountBalance";

        protected override void PrepareParam(IDictionary<string, object> parameters)
        {
        }
    }
}
