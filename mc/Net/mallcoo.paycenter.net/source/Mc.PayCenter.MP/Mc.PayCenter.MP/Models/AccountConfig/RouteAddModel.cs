using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models.AccountConfig
{
    public class RouteAddModel
    {
        public long Id { get;set; }
        public string Name { get; set; }
        public string App { get; set; }
        public List<RouteParam> Paramers { get; set; }
    }

    public class RouteParam
    {
        public string Id{ get; set; }
        public string Name { get; set; }
    }
}