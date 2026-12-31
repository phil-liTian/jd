using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Util
{
    /// <summary>
    /// 图片处理工具
    /// </summary>
    public class ImageUtil
    {
        public static string GetImageBase64String(string imageUrl)
        {
            //图片二进制
            byte[] imageBytes;
            HttpWebRequest requestImage = (HttpWebRequest)WebRequest.Create(imageUrl);
            HttpWebResponse responseImage = (HttpWebResponse)requestImage.GetResponse();
            using (Stream resStream = responseImage.GetResponseStream())
            {

                List<byte> bytes = new List<byte>();
                int b2 = 0;
                while ((b2 = resStream.ReadByte()) != -1)
                {
                    bytes.Add((byte)b2);
                }
                imageBytes = bytes.ToArray();
                responseImage.Close();
                requestImage.Abort();
            }
            return Convert.ToBase64String(imageBytes);
        }
    }
}
