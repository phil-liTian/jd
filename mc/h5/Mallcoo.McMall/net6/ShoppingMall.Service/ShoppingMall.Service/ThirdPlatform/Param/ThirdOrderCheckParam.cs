using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.ThirdPlatform.Param
{
    public class ThirdOrderCheckParam
    {
        public long MallID { get; set; }

        public ProductSource3TP ProductSource3TP { get; set; }

        public string ProductCode { get; set; }

        public string ProductSpecCode { get; set; }

        public string Mobile { get; set; }
    }
}
