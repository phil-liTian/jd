using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity
{
    public class DataCubeGetVisitDistributionResponse : BaseResponse
    {
        public string ref_date { get; set; }

        public List<DataItem> list { get; set; }
    }

    public class DataItem
    {
        public string index { get; set; }

        public List<DataItemValue> item_list { get; set; }
    }

    public class DataItemValue
    {
        public int key { get; set; }
        public int value { get; set; }
    }
}
