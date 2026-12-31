using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.MultiMedia.Upload.Exceptions
{
    public class UserRiskControlException : Exception
    {
        public UserRiskControlException(int interceptCode, string serviceMobile)
        {
            this.InterceptCode=interceptCode;
            this.ServiceMobile=serviceMobile;
        }

        public UserRiskControlException(int interceptCode, string serviceMobile, string openId, string signid)
        {
            this.InterceptCode = interceptCode;
            this.ServiceMobile = serviceMobile;
            this.OpenID = openId;
            this.SignID = signid;
        }

        public int InterceptCode { get; set; }

        public string ServiceMobile { get; set; }

        public string OpenID { get; set; }

        public string SignID { get; set; }

    }
}
