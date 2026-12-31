using Mc.CatCoupon.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.ContractModel
{
    /// <summary>
    /// 
    /// </summary>
    public class SuggestForCVRModel
    {
        public int code { get; set; }

        public List<DataItem> data { get; set; }
       
    }

    public class DataItem
    {
        public long id { get; set; }

        public string ruleno { get; set; }

        public string name { get; set; }

    }
}
