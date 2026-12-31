using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity
{
    public class DataCubeGetDailySummaryResponse : BaseResponse
    {
        public List<DailySummaryDataItem> list { get; set; }
    }

    public class DailySummaryDataItem
    {
        public string ref_date { get; set; }

        public long visit_total { get; set; }

        public long share_pv { get; set; }

        public long share_uv { get; set; }
    }
   
}
