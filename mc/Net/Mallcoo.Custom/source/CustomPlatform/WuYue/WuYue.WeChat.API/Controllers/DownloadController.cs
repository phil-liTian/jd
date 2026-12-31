using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using WuYue.WeChat.API.Filter;
using WuYue.WeChat.API.Util;
using WuYue.WeChat.ContractModel;
using WuYue.WeChat.Service;

namespace WuYue.WeChat.API.Controllers
{
    /// <summary>
    /// 下载中心
    /// </summary>
    [RoutePrefix("download")]
    public class DownloadController : BaseAPIController
    {
        [HttpPost]
        [Route("center")]
        [CheckPermission(PermissionList.WuYueWeChat_Basic)]
        public async Task<DownloadListResponse> GetDownloadList(DownloadCenterRequest request)
        {
            return await DownLoadService.List(request, CMSUser.ID);
        }

        [HttpPost]
        [Route("getdownload")]
        [CheckPermission(PermissionList.WuYueWeChat_Basic)]
        public async Task<ContractModel.ResponseModel<string>> GetDownload(dynamic request)
        {
            long id = request.ID;
            var fileInfo = await DownLoadService.GetDownload(id, CMSUser);
            if (fileInfo == null)
            {
                return new ContractModel.ResponseModel<string>() { Code = 0 };
            }
            else
            {
                string guid = Guid.NewGuid().ToString();
                await RedisServiceClient.CacheInstance.SetAsync($"{Util.ConstData.RedisKey_OssFile}{request.ID}", guid, new TimeSpan(0, 30, 0));
                return new ContractModel.ResponseModel<string>() { Data = guid };
            }

            //var fileInfo = await DownLoadService.GetDownload((long)request.ID, CMSUser);
            //if (fileInfo == null)
            //{
            //    return new ContractModel.ResponseModel<string>() { Code = 0 };
            //}
            //else
            //{
            //    return new ContractModel.ResponseModel<string>() { Data = fileInfo.Item2 };
            //}
        }
    }
}
