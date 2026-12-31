using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Model.RMIS.Response
{
    public class RMIS_ExceptionModel
    {
        public bool HasException { get; set; }

        public int ExceptionType { get; set; }

        public string Code { get; set; }

        public string Message { get; set; }

        public string StackTrace { get; set; }
    }
}
