using Mc.Custom.Enum.Lease;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Raven.Rpc.IContractModel;

namespace Mc.Custom.MP.WebSite.Models.Lease
{
    public class OAGetOrderListRequest : RequestModel
    {
        public long MallID { get; set; }
        public string Status { get; set; }
        public string Query { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
    }
}