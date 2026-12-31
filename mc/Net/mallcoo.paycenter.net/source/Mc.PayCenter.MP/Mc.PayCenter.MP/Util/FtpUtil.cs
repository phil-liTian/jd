using System;
using System.IO;
using System.Net;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.MP.Util
{
    /// <summary>
    /// 
    /// </summary>
    public class FtpUtil
    {
        private static Log _ftpUtilLog = new Log("SyncFileLogger");


        /// <summary>
        /// 上传文件
        /// </summary>
        /// <param name="server">ftp地址</param>
        /// <param name="port">端口号</param>
        /// <param name="userName">ftp用户名</param>
        /// <param name="password">ftp密码</param>
        /// <param name="remoteFile">远程路径</param>
        /// <param name="localFile">本地文件路径</param>
        public static bool UploadFile(string server, int port, string userName, string password, string remoteFile, string localFile)
        {
            //上传是否成功
            bool isSuccess = false;

            _ftpUtilLog.Info("开始连接FTP：" + server + ":" + port + "/" + userName + "/" + password);
            Console.WriteLine("开始连接FTP：" + server + ":" + port + "/" + userName + "/" + password);

            string uri = GetServerUri(server, port);
            try
            {
                //判断文件的目录是否存在,不存在则创建 
                FtpCheckDirectoryExist(remoteFile, uri, userName, password);

                string urlPath = uri + "/" + remoteFile;
                FtpWebRequest ftp = GetRequest(urlPath, userName, password);

                _ftpUtilLog.Info("成功连接FTP：" + server + ":" + port + userName + "/" + password);
                Console.WriteLine("成功连接FTP：" + server + ":" + port + userName + "/" + password);

                //设置FTP命令 设置所要执行的FTP命令，
                ftp.Method = System.Net.WebRequestMethods.Ftp.UploadFile;
                //指定文件传输的数据类型
                ftp.UseBinary = true;
                ftp.UsePassive = true;

                FileInfo fileInfo = new FileInfo(localFile);
                //告诉ftp文件大小
                ftp.ContentLength = fileInfo.Length;
                //缓冲大小设置为2KB
                const int BufferSize = 2048;
                byte[] content = new byte[BufferSize];
                int dataRead;

                _ftpUtilLog.Info("开始上传：" + urlPath);
                Console.WriteLine("开始上传：" + urlPath);

                //打开一个文件流 (System.IO.FileStream) 去读上传的文件
                using (FileStream fs = fileInfo.OpenRead())
                {
                    _ftpUtilLog.Info("成功打开了本地文件，开始打开FTP上传管道进行上传");
                    Console.WriteLine("成功打开了本地文件，开始打开FTP上传管道进行上传");
                    //把上传的文件写入流
                    using (Stream rs = ftp.GetRequestStream())
                    {
                        _ftpUtilLog.Info("成功打开FTP上传管道进行上传，开始写入文件");
                        Console.WriteLine("成功打开FTP上传管道进行上传，开始写入文件");
                        DateTime nowTime = DateTime.Now;
                        //计算需要记录日志的边界（记10次日志）
                        long logNum = fileInfo.Length / (2048 / 1024) / 10;
                        do
                        {
                            //do while循环最多60分钟，超过后会强制跳出
                            if (nowTime.AddMinutes(60) < DateTime.Now) {
                                _ftpUtilLog.Info("do while 循环已经超时，强制跳出循环");
                                Console.WriteLine("do while 循环已经超时，强制跳出循环");
                                break;
                            }

                            //每次读文件流的2KB
                            dataRead = fs.Read(content, 0, BufferSize);
                            rs.Write(content, 0, dataRead);
                        } while (!(dataRead < BufferSize));
                    }
                }
                _ftpUtilLog.Info("FTP文件写入完毕，开始返回FTP服务器响应");
                Console.WriteLine("FTP文件写入完毕，开始返回FTP服务器响应");
                using (FtpWebResponse response = ftp.GetResponse() as FtpWebResponse)
                {
                    if (response?.StatusCode == FtpStatusCode.ClosingControl ||
                        response?.StatusCode == FtpStatusCode.ClosingData ||
                        response?.StatusCode == FtpStatusCode.FileActionOK)
                    {
                        isSuccess = true;
                        _ftpUtilLog.Info("上传成功：" + urlPath);
                        Console.WriteLine("上传成功：" + urlPath);
                    }
                    else
                    {
                        _ftpUtilLog.Info("上传失败：{0}, {1}, {2}", response?.StatusCode, response?.StatusDescription, urlPath);
                        Console.WriteLine("上传失败：{0}, {1}, {2}", response?.StatusCode, response?.StatusDescription, urlPath);
                    }
                }
            }
            catch (Exception ex)
            {
                _ftpUtilLog.Info("上传失败，失败原因为：{0}", ex);
                Console.WriteLine("上传失败，失败原因为：{0}", ex);
            }
            return isSuccess;
        }
        /// <summary>
        /// 校验服务器文件是否上传完成
        /// </summary>
        /// <param name="server"></param>
        /// <param name="port"></param>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        /// <param name="remoteFile"></param>
        /// <param name="localFile"></param>
        /// <returns></returns>
        public static bool CheckFile(string server, int port, string userName, string password, string remoteFile, string localFile)
        {
            bool success = false;
            try
            {
                long serverFileSize;
                long localFileSize;

                _ftpUtilLog.Info("开始校验FTP文件");
                Console.WriteLine("开始校验FTP文件");
                string fileUri = GetServerUri(server, port) + "/" + remoteFile;
                FtpWebRequest ftp = GetRequest(fileUri, userName, password);

                ftp.Method = WebRequestMethods.Ftp.GetFileSize;
                using (FtpWebResponse response = ftp.GetResponse() as FtpWebResponse)
                {
                    if (response == null || response.StatusCode != FtpStatusCode.FileStatus)
                    {
                        _ftpUtilLog.Info("文件校验失败，原因：FTP服务器返回的response为null或response.StatusCode的状态不是FtpStatusCode.FileStatus");
                        Console.WriteLine("文件校验失败，原因：FTP服务器返回的response为null或response.StatusCode的状态不是FtpStatusCode.FileStatus");
                        return false;
                    }
                    serverFileSize = response.ContentLength;
                }
                if (serverFileSize == 0)
                {
                    _ftpUtilLog.Info("文件校验失败，原因：从FTP服务器获取的文件大小是0");
                    Console.WriteLine("文件校验失败，原因：从FTP服务器获取的文件大小是0");
                    return false;
                }

                FileInfo localFileInfo = new FileInfo(localFile);
                localFileSize = localFileInfo.Length;
                if (localFileSize == serverFileSize)
                {
                    _ftpUtilLog.Info("文件校验完成，结果：通过");
                    Console.WriteLine("文件校验完成，结果：通过");
                    success = true;
                }
                else
                {
                    _ftpUtilLog.Info("文件校验不通过，原因：FTP服务器上获取的文件大小与本地不一致（FTP服务器文件大小：{0}，本地文件大小：{1}）", serverFileSize, localFileSize);
                    Console.WriteLine("文件校验不通过，原因：FTP服务器上获取的文件大小与本地不一致（FTP服务器文件大小：{0}，本地文件大小：{1}）", serverFileSize, localFileSize);
                }
            }
            catch (Exception ex)
            {
                _ftpUtilLog.Info("校验文件失败，{0} {1} {2} {3} {4} {5}, 失败原因为：{6}", server, port, userName, password, remoteFile, localFile, ex);
                Console.WriteLine("校验文件失败，{0} {1} {2} {3} {4} {5}, 失败原因为：{6}", server, port, userName, password, remoteFile, localFile, ex);
            }
            return success;
        }

        //判断文件的目录是否存在,不存在则创建  
        public static void FtpCheckDirectoryExist(string destFilePath, string URI, string userName, string password)
        {
            string fullDir = FtpParseDirectory(destFilePath);
            string[] dirs = fullDir.Split('/');
            string curDir = "/";
            for (int i = 0; i < dirs.Length; i++)
            {
                string dir = dirs[i];
                //如果是以/开始的路径,第一个为空    
                if (dir != null && dir.Length > 0)
                {
                    try
                    {
                        curDir += dir + "/";
                        FtpMakeDir(curDir, URI, userName, password);
                    }
                    catch (Exception)
                    { }
                }
            }
        }

        public static string FtpParseDirectory(string destFilePath)
        {
            return destFilePath.Substring(0, destFilePath.LastIndexOf("/"));
        }

        //创建目录  
        public static Boolean FtpMakeDir(string remoteFile, string URI, string userName, string password)
        {
            FtpWebRequest ftp = GetRequest(URI + remoteFile.TrimEnd('/'), userName, password);
            try
            {
                ftp.Method = WebRequestMethods.Ftp.MakeDirectory;
                ftp.UseBinary = false;
                ftp.UsePassive = false;
                FtpWebResponse response = (FtpWebResponse)ftp.GetResponse();
                response.Close();
            }
            catch (Exception )
            {
                ftp.Abort();
                return false;
            }
            ftp.Abort();
            return true;
        }

        /// <summary>
        /// 获取FTP请求对象
        /// </summary>
        /// <param name="URI"></param>
        /// <param name="username"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        private static FtpWebRequest GetRequest(string URI, string username, string password)
        {
            //根据服务器信息FtpWebRequest创建类的对象
            FtpWebRequest result = (FtpWebRequest)FtpWebRequest.Create(URI);
            //提供身份验证信息
            result.Credentials = new System.Net.NetworkCredential(username, password);
            //设置请求完成之后是否保持到FTP服务器的控制连接，默认值为true
            result.KeepAlive = false;
            //1小时超时
            result.Timeout = 3600000;
            return result;
        }

        private static string GetServerUri(string server, int port)
        {
            string uri = string.Empty;
            /*
             * FTP的URL中，文件路径最前面的必须要是 / ，而不能是\\或\
             */

            if (port != 0)
            {
                uri = "FTP://" + server + ":" + port;
            }
            else
            {
                uri = "FTP://" + server;
            }
            return uri;
        }
    }
}
