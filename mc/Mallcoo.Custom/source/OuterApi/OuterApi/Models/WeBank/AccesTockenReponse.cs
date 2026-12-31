using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OuterApi.Models.WeBank
{
    public class AccesTockenReponse: WeBankBaseResponse
    {
        /// <summary>
        /// access_token
        /// </summary>
        [JsonProperty("access_token")]
        public string AccessToken { get; set; }
    }

    public class SyncUserReponse: WeBankBaseResponse
    {

    }
    public class SignTicketReponse : WeBankBaseResponse
    {
        /// <summary>
        /// access_token
        /// </summary>
        [JsonProperty("tickets")]
        public List<SignTicketModel> Tickets { get; set; }

        public string Ticket { get; set; }

        public string TempTicket
        {
            get
            {
                if (Tickets != null && Tickets.Count > 0)
                {
                    return Tickets.First().Value;
                }
                return "";
            }
        }
    }

    public class SignTicketModel
    {
        [JsonProperty("value")]
        public string Value { get; set; }
    }

}