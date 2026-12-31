using Mc.Custom.ClientApp.API.HostCore.Controllers;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.MinFa;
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
   /// 民发集团
   /// </summary>
    public class MinFaController : BaseApiController
    {

        /// <summary>
        /// 同步数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> MemberSync(MemberSyncRequest request)
        {
            return await MinFaService.MemberSync(request);
        }
        /// <summary>
        /// 删除同步数据记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> DeleteMemberSyncRecord(BaseMallIdRequest request) 
        {
            return await MinFaService.DeleteMemberSyncRecord(request);
        }

    }
}
