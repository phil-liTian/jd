using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.ClientApp.API.ContractModel
{
    public class WxTradeCallBackRequest: RequestModel
    {
        /// <summary>
        /// 支付通知字符串
        /// </summary>
        public string NotifyStr { get; set; }
        /// <summary>
        /// 加签字符串
        /// </summary>
        public string SignStr { get; set; }


        public string NonceStr { get; set; }

        public string TimestampStr { get; set; }
    }
}
