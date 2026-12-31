using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models
{
    public class UpdateMiniAppBatchRequest
    {
        public List<string> BatchOneApps { get; set; }
        public List<string> BatchTwoApps { get; set; }
        public List<string> BatchThreeApps { get; set; }
    }
}