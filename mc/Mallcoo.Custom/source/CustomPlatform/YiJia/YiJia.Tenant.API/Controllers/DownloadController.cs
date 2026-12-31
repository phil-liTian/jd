using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using YiJia.Tenant.ContractModel;
using YiJia.Tenant.Service;

namespace YiJia.Tenant.API.Controllers
{
    /// <summary>
    /// 下载中心
    /// </summary>
    [RoutePrefix("download")]
    public class DownloadController : BaseAPIController
    {
        [HttpPost]
        [Route("center")]
        public async Task<DownloadListResponse> GetDownloadList(DownloadCenterRequest request)
        {
            return await DownLoadService.List(request, CMSUser.ID);
        }

        [HttpPost]
        [Route("file")]
        public async Task<ContractModel.ResponseModel<string>> GetDownload(dynamic request)
        {
            var fileInfo = await DownLoadService.GetDownload((long)request.ID, CMSUser);
            if (fileInfo == null)
            {
                return new ContractModel.ResponseModel<string>() { Code = 0 };
            }
            else
            {
                return new ContractModel.ResponseModel<string>() { Data = fileInfo.Item2 };
            }
        }
    }
}
