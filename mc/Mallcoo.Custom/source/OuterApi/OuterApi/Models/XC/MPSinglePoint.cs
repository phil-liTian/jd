using Newtonsoft.Json;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace OuterApi.Models.XC
{
    public class GetMPSinglePointTicketRequest : RequestModelWithSign, ISearchKey
    {
        /// <summary>
        /// 新城AccountID
        /// </summary>
        [APISign("accountid")]
        public string AccountID { get; set; }
        /// <summary>
        /// 有效期-天
        /// </summary>
        [APISign("expires")]
        public int Expires { get; set; }

        public string GetSearchKey()
        {
            return $"accountId:{AccountID},expires:{Expires}";
        }
        public override bool ParamValid()
        {
            if (string.IsNullOrEmpty(AccountID) || Expires < 1)
            {
                return false;
            }
            return base.ParamValid();
        }
    }

    public class GetMPSinglePointTicketResponse : OuterAPIResponseModelWithSign
    {
        [APISign("ticket")]
        [JsonProperty("ticket")]
        public string Ticket { get; set; }
    }
}