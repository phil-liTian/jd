using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.CommonPay
{
    public class ChannelBaseRequest: RequestModel
    {
        public string Channel { get; set; }
        public long MallId { get; set; }
    }
}
