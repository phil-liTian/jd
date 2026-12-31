using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Model.JCQ
{
    public class HttpProxyResultResponse<TData>
    {
        public string requestId { get; set; }

        public TData result { get; set; }

        public ErrorResponse error { get; set; }
    }

    #region ack message
    public class HttpProxyACKRequest
    {
        public string topic { get; set; }

        public string consumerGroupId { get; set; }

        public string ackAction { get; set; }

        public string ackIndex { get; set; }
    }

    public class HttpProxyACKResultResponse
    {
        public string requestId { get; set; }

        public ErrorResponse error { get; set; }
    }
    #endregion

}
