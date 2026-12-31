using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Tuan.MP.WebSite.Models.Model.Tuan
{
    public class GetTuanListByIdsResponse
    {
        public long ID { get; set; }
        public string CategoryName { get; set; }
        public string EndTime { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int ShelfStatus { get; set; }
        public int Stock { get; set; }
        public string Type { get; set; }
        public string UpdateTime { get; set; }
        public string Updator { get; set; }
        public string StartTime { get; set; }
        public int Status { get; set; }
    }
}