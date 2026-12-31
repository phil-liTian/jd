using Mc.MemberPro.ContractModel;
using Mc.MemberPro.ContractModel.Service.V1.Privilege;
using Mc.MemberPro.Service.Privilege;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace Mc.MemberPro.Service.HostCore.Controllers
{
    /// <summary>
    /// 权益 Controller
    /// </summary>
    [Route("Privilege/info/v1")]
    public class PrivilegeController : BaseApiController
    {
        private readonly PrivilegeRecordService privilegeRecordService;
        public PrivilegeController(PrivilegeRecordService privilegeRecordService)
        {
            this.privilegeRecordService = privilegeRecordService;
        }

        #region 上传权益发放记录
        /// <summary>
        /// 上传权益发放记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("UploadData")]
        public async Task<ResponseModel> UploadData(UploadDataRequest request)
        {
            return await privilegeRecordService.UploadData(request);
        }
        #endregion
    }
}