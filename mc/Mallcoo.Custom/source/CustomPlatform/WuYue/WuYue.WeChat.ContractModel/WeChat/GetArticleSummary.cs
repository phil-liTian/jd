using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.WeChat.ContractModel.WeChat
{
   public  class GetArticleSummaryRequest : BaseWeChatRequest
    {
        public GetArticleSummaryRequest(string accessToken = "", BaseWeChatRequest request = null) : base(accessToken)
        {
            Action = "datacube/getarticlesummary?access_token=";
            if (request != null)
            {
                LoadForBaseWeChatRequest(request);
            }
        }
    }
    public class GetArticleSummaryResponse : BaseWeChatResponse<GetArticleSummaryModel>
    {

    }

    public class GetArticleSummaryModel : BaseWeChatResponseListItemModel
    {
        public int int_page_read_user { get; set; }
        public int int_page_read_count { get; set; }
        public int ori_page_read_user { get; set; }
        public int ori_page_read_count { get; set; }
        public int share_user { get; set; }
        public int share_count { get; set; }
        public int add_to_fav_user { get; set; }
        public int add_to_fav_count { get; set; }
        public string title { get; set; }

        public int target_user { get; set; }
        public string msgid { get; set; }
    }
}
