using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity
{
    public class DataCubeGetDailyVisitTrendResponse : BaseResponse
    {

        public List<DailyVisitTrendDataItem> list { get; set; }
    }

    public class DailyVisitTrendDataItem
    {
        public string ref_date { get; set; }

        public long session_cnt { get; set; }

        public long visit_pv { get; set; }

        public long visit_uv { get; set; }

        public long visit_uv_new { get; set; }

        public float stay_time_uv { get; set; }

        public float stay_time_session { get; set; }

        public float visit_depth { get; set; }
    }
}
