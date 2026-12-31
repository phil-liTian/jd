using Newtonsoft.Json;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OuterApi.Models.WeBank
{

    public class WeBankSyncUserRequest : Raven.Rpc.IContractModel.RequestModel
    {
        /// <summary>
        /// UserID
        /// </summary>
        public string UserID { get; set; }
    }
}