using Mc.Mall.ClientApp.API.HostCore.Util;
using Mc.Mall.ClientApp.Service.ContractModel.PQRTCode;
using Mc.Mall.Code;
using Mc.Mall.Service.ContractModel.PQRCode;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.API.HostCore.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class PQRController : BaseApiController
    {
        #region 带参二维码-链接处理
        /// <summary>
        /// 带参二维码-扫码后处理
        /// </summary>
        [HttpPost]
        public async Task<PQRLinkResponse> PQRLinkDeal(PQRLinkRequest request)
        {
            var result = await Mc.Mall.Client.APIClient.GetInstance.PQRLinkDeal(request);
            return result;
        }

        /// <summary>
        /// 获取带参二维码
        /// </summary>
        [HttpPost]
        public async Task<GetMiniProgramPathResponse> GetMiniProgramPath(GetMiniProgramPathRquest request)
        {
            GetMiniProgramPathResponse res = new GetMiniProgramPathResponse();
            if (request == null || request.MallID == 0 || string.IsNullOrEmpty(request.Prefix)) {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            var getMiniProgramPathRequest = new MPServiceAPIClient.getMiniProgramPathRequest() {
                 mallID=request.MallID,
                  prefix=request.Prefix
            };
            var result = await MPServiceAPIClient.GetMiniProgramPath(getMiniProgramPathRequest);
            if(result!=null)
            {
                res.Data = new GetMiniProgramPathModel();
                res.Data.Path = result.path;
            }
            else
            {
                res.Code = -1;
                res.Message = "获取失败";
            }
            return res;
        }

        #endregion
    }
}
