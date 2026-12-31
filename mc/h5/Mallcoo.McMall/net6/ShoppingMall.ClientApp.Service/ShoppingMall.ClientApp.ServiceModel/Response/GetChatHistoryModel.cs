using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Response
{
    /// <summary>
    /// 会话历史
    /// </summary>
    public class GetChatHistoryModel
    {
        /// <summary>
        /// 会话ID 仅第一次返回
        /// </summary>
        public string SessionID { get; set; }

        /// <summary>
        /// 历史会话
        /// </summary>
        public List<ChatHistory> Histories{get;set;}


        public GetChatHistoryModel()
        {
            Histories=new List<ChatHistory>();
        }
    }

    /// <summary>
    /// 历史会话
    /// </summary>
    public class ChatHistory {
        /// <summary>
        /// 用户提问展示类型 1 文本  2 定制单小卡片
        /// </summary>
        public int ShowType { get; set; }

        /// <summary>
        /// 用户提问内容
        /// </summary>
        public string UserContent { get; set; }

        /// <summary>
        /// 系统回答内容
        /// </summary>
        public string SystemContent { get; set; }
       
    }
}
