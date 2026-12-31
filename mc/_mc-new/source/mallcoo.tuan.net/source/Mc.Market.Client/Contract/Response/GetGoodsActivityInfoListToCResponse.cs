using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Market.Client.Contract.Response
{
    public class GetGoodsActivityInfoListToCResponse
    {
        public ActivityDetail activityDetail { get; set; }
        public List<ActivityInfo> activityInfoList { get; set; }
        public bool currentActive { get; set; }

        public class ActivityDetail
        {
            //1全天，2:具体时段
            public int? cycleDayTimeStatus { get; set; }
            public string endTime { get; set; }
            public string startTime { get; set; }
            public int? stock { get; set; }
            public int? stockLimit { get; set; }
            /// <summary>
            /// 全局限量购种类
            /// </summary>
            public int? quotaLimitType { get; set; }
        }

        public class ActivityInfo
        {
            public string description { get; set; }
            public string label { get; set; }
            public string title { get; set; }
        }
    }
}
