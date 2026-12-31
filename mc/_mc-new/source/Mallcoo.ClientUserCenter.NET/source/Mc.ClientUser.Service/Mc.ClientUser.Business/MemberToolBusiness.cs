
using Mc.ClientUser.Business.BusinessCommon;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.CRMSync;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgent;
using Mc.ClientUser.Util;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.MessageCenter.Protocol;
using Mc.MessageCenter.Client;
using Mc.ClientUser.ThirdPartAgentOnline;
using Mc.ClientUser.Business.BonusTacticCenter;
using Mc.ClientUser.Cache;
using System.Data;
using System.IO;
using System.Configuration;
using ICSharpCode.SharpZipLib.Zip;
using Mallcoo.Extensions;
using NLog;

namespace Mc.ClientUser.Business
{
    /// <summary>
    /// 会员工具
    /// </summary>
    public class MemberToolBusiness
    {
        /// <summary>
        /// 删除文件Or文件夹
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="fileDirPath"></param>
        private static void DeleteFileOrDir(string filePath, string fileDirPath)
        {
            if (!string.IsNullOrEmpty(filePath) && System.IO.File.Exists(filePath))
            {
                //删除文件
                System.IO.File.Delete(filePath);
            }

            if (!string.IsNullOrEmpty(fileDirPath) && System.IO.Directory.Exists(fileDirPath))
            {
                //清空文件夹
                FileUtil.DeleteDir(fileDirPath);
                //删除文件夹
                System.IO.Directory.Delete(fileDirPath);
            }
        }


        /// <summary>
        /// 转换数据DataTable(下载文件并转换成DataTable)
        /// </summary>
        /// <param name="fileUrl"></param>
        /// <param name="businessType">(1:批量修改会员信息；2:批量打标签；3:批量开卡；4:批量调整会员等级)</param>
        /// <returns></returns>
        public static ResponseModel<DataTable> ConvertToDataTable(string fileUrl, int businessType)
        {
            ResponseModel<DataTable> res = new ResponseModel<DataTable>();
            var filePath = string.Empty;
            var unFilePath = string.Empty;
            var fileName = "";
            try
            {
                switch (businessType)
                {
                    case 1:
                        fileName = "BatchUploadUpdateMember";
                        break;
                    case 2:
                        fileName = "BatchUploadMemberTag";
                        break;
                    case 3:
                        fileName = "BatchUploadOpenCard";
                        break;
                    case 4:
                        fileName = "BatchUploadLevel";
                        break;
                    default:
                        break;
                }

                if (string.IsNullOrWhiteSpace(fileUrl))
                {
                    res.Code = -1;
                    res.Message = "上传文件地址为空";

                    return res;
                }
                //文件访问链接转换
                var fileSrc = fileUrl.Contains("http://") || fileUrl.Contains("https://") ? fileUrl : Mc.Web.Util.ImageUtility.GetBigFileByUrl(fileUrl, 1);
                //文件读取OSS，需要加上AuthType：（认证类型：1、C端认证；2、MP后台认证；3、secret方式认证）
                fileSrc = fileSrc + "?AuthType=3";
                string tempFilePath = System.Web.HttpContext.Current.Server.MapPath("~/Temp");  //对应于路径的Web服务器上的物理文件路径
                if (!System.IO.Directory.Exists(tempFilePath))
                {
                    System.IO.Directory.CreateDirectory(tempFilePath);
                }

                ///下载文件到本地服务器
                filePath = FileUtil.HttpDownloadFile(fileSrc, tempFilePath +"/" + fileName + ".zip", FileUtil.GetOssDownloadDictHeaders());
                //挂起一秒后执行
                System.Threading.Thread.Sleep(1000);
                unFilePath = System.IO.Path.GetDirectoryName(filePath) + string.Format("/{0}{1}{2}", DateTime.Now.ToString("yyyy-MM-dd-HH-mm-"), new Random().Next(99), fileName);
                //解压zip文件
                if (!Mc.ClientUser.Util.FileUtil.UnZipFile(filePath, unFilePath))
                {
                    res.Code = -1;
                    res.Message = "没有找到这个压缩文件" + filePath;
                    return res;
                }

                //判断解压后的文件夹是否存在
                if (!Directory.Exists(unFilePath))
                {
                    res.Code = -1;
                    res.Message = "没有找到这个压缩包解压后的文件" + unFilePath;
                    return res;
                }
                //获取解压后文件夹中的excel文件
                var excelFile = Directory.GetFiles(unFilePath).FirstOrDefault(x => x.ToLower().EndsWith(".xlsx") || x.ToLower().EndsWith(".xls") || x.ToLower().EndsWith("csv"));
                if (!System.IO.File.Exists(excelFile))
                {
                    Mc.ClientUser.Util.Loger.GetInstance.LogInfo(string.Format("{0}_{1}_{2}", "没有找到Excel文件",filePath,unFilePath));
                    DeleteFileOrDir(filePath, unFilePath);
                    res.Code = -1;
                    res.Message = "没有找到Excel文件";
                    return res;
                }
                //将Excel中的数据导入到DataTable中
                res.Data = Mc.Web.Util.ExcelHelper.ExcelToDataTable(excelFile, null, true);
            }
            catch (Exception ex)
            {
                res.Code = -1;
                res.Message = ex.Message;
            }

            DeleteFileOrDir(filePath, unFilePath);

            return res;
        }

        /// <summary>
        /// 上传文件-oss
        /// </summary>
        /// <param name="fileDt"></param>
        /// <param name="businessType">(1:批量修改会员信息；2:批量打标签；3:批量开卡；4:批量调整会员等级)</param>
        /// <returns></returns>
        public static ResponseModel<string> UploadFileToOss(DataTable fileDt, int businessType)
        {
            ResponseModel<string> res = new ResponseModel<string>();
            Dictionary<int, string> dict = new Dictionary<int, string>();
            DateTime curTime = DateTime.Now;
            var title = "批量修改会员信息工具";
            var fileName = "BatchUploadUpdateMember";

            switch (businessType)
            {
                case 1:
                    title = "批量修改会员信息工具";
                    fileName = "BatchUploadUpdateMember";
                    break;
                case 2:
                    title = "批量打标签工具";
                    fileName = "BatchUploadMemberTag";
                    break;
                case 3:
                    title = "批量开卡工具";
                    fileName = "BatchUploadOpenCard";
                    break;
                case 4:
                    title = "批量调整等级工具";
                    fileName = "BatchUploadLevel";
                    break;
                default:
                    break;
            }

            string tempFilePath = System.Web.HttpContext.Current.Server.MapPath("~/Temp");  //对应于路径的Web服务器上的物理文件路径
            string filePath = (tempFilePath + "/" + fileName + "/" + title + curTime.ToString("yyyyMMddHHmmss") + "/");
            string _fileName = curTime.ToString("yyyyMMddHHmmss") + ".xls";
            Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(fileDt, filePath, _fileName);
            fileDt.Clear();

            if (System.IO.Directory.Exists(filePath) && System.IO.Directory.GetFiles(filePath, "*.xls").Length > 0)
            {
                string errStr = "";
                bool issure = Mc.Web.Util.Zip.ZipFile(filePath, (tempFilePath + "/" + fileName + "/") + title + curTime.ToString("yyyyMMddHHmmss"), out errStr, title + curTime.ToString("yyyyMMddHHmmss"));
                if (!issure)
                {
                    res.Code = -1;
                    res.Message = "压缩文件出错";
                    return res;
                }
                //删除临时导出目录
                if (System.IO.Directory.Exists(filePath)) //如果存在这个文件夹删除之 
                {
                    System.IO.Directory.Delete(filePath, true); //删除已空文件夹                 
                }

                var path = (tempFilePath + "/" + fileName + "/" + title + curTime.ToString("yyyyMMddHHmmss") + ".zip");
                var ossFileName = title + curTime.ToString("yyyyMMddHHmmss") + ".zip";
                var uploadUrl = ConfigurationManager.AppSettings["UploadBasePath"];
                var uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(uploadUrl, fileName, path, MultiMedia.Upload.Client.Core.Enum.AuthType.Secret);
                if (System.IO.File.Exists(path))
                {
                    System.IO.File.Delete(path);
                }
                if (string.IsNullOrEmpty(uploadResult.Item1))
                {
                    res.Data = uploadResult.Item2 + "?alias=" + System.Web.HttpUtility.UrlEncode(ossFileName);
                    return res;
                }
                else
                {
                    res.Code = -1;
                    res.Message = "生成失败，异常原因：【服务器异常】" + uploadResult.Item1;
                    return res;
                }

            }
            else
            {
                res.Code = -1;
                res.Message = "生成失败，异常原因：【服务器异常】";
                return res;
            }

            return res;
        }
    }
}
