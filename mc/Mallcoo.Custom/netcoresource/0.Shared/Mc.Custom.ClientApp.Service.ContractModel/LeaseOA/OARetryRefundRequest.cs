using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Raven.Rpc.IContractModel;

namespace Mc.Custom.ClientApp.Service.ContractModel.LeaseOA
{
    public class OARetryRefundRequest : RequestModel
    {
        public long MallID { get; set; }
        public string OrderNo { get; set; }


        public long UpdatorID { get; set; }

        public string Updator { get; set; }

    }
}