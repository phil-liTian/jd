using Mc.Mall.ClientApp.Service;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Entity;
using Mc.Mall.Service.ContractModel;
using Mc.MemberPro.ContractModel.Service.V1.MemberPlus;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 付费会员
    /// </summary>
    [ApiController]
    [Route("[controller]/[action]")]
    public class MemberPlusController : BaseApiController
    {
        [HttpPost]
        public async Task<GetMemberPlusConfigResponse> GetMemberPlusConfig(GetMemberPlusConfigRequest request)
        {
            GetMemberPlusConfigResponse res = new GetMemberPlusConfigResponse();
            res.Data = new MemberPlusModel();

            GetConfigByMallIDRequest mpRequest = new GetConfigByMallIDRequest()
            {
                MallID = request.MallID
            };
            var result = await Mc.MemberPro.Service.Client.APIClient.GetInstance.GetConfigByMallIDAsync(mpRequest);
            if (result != null && result.Code == 1)
            {
                res.Data.IsGranted = result.Data.IsGranted;
                res.Data.Name = string.IsNullOrEmpty(result.Data.Name) ? "" : result.Data.Name;
                res.Data.AgreementName = result.Data.AgreementName;
            }
            return res;
        }
    }
}