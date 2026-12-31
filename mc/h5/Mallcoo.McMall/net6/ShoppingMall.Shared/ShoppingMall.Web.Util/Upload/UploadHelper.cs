//using Mc.MultiMedia.Upload.Client.FW.Enum;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Web.Util
{
    public static class UploadHelper
    {
        /// <summary>
        /// 文件上传
        /// </summary>
        /// <param name="uploadUrl">上传地址</param>
        /// <param name="fileKey">oss folder</param>
        /// <param name="filePath">文件路径</param>
        /// <returns></returns>
        public static Tuple<string, string,string> UploadFile(string uploadUrl, string fileKey, string filePath)
        {
           return Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(uploadUrl, fileKey, filePath);
        }

        /// <summary>
        /// base64上传
        /// </summary>
        /// <param name="uploadUrl"></param>
        /// <param name="data"></param>
        /// <param name="fileKey"></param>
        /// <returns></returns>
        public static Tuple<string, string,string> UpLoadBase64(string uploadUrl, string data, string fileKey, string fileName)
        {
            if (!uploadUrl.Contains("UpLoad/UpLoadBase64"))
            {
                uploadUrl += "UpLoad/UpLoadBase64";
            }
            return Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadBase64(uploadUrl, data, fileKey, fileName);
        }

    }

    internal class FileRes
    {
        public string Err
        {
            get;
            set;
        }

        public string FilePath
        {
            get;
            set;
        }

        public string FileGuid
        {
            get;
            set;
        }

        public string fileType
        {
            get;
            set;
        }

        public string fullPath
        {
            get;
            set;
        }
    }
}
