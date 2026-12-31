using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Entity.TaskModel
{
    public class TuanListQueryModel
    {
        public long MallID { get; set; }
        public string BeginTime { get; set; }
        public string EndTime { get; set; }
        public string ShowBeginTime { get; set; }
        public string ShowEndTime { get; set; }
        public string Keyword { get; set; }
        public string Id { get; set; }
        public string Category { get; set; }
        public string Type { get; set; }
        public string EnableShareProfit { get; set; }
    }
}
