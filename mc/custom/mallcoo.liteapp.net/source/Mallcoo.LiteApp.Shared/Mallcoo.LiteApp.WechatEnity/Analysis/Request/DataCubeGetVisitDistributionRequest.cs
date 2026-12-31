using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity
{
    public class DataCubeGetVisitDistributionRequest : BaseRequest
    {
        public string begin_date { get; set; }
        public string end_date { get; set; }
    }
}
