using Jd.Api;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.RawDTO
{
    public class VopMessageDeleteClientMsgByIdListRequest : JdRequestBase<VopMessageDeleteClientMsgByIdListResponse>
    {
        public string id { get; set; }

        public override string ApiName => "jingdong.vop.message.deleteClientMsgByIdList";

        protected override void PrepareParam(IDictionary<string, object> parameters)
        {
            parameters.Add("id", id);
        }
    }
}
