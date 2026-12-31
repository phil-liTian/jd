using Mc.ClientUser.WebAPP.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.WebAPP.Controllers
{
    public class ServiceController : Controller
    {
        private readonly IWebHostEnvironment environment;

        public ServiceController(IWebHostEnvironment environment)
        {
            this.environment = environment;
        }
        [NonAction]
        public ActionResult UploadBase64(string data)
        {
            //TODO: 上传图片方法要统一改到i1.mallcoo.cn
            string path = Path.Combine(environment.WebRootPath, "App_Data", "_Img");// Server.MapPath("~/App_Data/_Img");
            string file = path + "\\" + DateTime.Now.ToString("yyyyMMddhhmmssfff") + ".png";
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            using (FileStream fs = System.IO.File.Create(file))
            {
                byte[] bytes = Convert.FromBase64String(data);
                fs.Write(bytes, 0, bytes.Length);
                fs.Close();
            }

            var revalue = UploadClient.Upload(new string[] { file });
            System.IO.File.Delete(file);
            return Content(revalue);
        }
    }
}