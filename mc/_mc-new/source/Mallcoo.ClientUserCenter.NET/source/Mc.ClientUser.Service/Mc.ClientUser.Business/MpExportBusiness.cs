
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

namespace Mc.ClientUser.Business
{
    /// <summary>
    /// MP后台列表导出
    /// </summary>
    public class MpExportBusiness
    {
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
