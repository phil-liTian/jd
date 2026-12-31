using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OuterApi.Models.SteamerTicket
{
    public class SteamerTicketFromRequest: RequestModel
    {
        public string app_key { get; set; }
        public string data { get; set; }
        public string date { get; set; }
        public string format { get; set; }
        public string ie_flag { get; set; }
        public string ie_port { get; set; }
        public string ship_code { get; set; }
        public string ship_type { get; set; }
        public string voyage { get; set; }

    }

}