using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Open.Business.Model.JD
{
    public class RegionMappingRequest:RequestBase
    {
        public RegionMappingRequest()
        {
        }

        public override string GetMothod()
        {
            return "jd.callback.regionmapping";
        }
    }
}
