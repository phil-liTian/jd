using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models
{
    public class ReleaseSureRequest
    {
        public string Version { get; set; }

        public string Desc { get; set; }

        public string StandardBranch { get; set; }

        //public string CustomeBranch { get; set; }
        public int ReleaseType { get; set; }

        public int DevToolPort { get; set; }

        public List<string> Plugins { get; set; }
    }
}
