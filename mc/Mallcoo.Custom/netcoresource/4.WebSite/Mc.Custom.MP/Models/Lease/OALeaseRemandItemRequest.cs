using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Raven.Rpc.IContractModel;

namespace Mc.Custom.MP.WebSite.Models.Lease
{
    public class OALeaseRemandItemRequest : RequestModel
    {
        public long MallID { get; set; }
        public string OrderNo { get; set; }
    }
}