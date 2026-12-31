using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models
{
    public class ConfigContentModel
    {
        public long ConfigId { get; set; }

        public string ConfigFileName { get; set; }

        public string TestContent { get; set; }

        public string ProductContent { get; set; }
    }
}
