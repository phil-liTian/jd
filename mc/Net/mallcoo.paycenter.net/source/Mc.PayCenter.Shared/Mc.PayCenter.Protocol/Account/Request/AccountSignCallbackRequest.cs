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
    /// 签约回调
    /// 签约回调可以被业务主动调用
    /// </summary>
    public class AccountSignCallbackRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int PayChannel { get; set; }

        /// <summary>
        /// 通知内容
        /// </summary>
        public string Notify { get; set; }

        /// <summary>
        /// Tracing Search Key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return PayChannel.ToString();
        }
    }
}
