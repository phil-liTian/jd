using Mallcoo.LiteApp.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models
{
    public class GetTimesLogsRequest
    {
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
       public long Id { get; set; }
        public string LogDate { get; set; }
        public string BeginTime { get; set; }
        public string EndTime { get; set; }
        public DateTime? BeginDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string OpenId { get; set; }
        public string WxNumber { get; set; }
        public int ErrorType { get; set; }
        public int Level { get; set; }
        public string TraceId { get; set; }
        public string FilterMsg { get; set; }
    }
}