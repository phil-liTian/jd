using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Mc.PayCenter.Enum;

namespace Mc.PayCenter.MP.Models.AccountConfig
{
    public class PayAccountSearchModel
    {
        public long MallId { get; set; }
        public int AppId { get; set; }
        public long RuleId { get; set; }
        public long ProjectId { get; set; }
    }
}