using ShoppingMall.ThirdParty.Service.Impl.Aigc.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;

namespace ShoppingMall.ThirdParty.Service.Impl.Aigc.Request
{
    /// <summary>
    /// 获取aigc接口入参
    /// </summary>
    public class GetChatRequest
    {
        /// <summary>
        /// 场景Id
        /// </summary>
        public string ScenarioIdNo { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 会话ID
        /// </summary>
        public string SessionID { get; set; }


        /// <summary>
        /// 业务数据
        /// </summary>
        public string ExtraData { get; set; }

        /// <summary>
        /// 业务prompt
        /// </summary>
        public List<PromptModel> UserPromptList { get; set; }

        /// <summary>
        /// 用户输入
        /// </summary>
        public List<PromptModel> InputList { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        public GetChatRequest()
        {
            UserPromptList = new List<PromptModel>();
            InputList=new List<PromptModel>();
        }
    }
  
}
