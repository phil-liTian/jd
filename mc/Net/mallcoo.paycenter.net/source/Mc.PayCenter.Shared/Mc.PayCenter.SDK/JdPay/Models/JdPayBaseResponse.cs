using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Mc.PayCenter.SDK.JdPay.Models
{
    [XmlRootAttribute("jdpay", Namespace = "", IsNullable = false)]
    public class JdPayBaseResponse
    {
        public string version { set; get; }
        public string merchant { set; get; }
        public string device { set; get; }
        public string sign { set; get; }
        public Result result { set; get; }
    }
}
