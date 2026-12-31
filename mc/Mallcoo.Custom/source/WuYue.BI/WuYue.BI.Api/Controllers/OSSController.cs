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
using WuYue.BI.Api.Filter;

namespace WuYue.BI.Api.Controllers
{
    /// <summary>
    /// 下载中心
    /// </summary>
    [RoutePrefix("api/oss")]
    public class OSSController : ApiController
    {
        

        [HttpGet]
        [Route("file/{id}/{token}")]
        public async Task<HttpResponseMessage> GetFile(long id, string token)
        {
            try
            {
                var guid = await RedisServiceClient.CacheInstance.GetAsync<string>($"{Util.ConstData.RedisKey_OssFile}{id}");
                if (guid == token)
                {
                    var fileInfo = await Service.DownloadService.GetDownload(id);
                    var response = Request.CreateResponse(HttpStatusCode.OK);

                    string filePath = System.Web.Hosting.HostingEnvironment.MapPath(Util.ConstData.DownloadTempFloder);
                    string fileName = System.IO.Path.Combine(filePath, fileInfo.Item1);
                    if (!File.Exists(fileName))
                    {
                        if (!Directory.Exists(filePath))
                        {
                            Directory.CreateDirectory(filePath);
                        }
                        byte[] bytes = Mc.MultiMedia.OSS.Client.FW.PubUtil.Download(fileInfo.Item2);
                        using (FileStream fs = new FileStream(fileName, FileMode.CreateNew))
                        {
                            fs.Write(bytes, 0, bytes.Length);
                        }
                    }
                    //using (FileStream fs = new FileStream(fileName, FileMode.Open))
                    //{
                    FileStream fs2 = new FileStream(fileName, FileMode.Open);
                    response.Content = new StreamContent(fs2);
                    response.Content.Headers.ContentLength = fs2.Length;
                    response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
                    response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
                    {
                        FileName = fileInfo.Item1
                    };
                    //}
                    return response;
                }
            }
            catch
            {
                //return new HttpResponseMessage(HttpStatusCode.NotFound);
            }
            return new HttpResponseMessage(HttpStatusCode.NotFound);
        }
    }
}
