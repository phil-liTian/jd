using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.WeChat.ContractModel.WeChat
{
    public class GetUserSummaryRequest : BaseWeChatRequest
    {
        public GetUserSummaryRequest(string accessToken = "", BaseWeChatRequest request = null) : base(accessToken)
        {
            Action = "datacube/getusersummary?access_token=";
            if (request != null)
            {
                LoadForBaseWeChatRequest(request);
            }
        }
    }

    public class GetUserSummaryResponse : BaseWeChatResponse<GetUserSummaryModel>
    {

    }

    public class GetUserSummaryModel : BaseWeChatResponseListItemModel
    {
        public int user_source { get; set; }
        public int new_user { get; set; }
        public int cancel_user { get; set; }
    }
}
