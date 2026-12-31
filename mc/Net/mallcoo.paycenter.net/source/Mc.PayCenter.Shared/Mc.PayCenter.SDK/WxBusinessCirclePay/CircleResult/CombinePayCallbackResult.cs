using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxBusinessCirclePay.CircleResult
{
    public class CombinePayCallbackResult : WxBusinessCirclePayBaseResult
    {
        public string id { get; set; }

        public string create_time { get; set; }

        public string event_type { get; set; }

        public string resource_type { get; set; }

        public resource resource { get; set; }

    }

    public class resource
    {
        public string algorithm { get; set; }

        public string ciphertext { get; set; }

        public string associated_data { get; set; }

        public string nonce { get; set; }
    }
}
