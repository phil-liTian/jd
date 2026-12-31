using Mallcoo.LiteApp.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models
{
    public class AddCommonDomainRequest
    {
        public string DomainName { get; set; }
        public DomainType DomainType { get; set; }
    }
}