using Mc.CardVoucher.MP.Service;
using Microsoft.AspNetCore.Mvc;

namespace Mc.CardVoucher.MP.WebSite.Controllers
{
    /// <summary>
    /// 文件下载
    /// </summary>
    public class DownloadController : Controller
    {
        /// <summary>
        /// 导出任务
        /// </summary>
        private static UserExportTaskService userExportTaskService=new UserExportTaskService();

        /// <summary>
        /// 文件下载
        /// </summary>
        /// <param name="uniqueID"></param>
        /// <returns></returns>
        [HttpGet("Download/{uniqueID}")]
        public async Task DownLoadFile([FromRoute]string uniqueID)
        {
            var data = await userExportTaskService.GetByUniqueID(uniqueID);
            if (data == null)
            {
                HttpResponse responseBase = HttpContext.Response;
                responseBase.ContentType = "text/plain; charset=utf-8";
                responseBase.StatusCode = 200;
                await responseBase.WriteAsync("参数错误,未获取到指定数据");
                return;
            }
            //超过30天不可下载
            if (data.ExportEndTime.AddDays(30) < DateTime.Now) {
                HttpResponse responseBase = HttpContext.Response;
                responseBase.ContentType = "text/plain; charset=utf-8";
                responseBase.StatusCode = 200;
                await responseBase.WriteAsync("文件已过期");
                return;
            }
            await Mc.MultiMedia.OSS.Client.Core.PubUtil.DownLoad(data.DownloadUrl);
        }
    }
}
