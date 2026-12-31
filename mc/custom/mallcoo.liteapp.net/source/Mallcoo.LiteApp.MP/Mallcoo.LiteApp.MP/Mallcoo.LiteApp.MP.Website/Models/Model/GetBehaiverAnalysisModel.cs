using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models.Model
{
    public class GetBehaiverAnalysisModel
    {
        public List<IndexData> IndexDataList { get; set; }
    }

    public class IndexData
    {
        public string Index { get; set; }

        public List<int> IndexValues { get; set; }
    }
}