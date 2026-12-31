using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 获取支付渠道的基础配置
    /// </summary>
    public class GetChannelConfigRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 支付渠道的枚举
        /// </summary>
        public int ChannelId { get; set; }

        /// <summary>
        /// searchKey
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return ChannelId.ToString();
        }
    }
}
