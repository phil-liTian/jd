using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Util
{
    /// <summary>
    /// ImageTools
    /// </summary>
    public class ImageTools
    {
        private static readonly HttpClient _httpClient = new HttpClient() { Timeout = TimeSpan.FromSeconds(10) };

        /// <summary>
        /// 获取网络图片流
        /// </summary>
        /// <param name="url"></param>
        /// <returns></returns>
        public static async Task<Stream> GetImageStream(string url)
        {
            using HttpClient client = new HttpClient();
            var httpResponse = await client.GetAsync(url);
            if (httpResponse.IsSuccessStatusCode)
            {
                return await httpResponse.Content.ReadAsStreamAsync();
            }
            return null;
        }

        ///// <summary>
        ///// 获取网络图片流转成Image
        ///// </summary>
        ///// <param name="url"></param>
        ///// <returns></returns>
        //public static async Task<Image> GetImage(string url)
        //{
        //    Stream stream = await _httpClient.GetStreamAsync(url);
        //    Image image = Image.FromStream(stream);
        //    stream.Close();
        //    return image;
        //}

        ///// <summary>
        ///// 获取图片字节数组
        ///// </summary>
        ///// <param name="imageData"></param>
        ///// <returns></returns>
        //public static byte[] ToByte(Image imageData)
        //{
        //    var Ms = new System.IO.MemoryStream();
        //    imageData.Save(Ms, System.Drawing.Imaging.ImageFormat.Bmp);//把图像数据序列化到内存
        //    byte[] imgByte = new byte[Ms.Length];
        //    Ms.Position = 0;
        //    Ms.Read(imgByte, 0, System.Convert.ToInt32(Ms.Length));//反序列，存放在字节数组里
        //    Ms.Close();
        //    return imgByte;
        //}

        /// <summary> 
        /// 获取网络资源转byte
        /// </summary> 
        public static byte[] GetImageByte(string url)
        {
            //WebClient
            using WebClient webClient = new WebClient();
            webClient.Headers.Add("Content-Type", "application/x-www-form-urlencoded");
            webClient.Headers.Add("Accept", "text/plain");

            //responseData
            byte[] responseData = webClient.DownloadData(url);
            return responseData;
        }
    }

}
