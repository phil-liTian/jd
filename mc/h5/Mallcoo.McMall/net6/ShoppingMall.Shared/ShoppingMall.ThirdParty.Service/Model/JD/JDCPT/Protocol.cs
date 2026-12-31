using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingMall.ThirdParty.Service.Model.JD.JDCPT
{
    public class Protocol
    { 
        public long customerId { get; set; }

        public string clientPort { get; set; }

        public long channelId { get; set; }

        public string traceId { get; set; }

        public string opName { get; set; }

        public string clientIp { get; set; }

        public string appKey { get; set; }

    }
}
