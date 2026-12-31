using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.ClientApp.API.HostCore.Filters;
using Mc.Mall.ClientApp.API.HostCore.Util;
using Mc.Mall.ClientApp.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Http.Results;
using Mc.Mobile.API.Util.Filters;

namespace Mc.Mall.ClientApp.API.HostCore.Controllers
{
    public class PayServiceController:BaseApiController
    {
        [HttpPost]
        //[CheckUserToken]
        public string GetPayTokenApi(GetPayTokenRequest request)
        {
            //string url = string.Format("{0}?{1}&m={2}", request.Url, request.Param, UID);
            string url = string.Format("{0}?{1}", request.Url, request.Param);
            return ApiClient.Invoke(url);
        }

        [HttpPost]
        [CheckUserToken]
        public string GetPayTokenApiWithUID(GetPayTokenRequest request)
        {
            string url = string.Format("{0}?{1}&m={2}", request.Url, request.Param, UID);
            return ApiClient.Invoke(url);
        }
    }
}
