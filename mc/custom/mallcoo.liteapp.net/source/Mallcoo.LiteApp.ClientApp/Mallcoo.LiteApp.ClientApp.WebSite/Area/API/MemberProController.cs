using Mallcoo.LiteApp.ClientApp.WebSite.Models;
using Mc.MemberPro.ContractModel.Service.V1.MemberPlus;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.ClientApp.WebSite.Area.API
{
    public class MemberProController : ApiRouteControllerBase
    {
        // GET: MemberPro
        /// <summary>
        /// 判断商场是否已经开通付费会员
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        public async Task<ResponseModel<MemberProCheckResult>> MemberProCheck(MemberProCheckRequest param)
        {
            ResponseModel<MemberProCheckResult> response = new ResponseModel<MemberProCheckResult>()
            {
                Code = 1,
                Data = new MemberProCheckResult()
                {
                    IsGranted = false,
                    Name=""
                }
            };
            GetConfigByMallIDRequest request = new GetConfigByMallIDRequest()
            {
                MallID = param.MallID
            };
            var result = await Mc.MemberPro.Service.Client.APIClient.GetInstance.GetConfigByMallIDAsync(request);
            if (result != null && result.Code == 1 && result.Data.IsGranted)
            {
                response.Data.IsGranted = true;
                response.Data.Name = string.IsNullOrEmpty(result.Data.Name) == true ? "" : result.Data.Name;
                response.Data.ShowAgreement = result.Data.ShowAgreement;
            }
            return response;
        }
    }
}