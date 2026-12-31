using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Model.RMIS.Response
{
    public class RMIS_BaseResponseModel
    {
        public object Tag { get; set; }

        public bool HasException { get; set; }

        public RMIS_ExceptionModel Exception { get; set; }
    }
}
