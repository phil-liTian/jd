using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web;
using WuYue.BI.ContractModel;
using WuYue.BI.ContractModel.MP;
using WuYue.BI.Service;

namespace WuYue.BI.Api.Controllers
{
    /// <summary>
    /// 下载中心
    /// </summary>
    [RoutePrefix("api/download")]
    public class DownloadController : BaseApiController
    {

        //public const string DownloadTempFloder = "~/Temp/Download/";
        [HttpPost]
        [Route("center")]
        public async Task<DownloadListResponse> GetDownloadList(DownloadCenterRequest request)
        {
            return await Service.DownloadService.List(request, CMSUser.ID);
        }

        [HttpPost]
        [Route("getdownload")]
        public async Task<ContractModel.ResponseModel<string>> GetDownload(dynamic request)
        {
            long id = request.ID;
            var fileInfo = await Service.DownloadService.GetDownload(id, CMSUser);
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
            //if (fileInfo == null)
            //{
            //    return new HttpResponseMessage(HttpStatusCode.NotFound);
            //}
            //else
            //{
            //    using (var fs = new FileStream(fileInfo.Item2, FileMode.Open))
            //    {
            //        HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK);
            //        response.Content = new StreamContent(fs);
            //        response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
            //        response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
            //        {
            //            FileName = fileInfo.Item1
            //        };
            //        return response;
            //    }
            //}
        }

        //[HttpGet]
        //[Route("file/{id}")]
        //public async Task<HttpResponseMessage> GetFile(long id)
        //{
        //    try
        //    {
        //        var fileInfo = await Service.DownloadService.GetDownload(id, CMSUser);
        //        var response = Request.CreateResponse(HttpStatusCode.OK);

        //        string filePath = System.Web.Hosting.HostingEnvironment.MapPath(DownloadTempFloder);
        //        string fileName = System.IO.Path.Combine(filePath, fileInfo.Item1);
        //        if (!File.Exists(fileName))
        //        {
        //            byte[] bytes = Mc.MultiMedia.OSS.Client.FW.PubUtil.Download(fileInfo.Item2);
        //            using (FileStream fs = new FileStream(fileName, FileMode.CreateNew))
        //            {
        //                fs.Write(bytes, 0, bytes.Length);
        //            }
        //        }
        //        using (FileStream fs = new FileStream(fileName, FileMode.Open))
        //        {
        //            response.Content = new StreamContent(fs);
        //            response.Content.Headers.ContentLength = fs.Length;
        //            response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
        //            response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
        //            {
        //                FileName = fileInfo.Item1
        //            };
        //        }
        //        return response;
        //    }
        //    catch
        //    {
        //        return new HttpResponseMessage(HttpStatusCode.NotFound);
        //    }
        //}
    }
}
