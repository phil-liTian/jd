using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.XFZS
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
        
        /// <summary>
        /// 控制模型应该如何响应函数调换，和场景配置超参里面functionCall 是同一字段。优先使用接口传的functionCall。
        /// </summary>
        public string FunctionCall { get; set; }

        /// <summary>
        /// functions 函数名称，名称和场景配置function配置里面的名称做匹配
        /// </summary>
        public IEnumerable<string> FunctionsNameList { get; set; }

        public GetChatRequest()
        {
            UserPromptList = new List<PromptModel>();
            InputList = new List<PromptModel>();
        }
    }
}
