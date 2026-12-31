using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.WeiXin
{
    public class WeiXinMemberCardActivateInfo
    {
        public string card_id { get; set; }
        public Service_Statement service_statement { get; set; }
    }

    public class Service_Statement
    {
        public string name { get; set; }
        public string url { get; set; }
    }
    public class Bind_Old_Card
    {
        public string name { get; set; }
        public string url { get; set; }
    }
    public class Required_Form
    { }
}
