using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models
{
    public class ReleaseInfoModel
    {
        public List<string> Branches { get; set; }
        public string LastSubmitVersion { get; set; }
    }
}
