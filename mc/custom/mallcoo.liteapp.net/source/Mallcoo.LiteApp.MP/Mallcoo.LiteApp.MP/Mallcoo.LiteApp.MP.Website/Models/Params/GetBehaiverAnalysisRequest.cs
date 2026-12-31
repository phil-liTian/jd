using Mallcoo.LiteApp.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models.Params
{
    public class GetBehaiverAnalysisRequest
    {
       public string AppId { get; set; }
        public AnalysisDateRangeType DateRangeType { get; set; }
        public DateTime? BeginDate { get; set; }
        public DateTime? EndDate { get; set; }

        public List<string> IndexList { get; set; }
    }
}