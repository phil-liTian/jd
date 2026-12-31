using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.OffLineContract
{
    public class HttpParameterAttribute : Attribute
    {
        public string Name { get; set; }
        public bool NeedSign { get; set; }

        public HttpParameterAttribute(string name, bool needSign = true)
        {
            Name = name;
            NeedSign = needSign;
        }
    }
}
