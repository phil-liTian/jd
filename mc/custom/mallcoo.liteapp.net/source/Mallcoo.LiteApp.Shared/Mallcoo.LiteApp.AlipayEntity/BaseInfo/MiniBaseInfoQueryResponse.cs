using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.AlipayEntity.BaseInfo
{
    public class MiniBaseInfoQueryResponse : BaseAlipayMiniResponse
    {
        public string app_name { get; set; }
        public string app_english_name { get; set; }
        public string app_slogan { get; set; }
        public string app_logo { get; set; }
        public string category_names { get; set; }
        public string app_desc { get; set; }
        public string service_phone { get; set; }
        public string service_email { get; set; }
        public List<string> safe_domains { get; set; }
        public List<string> package_names { get; set; }
    }
}
