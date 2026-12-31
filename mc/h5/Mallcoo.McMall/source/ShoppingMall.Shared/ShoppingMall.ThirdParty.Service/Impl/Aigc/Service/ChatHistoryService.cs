using ShoppingMall.ThirdParty.Service.Impl.Aigc.Request;
using ShoppingMall.ThirdParty.Service.Impl.Aigc.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.Aigc.Service
{
    /// <summary>
    /// 获取会话历史
    /// </summary>
    public class ChatHistoryService:AigcService<PageModel<ChatHistoryModel>, ChatHistoryRequest>
    {
        #region GetInstance

        private static Lazy<ChatHistoryService> _instance = new Lazy<ChatHistoryService>(() => new ChatHistoryService());
        public static ChatHistoryService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        private ChatHistoryService() { }

        #endregion

        public override string ActionUrl { get => "/textHistory/getHistory"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "获取会话历史"; set => throw new NotImplementedException(); }


    }
}
