using Mc.Mall.Service.ContractModel;
using Mc.Mall.Service.HostCore.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Mall.Service.HostCore.Controllers
{
    [TracingLog]
    public class CmbchinaController : BaseApiController
    {
        /// <summary>
        /// 获取招商银行授权信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<ResponseModel<CmbchinaAuthInfoModel>> GetAuthInfo(CommonRequest request)
        {
            return CmbchinaService.GetAuthInfo(request);
        }
    }
}
