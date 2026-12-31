using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using ICSharpCode.SharpZipLib.Zip;

namespace Mc.ClientUser.Util
{
    public static class FileUtil
    {
        /// <summary>
        /// 获取OSS下载文件时需要的DictHeaders
        /// </summary>
        /// <returns></returns>
        public static Dictionary<string, string> GetOssDownloadDictHeaders()
        {
            Dictionary<string, string> dictHeaders = new Dictionary<string, string>();
            //dictHeaders.Add("secret", "ec051478-0f40-41fb-8377-6c013baba427");
            dictHeaders.Add("SSOCookie", "ec051478-0f40-41fb-8377-6c013baba427");
            return dictHeaders;
        }

        /// <summary>
        /// http下载文件
        /// </summary>
        /// <param name="url">要下载文件地址</param>
        /// <param name="path">下载到文件地址</param>
        /// <param name="dictHeanders">Header标头字典集合</param>
        /// <returns></returns>
        public static string HttpDownloadFile(string url, string path, Dictionary<string, string> dictHeanders)
        {
            // 设置参数
            HttpWebRequest request = WebRequest.Create(url) as HttpWebRequest;
            if (dictHeanders?.Count > 0)
            {
                foreach (var item in dictHeanders)
                {
                    request.Headers.Add(item.Key, item.Value);
                }
            }
            //request.Headers.Add("secret", "ec051478-0f40-41fb-8377-6c013baba427");
            //发送请求并获取相应回应数据
            HttpWebResponse response = request.GetResponse() as HttpWebResponse;
            //直到request.GetResponse()程序才开始向目标网页发送Post请求
            Stream responseStream = response.GetResponseStream();

            //创建本地文件写入流
            Stream stream = new FileStream(path, FileMode.Create);

            byte[] bArr = new byte[1024];
            int size = responseStream.Read(bArr, 0, (int)bArr.Length);
            while (size > 0)
            {
                stream.Write(bArr, 0, size);
                size = responseStream.Read(bArr, 0, (int)bArr.Length);
            }
            stream.Close();
            responseStream.Close();
            return path;
        }

        #region 解压zip

        public static bool UnZipFile(string zipFilePath, string zipedFolder)
        {
            if (!System.IO.File.Exists(zipFilePath))
            {
                return false;
            }

            using (ZipInputStream s = new ZipInputStream(System.IO.File.OpenRead(zipFilePath)))
            {
                ZipEntry theEntry;
                while ((theEntry = s.GetNextEntry()) != null)
                {
                    string directoryName = Path.GetDirectoryName(theEntry.Name);
                    string fileName = Path.GetFileName(theEntry.Name);

                    // create directory
                    if (!System.IO.Directory.Exists(zipedFolder))
                    {
                        Directory.CreateDirectory(zipedFolder);
                    }

                    if (fileName != String.Empty)
                    {
                        using (FileStream streamWriter = System.IO.File.Create(zipedFolder + "/" + fileName))
                        {

                            int size = 2048;
                            byte[] data = new byte[2048];
                            while (true)
                            {
                                size = s.Read(data, 0, data.Length);
                                if (size > 0)
                                {
                                    streamWriter.Write(data, 0, size);
                                }
                                else
                                {
                                    break;
                                }
                            }
                        }
                    }
                }
            }
            return true;
        }
        #endregion

        #region 清空文件夹
        public static void DeleteDir(string path)
        {
            //判断文件夹是否存在
            if (System.IO.Directory.Exists(path))
            {
                //获取文件夹数组
                string[] dirs = System.IO.Directory.GetDirectories(path);
                //获取文件数组
                string[] files = System.IO.Directory.GetFiles(path);
                //遍历所有文件
                foreach (var item in files)
                {
                    //删除文件
                    System.IO.File.Delete(item);
                }

                //遍历所有文件夹
                foreach (var item in dirs)
                {
                    System.IO.Directory.Delete(item, true);
                }
            }
        }

        #endregion
    }
}
