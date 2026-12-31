using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomConsole.Util
{
    public class UploadFileToOss
    {
        private static string UploadOssUrl = ConfigurationManager.AppSettings["UploadOssUrl"];

        /// <summary>
        /// 失败重复上传(重试3次)
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public static Tuple<bool, string> UploadFileT(string filePath)
        {
            var result = UploadFile(filePath);
            if (result.Item1)
            {
                return result;
            }
            result = UploadFile(filePath);
            if (result.Item1)
            {
                return result;
            }
            result = UploadFile(filePath);
            return result;
        }

        /// <summary>
        /// 上传图片至OSS
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public static Tuple<bool, string> UploadFile(string filePath)
        {
            var filename = Guid.NewGuid() + ".pdf";
            // 上传至服务器
            var result = Mc.MultiMedia.Upload.Client.FW.PubUtil.UpLoadFile(UploadOssUrl, "custom/bill/photos", System.IO.Path.Combine(filePath + filename), Mc.MultiMedia.Upload.Client.FW.Enum.AuthType.Secret);
            if (string.IsNullOrEmpty(result.Item1))
            {
                return new Tuple<bool, string>(true, result.Item2);
            }
            return new Tuple<bool, string>(false, result.Item1);
        }

        public static string ConvertToBase64(string path)
        {
            FileStream fsForRead = new FileStream(path, FileMode.Open);
            string base64Str = "";
            try
            {
                //读写指针移到距开头10个字节处
                fsForRead.Seek(0, SeekOrigin.Begin);
                byte[] bs = new byte[fsForRead.Length];
                int log = Convert.ToInt32(fsForRead.Length);
                //从文件中读取10个字节放到数组bs中
                fsForRead.Read(bs, 0, log);
                base64Str = Convert.ToBase64String(bs);
            }
            catch (Exception ex)
            {
                Console.Write(ex.Message);
            }
            finally
            {
                fsForRead.Close();
            }
            return base64Str;
        }
    }
}
