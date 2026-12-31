using Mc.Mall.ClientApp.Service.ContractModel;
using System.Collections.Generic;

namespace Mc.Mall.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 消息接口统一空结果
    /// </summary>
    /// <remarks>
    /// 消息中心1.0（msg.service.mallcoo.cn）已下线，消息相关接口保留路由与出入参不变，
    /// 统一返回空数据 + 成功，避免客户端拿到异常或空字段。
    /// </remarks>
    internal static class MessageResultHelper
    {
        /// <summary>
        /// 构造空的消息列表分页结果
        /// </summary>
        /// <remarks>
        /// MsgList 必须是空集合而不是 null：序列化配置了 NullValueHandling.Ignore，
        /// 为 null 会让该字段整个从 JSON 中消失，客户端遍历时会空引用。
        /// </remarks>
        public static MessageHistoryPageModel EmptyPage(bool isPaging, int pageIndex, int pageSize)
        {
            return new MessageHistoryPageModel
            {
                IsPage = isPaging,
                PageIndex = pageIndex,
                PageSize = pageSize,
                TotalCount = 0,
                MsgList = new List<MessageHistory>(),
                LastMsg = null
            };
        }
    }
}
