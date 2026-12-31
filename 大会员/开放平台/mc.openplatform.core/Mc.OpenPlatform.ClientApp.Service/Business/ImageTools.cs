using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Facial.Entity;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Mc.OpenPlatform.ClientApp.Business
{
    /// <summary>
    /// ImageTools
    /// </summary>
    public class ImageTools
    {
        /// <summary>
        /// 默认图片上传文件夹
        /// </summary>
        public static string _FOLDER = "sp_mall";

        /// <summary>
        /// 默认图片上传文件夹
        /// </summary>
        public static string _JPG = "jpg";

        /// <summary>
        /// 获取图路径
        /// </summary>
        public static Func<string, string> ImagePath = filePath => string.Format("{0}/{1}", _FOLDER, filePath);

        /// <summary>
        /// 获取图路径
        /// </summary>
        public static Func<string, string> ImageFullPath = imagePath => Mc.Web.Util.ImageUtility.GetPhotoByUrl(imagePath);


        /// <summary>
        /// 上传图片
        /// </summary>
        /// <param name="imageUp"></param>
        /// <returns></returns>
        public static ImageResult UploadImage(ImageUp imageUp)
        {
            var url = "http://upload.mallcoo.cn/UpLoad/UpLoadBase64/";

            if (imageUp != null && string.IsNullOrEmpty(imageUp.folder))
            {
                imageUp.folder = _FOLDER;
            }
            if (imageUp != null && !imageUp.fileName.Contains("."))
            {
                imageUp.fileName = string.Format("{0}.{1}", imageUp.fileName,_JPG);
            }

            //postData
            string paramStr = string.Format("fileName={0}&folder={1}&data={2}", imageUp.fileName, imageUp.folder,imageUp.data);

            byte[] postData = Encoding.UTF8.GetBytes(paramStr);

            //WebClient
            WebClient webClient = new WebClient();
            webClient.Headers.Add("Content-Type", "application/x-www-form-urlencoded");
            webClient.Headers.Add("Accept", "text/plain");

            //responseData
            byte[] responseData = webClient.UploadData(url, "POST", postData);

            var imgResult = JsonConvert.DeserializeObject<ImageResult>(Encoding.UTF8.GetString(responseData));

            return imgResult;
        }

        /// <summary>
        /// GetImageFullPath
        /// </summary>
        /// <returns></returns>
        public static string GetImageFullPath(string filePath)
        {
            string imagePath = string.Format("{0}/{1}", _FOLDER, filePath);
            string imageFullPath = Mc.Web.Util.ImageUtility.GetPhotoByUrl(imagePath);

            return imageFullPath;
        }

        public static Upload2Result Upload2(string imageUrl)
        {
            var url = "http://upload2.mallcoo.cn/Upload/UploadFile/";

            //postData
            string paramStr = string.Format("pid={0}&type={1}", imageUrl, 2);

            byte[] postData = Encoding.UTF8.GetBytes(paramStr);

            //WebClient
            WebClient webClient = new WebClient();
            webClient.Headers.Add("Content-Type", "application/x-www-form-urlencoded");
            webClient.Headers.Add("Accept", "text/plain");

            //responseData
            byte[] responseData = webClient.UploadData(url, "POST", postData);

            var imgResult = JsonConvert.DeserializeObject<Upload2Result>(Encoding.UTF8.GetString(responseData));

            return imgResult;
        }


    }
}
