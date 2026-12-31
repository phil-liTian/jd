using System.Collections.Generic;
using Mallcoo.Aliyun.OnsMq.Core.SDK;

namespace Mallcoo.Aliyun.OnsMq.Core.Server
{
    /// <summary>
    /// 事务处理中间过程
    /// </summary>
    public interface ILocalTransactionServer
    {
        /// <summary>
        /// 维护消息的提交状态（建议复杂情况用数据库存储消息的状态）
        /// </summary>
        Dictionary<string, TransactionStatus> DicStatus { get; set; }

        /// <summary>
        /// 如果DoTransaction 一开始提交的状态是 UnKnown 那么就需要使用这个方法去改变DicStatus中消息的状态值
        /// 改变消息的提交状态
        /// </summary>
        /// <param name="messageId"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        bool ChangeTransactionStatus(string messageId, TransactionStatus status);

        /// <summary>
        /// 本地事务执行方法
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        TransactionStatus DoTransaction(Message value);

        /// <summary>
        /// 服务端回查状态
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        TransactionStatus CheckTransactionStatus(Message value);
    }
}