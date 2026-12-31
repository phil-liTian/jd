using Mc.ClientUser.EBService.MpExportTacticCenter.Util;
using Mc.ClientUser.EBService.MpExportTacticCenter.ViewModel;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Mc.ClientUser.EBService.MpExportTacticCenter
{
    public class UserExportManager
    {
        #region 仓储
        private static ProjectConfigRepo projectConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ProjectConfigRepo>();
            }
        }

        private static Mc.ClientUser.ESRepository.UserRepo_ES userRepoEs
        {
            get
            {
                return RepositoryContainer.Resolve<Mc.ClientUser.ESRepository.UserRepo_ES>();
            }
        }

        private static UserRepo userRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserRepo>();
            }
        }

        private static UserSNSInfoRepo userSNSInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserSNSInfoRepo>();
            }
        }

        private static MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }

        private static ExportExcelRepo exportExcelRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ExportExcelRepo>();
            }
        }
        #endregion

        public static async Task<ResponseModel> Exec(Mc.ClientUser.Entity.Task.MpExportBusTask task)
        {
            var res = new ResponseModel();

            List<long> mallids = new List<long>();
            var projectconfig = await projectConfigRepo.GetAsync(x => x.IDList.Contains(task.MallID));
            if (projectconfig != null)
            {
                mallids = projectconfig.IDList;
            }

            SearchUserViewModel userModel = null;
            try
            {
                userModel = Newtonsoft.Json.JsonConvert.DeserializeObject<SearchUserViewModel>(task.FilterExp);
            }
            catch (Exception ex)
            {

            }

            if (userModel == null)
            {
                return res;
            }


            long count = 0;
            bool openEs = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["EsData_User"]);
            if (openEs)
            {
                var data = await userRepoEs.GetListExport(mallids, userModel.NickName, userModel.Mobile, userModel.ApplyTimeStart, userModel.ApplyTimeEnd, userModel.Status, null, userModel.SourceMallID, 1);
                count = data.Item2;
            }
            else
            {
                count = await userRepo.GetCount(mallids, userModel.NickName, userModel.Mobile, userModel.ApplyTimeStart, userModel.ApplyTimeEnd, userModel.Status, null, userModel.SourceMallID);
            }

            if (count == 0)
            {
                return res;
            }

            try
            {
                int pagesize = 2000;
                int pagecount = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count) / pagesize));
                DataTable filedt = new DataTable();
                List<User> list;
                if (openEs)
                {
                    var dataList = await userRepoEs.GetListExport(mallids, userModel.NickName, userModel.Mobile, userModel.ApplyTimeStart, userModel.ApplyTimeEnd, userModel.Status, null, userModel.SourceMallID, pagesize);
                    list = dataList.Item1;
                }
                else
                {
                    list = await userRepo.GetListExport(mallids, userModel.NickName, userModel.Mobile, userModel.ApplyTimeStart, userModel.ApplyTimeEnd, userModel.Status, pagesize, null, userModel.SourceMallID);
                }

                if (list == null || list.Count == 0)
                {
                    return res;
                }

                //导出Excel文件
                var title = "用户列表";
                DateTime dt = DateTime.Now;
                string filePath = System.Web.HttpContext.Current.Server.MapPath("~/Temp/User/" + title + dt.ToString("yyyyMMddHHmmss") + "/").TrimEnd('/') + "/";  //对应于路径的Web服务器上的物理文件路径

                var uidlist = list.Select(x => x.ID).ToList();
                var usersnsinfolist = await userSNSInfoRepo.GetListAsync(x => x.MallID == task.MallID && x.Status == Status.Normal && uidlist.Contains(x.UserID) && x.SNSEnum == SNSType.WeiXin);

                //获取CMSUser信息
                var cmsUser = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCmsUserByID(task.MpUserID);
                var mallList = new List<Mall.Entity.Mall>();
                var mall = await mallRepo.GetAsync(t => t.ID == task.MallID && t.Status == Status.Normal);
                if (mall != null)
                {
                    mallList = await mallRepo.GetListAsync(t => t.GroupID == mall.GroupID && t.SubGroupID == mall.SubGroupID && t.Status == Status.Normal, includeFieldExp: t => new { t.ID, t.Name });
                }

                if (list.Count < pagesize)
                {
                    string fileName = dt.ToString("yyyyMMddHHmmss") + "-[1].xls";
                    Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(DownExcelBLL.GetUserExcelDataTable(list, usersnsinfolist, mallList, cmsUser), filePath, fileName);
                }
                else
                {
                    var firstdt = DownExcelBLL.GetUserExcelDataTable(list, usersnsinfolist, mallList, cmsUser);
                    filedt.Merge(firstdt);
                    var tempid = list[list.Count - 1].ID;
                    int fileindex = 1;
                    for (int i = 1; i < pagecount; i++)
                    {
                        List<User> _list;
                        if (openEs)
                        {
                            var _dataList = await userRepoEs.GetListExport(mallids, userModel.NickName, userModel.Mobile, userModel.ApplyTimeStart, userModel.ApplyTimeEnd, userModel.Status, tempid, userModel.SourceMallID, pagesize);
                            _list = _dataList.Item1;
                        }
                        else
                        {
                            _list = await userRepo.GetListExport(mallids, userModel.NickName, userModel.Mobile, userModel.ApplyTimeStart, userModel.ApplyTimeEnd, userModel.Status, pagesize, tempid, userModel.SourceMallID, true);
                        }

                        if (_list == null || _list.Count() == 0)
                        {
                            break;
                        }

                        tempid = _list[_list.Count() - 1].ID;

                        var _uidlist = _list.Select(x => x.ID).ToList();
                        var _usersnsinfolist = await userSNSInfoRepo.GetListAsync(x => x.MallID == task.MallID && x.Status == Status.Normal && _uidlist.Contains(x.UserID) && x.SNSEnum == SNSType.WeiXin);
                        var tempdt = DownExcelBLL.GetUserExcelDataTable(_list, _usersnsinfolist, mallList, cmsUser);
                        filedt.Merge(tempdt);

                        if (filedt.Rows.Count == task.ExportCount)
                        {
                            string _fileName = dt.ToString("yyyyMMddHHmmss") + "-[" + fileindex + "].xls";
                            Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(filedt, filePath, _fileName);
                            fileindex++;
                            filedt.Clear();
                        }
                    }
                    if (filedt.Rows.Count > 0)
                    {
                        string _fileName = dt.ToString("yyyyMMddHHmmss") + "-[" + fileindex + "].xls";
                        Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(filedt, filePath, _fileName);
                        filedt.Clear();
                    }
                }

                if (System.IO.Directory.Exists(filePath) && System.IO.Directory.GetFiles(filePath, "*.xls").Length > 0)
                {
                    string errStr = "";
                    bool issure = Mc.Web.Util.Zip.ZipFile(filePath, System.Web.HttpContext.Current.Server.MapPath("~/Temp/User/").TrimEnd('/') + "/" + title + dt.ToString("yyyyMMddHHmmss"), out errStr, title + dt.ToString("yyyyMMddHHmmss"));
                    if (!issure)
                    {
                        await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == task.ExportExcelID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, "压缩文件出错"));
                    }
                    //删除临时导出目录
                    if (System.IO.Directory.Exists(filePath)) //如果存在这个文件夹删除之 
                    {
                        System.IO.Directory.Delete(filePath, true); //删除已空文件夹                 
                    }

                    var path = System.Web.HttpContext.Current.Server.MapPath("~/Temp/User/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip");
                    var ossFileName = title + dt.ToString("yyyyMMddHHmmss") + ".zip";
                    var uploadUrl = ConfigurationManager.AppSettings["UploadBasePath"];
                    var uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(uploadUrl, "User", path, MultiMedia.Upload.Client.Core.Enum.AuthType.Secret);
                    if (System.IO.File.Exists(path))
                    {
                        System.IO.File.Delete(path);
                    }
                    if (string.IsNullOrEmpty(uploadResult.Item1))
                    {
                        //修改下载地址以及状态
                        await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == task.ExportExcelID, t => t
                        .Set(x => x.ExportExcelStatus, ExportExcelStatus.ExportSuccess)
                        .Set(x => x.DownloadUrl, uploadResult.Item2 + "?alias=" + HttpUtility.UrlEncode(ossFileName)));
                    }
                    else
                    {
                        //修改下载地址以及状态
                        await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == task.ExportExcelID, t => t
                        .Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure)
                        .Set(x => x.Desc, "文件上传OSS失败"));
                    }
                }
                else
                {
                    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == task.ExportExcelID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, "生成失败，异常原因：【服务器异常】"));
                }
            }
            catch (Exception ex)
            {
                await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == task.ExportExcelID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, ex.ToString()));
            }

            return res;
        }
    }
}
