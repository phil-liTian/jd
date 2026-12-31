using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 招商银行用户签约成功通知
    /// </summary>
    public class CmbUserSignCallBackRequest : RequestModel
    {
        /// <summary>
        /// 支付通知字符串
        /// </summary>
        public string NotifyStr { get; set; }
    }
}
