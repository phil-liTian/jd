using Mc.PayCenter.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 基础数据请求
    /// </summary>
    public class GetBasicMessageRequest : RequestModel, ISearchKey
    {

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 消息类型
        /// </summary>
        public string MsgType { get; set; }

        /// <summary>
        /// 请求体,json字符串
        /// </summary>
        public string Body { get; set; }

        /// <summary>
        /// 基础请求渠道
        /// </summary>
        public ApplyCategories ApplyCategories { get; set; }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return MallId.ToString();
        }
    }
}
