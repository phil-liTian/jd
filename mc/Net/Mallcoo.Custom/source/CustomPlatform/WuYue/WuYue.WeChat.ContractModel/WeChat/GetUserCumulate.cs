using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.WeChat.ContractModel.WeChat
{
    public class GetUserCumulateRequest : BaseWeChatRequest
    {
        public GetUserCumulateRequest(string accessToken = "", BaseWeChatRequest request = null) : base(accessToken)
        {
            Action = "datacube/getusercumulate?access_token=";
            if (request != null)
            {
                LoadForBaseWeChatRequest(request);
            }
        }
    }

    public class GetUserCumulateResponse : BaseWeChatResponse<GetUserCumulateModel>
    {

    }

    public class GetUserCumulateModel : BaseWeChatResponseListItemModel
    {
        public long cumulate_user { get; set; }
    }
}
