using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    public class MessageModel
    {
    }

    /// <summary>
    /// 获取用户APP消息未读条数
    /// </summary>
    public class GetCountResponse: ResponseModel<int>
    {

    }

    /// <summary>
    /// 消息历史
    /// </summary>
    /// <remarks>
    /// 原定义在消息中心1.0的 Mc.MessageCenter.Protocol.Std 包中，消息中心1.0下线后改为本地定义。
    /// 字段名/类型与原来完全一致，保证接口返回的JSON结构不变。
    /// </remarks>
    public class MessageHistory
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Redirect { get; set; }
        public string Message { get; set; }
        public bool IsUnRead { get; set; }
        public string SendTime { get; set; }
        public string PageTime { get; set; }
    }

    /// <summary>
    /// 消息列表
    /// </summary>
    public class MessageHistoryPageModel
    {
        /// <summary>
        /// 是否分页
        /// </summary>
        public bool IsPage { get; set; }
        /// <summary>
        /// 最后一条信息
        /// </summary>
        public MessageHistory LastMsg { get; set; }
        /// <summary>
        /// 信息列表
        /// </summary>
        public List<MessageHistory> MsgList { get; set; }
        /// <summary>
        /// 当前页数
        /// </summary>
        public int PageIndex { get; set; }
        /// <summary>
        /// 一页多少条
        /// </summary>
        public int PageSize { get; set; }
        /// <summary>
        /// 总条数
        /// </summary>
        public long TotalCount { get; set; }
    }

    public class GetMessageHistoryPageResponse : ResponseModel<MessageHistoryPageModel>
    {

    }

    public class GetDataIsTrueResponse : ResponseModel<bool>
    {

    }
}
