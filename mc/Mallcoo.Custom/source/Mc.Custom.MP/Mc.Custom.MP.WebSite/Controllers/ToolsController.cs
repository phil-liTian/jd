using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    /// <summary>
    /// 工具
    /// </summary>
    public class ToolsController : BaseController
    {
        // GET: Tools
        public ActionResult FileUpload()
        {
            return View();
        }
        private static string UploadUrl => ConfigurationManager.AppSettings["UploadBasePath"];
        //上传
        [HttpPost]
        public ActionResult Upload()
        {
            if (Request.Files.Count == 0)
            {
                return Json(new { success = false, url = "", Message = "请先选择文件" });
            }
            var file = Request.Files[0];
            var fileName = file.FileName;
            var basePath = Server.MapPath("~/Temp/templatefile/");
            if (!Directory.Exists(basePath))
            {
                Directory.CreateDirectory(basePath);
            }
            var path = basePath + "//" + fileName;
            using (MemoryStream stream = new MemoryStream(StreamToBytes(file.InputStream)))
            {
                using (FileStream fileStream = new FileStream(path, FileMode.Create, FileAccess.Write))
                {
                    stream.WriteTo(fileStream);
                }
            }
            var Upload = Mc.MultiMedia.Upload.Client.FW.PubUtil.UpLoadFile(UploadUrl, "public", path);
            if (!string.IsNullOrWhiteSpace(Upload.Item1))
            {
                Directory.Delete(basePath, true);  //删除临时文件
                return Json(new { success = false, url = "", Message = "上传文件失败" + Upload.Item1 });
            }
            Directory.Delete(basePath, true);  //删除临时文件
            var url = Upload.Item2 + "?alias=" + HttpUtility.UrlEncode(fileName);
            return Json(new { success = true, url = url });
        }

        /// <summary>
        /// 下载oss数据
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult OSSDownload()
        {
            return View();
        }
        /// <summary>
        /// StreamToBytes
        /// </summary>
        /// <param name="stream"></param>
        /// <returns></returns>
        private byte[] StreamToBytes(System.IO.Stream stream)
        {
            byte[] bytes = new byte[stream.Length];
            stream.Read(bytes, 0, bytes.Length);
            // 设置当前流的位置为流的开始
            stream.Seek(0, SeekOrigin.Begin);
            return bytes;
        }
    }

}