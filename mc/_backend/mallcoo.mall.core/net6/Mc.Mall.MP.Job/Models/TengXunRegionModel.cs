using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.Mall.Task.Core.Models
{
    /// <summary>
    /// 腾讯数据
    /// </summary>
    public class TengXunRegionModel
    {
        public int status { get; set; }
        public string message { get; set; }
        public string data_version { get; set; }
        public List<List<WebRegion>> result { get; set; }
    }
    public class WebRegion
    {
        public long id { get; set; }
        public string name { get; set; }
        public string fullname { get; set; }
        public List<string> pinyin { get; set; }
        public WebLocation location { get; set; }
    }

    public class WebLocation
    {
        public string lat { get; set; }

        public string lng { get; set; }
    }
}