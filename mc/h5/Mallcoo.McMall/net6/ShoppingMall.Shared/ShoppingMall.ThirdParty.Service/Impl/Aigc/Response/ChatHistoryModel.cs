using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.Aigc.Response
{
    /// <summary>
    /// 历史会话
    /// </summary>
    public class ChatHistoryModel
    {

        /// <summary>
        /// ai回答内容
        /// </summary>
        public List<ChoiceModel> ChoiceList { get; set; }

        /// <summary>
        /// 用户输入内容
        /// </summary>
        public List<PromptEntity> UserInput { get; set; }

        /// <summary>
        /// 业务数据
        /// </summary>
        public string ExtraData { get; set; }

        /// <summary>
        /// 会话ID 
        /// </summary>
        public string SessionID { get; set; }

        /// <summary>
        /// 会话时间
        /// </summary>
        public DateTime CreateTime { get; set; }
    }
}
