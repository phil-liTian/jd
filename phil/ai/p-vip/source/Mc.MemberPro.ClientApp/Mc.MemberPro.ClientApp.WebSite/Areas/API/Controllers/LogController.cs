using Mc.MemberPro.ContractModel.ClientApp.General;
using Mc.MemberPro.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Mc.MemberPro.ClientApp.Service.General;
using System.Web.Http;
using Microsoft.AspNetCore.Mvc;

namespace Mc.MemberPro.ClientApp.WebSite.Areas.API.Controllers
{
    /// <summary>
    /// Log controller
    /// </summary>
    public class LogController : BaseApiController
    {
        private readonly LogService logService;
        public LogController(LogService logService)
        {
            this.logService = logService;
        }

        #region 上传js日志
        /// <summary>
        /// 上传js日志
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> JsLogAdd(JsLogAddRequest request)
        {
            return await logService.JsLogAdd(request);
        }
        #endregion
    }
}