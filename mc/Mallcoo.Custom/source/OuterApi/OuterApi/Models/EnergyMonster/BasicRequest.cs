using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OuterApi.Models.EnergyMonster
{
    public class BasicRequest : RequestModel
    {
        public string AppId { get; set; }
        public string Data { get; set; }
    }
}