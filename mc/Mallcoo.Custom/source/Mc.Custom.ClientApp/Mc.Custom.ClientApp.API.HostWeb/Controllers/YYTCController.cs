using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.API.HostCore.Controllers;
using Mc.Custom.ClientApp.Service.ContractModel.YYTC;
using Mc.Custom.ClientApp.Service.YXCMEGA;
using Mc.Custom.ClientApp.Service.YYTC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostWeb.Controllers
{
    /// <summary>
    /// 无锡 榆樾天成
    /// </summary>
    public class YYTCController : BaseApiController
    {

        private YYTCService yytcService => new YYTCService();


        /// <summary>
        ///  根据用户手机号 获取 会员token
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        ///        
        [HttpPost]
        public async Task<GetMemberTokenResponse> GetMemberTokenByMobile(YYTCGetMemberTokenRequest request)
        {
            var res = await yytcService.GetMemberTokenByMobile(request);
            return res;
        }
    }
}