using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.BI.Library.Model
{
    /// <summary>
    /// BI数据分析
    /// </summary>
    public class BIRequestModel
    {

        /// <summary>
        /// 商场ID
        /// </summary>
        public long mallID { get; set; }

        /// <summary>
        /// apiID
        /// </summary>
        public string apiID { get; set; }

        // <summary>
        /// injection
        /// </summary>
        public TimeRanges injection { get; set; }

    }

    public class TimeRanges
    {

        // <summary>
        /// injection
        /// </summary>
        public List<TimeRange> timeRanges { get; set; }
        

    }
    public class TimeRange {
        /// <summary>
        /// 商场ID
        /// </summary>
        public string start { get; set; }

        /// <summary>
        /// apiID
        /// </summary>
        public string end { get; set; }

        public static implicit operator List<object>(TimeRange v)
        {
            throw new NotImplementedException();
        }
    }
}
