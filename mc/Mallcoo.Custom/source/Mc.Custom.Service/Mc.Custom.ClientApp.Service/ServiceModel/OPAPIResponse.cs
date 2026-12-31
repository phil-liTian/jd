using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ServiceModel
{
    public class OPAPIResponse<T> where T : class
    {
        public int Code { get; set; }
        public T Data { get; set; }
        public string Message { get; set; }
    }
}
