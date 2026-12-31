using Mc.ClientUser.EBService.MpExportTacticCenter.Util;
using Mc.ClientUser.EBService.MpExportTacticCenter.ViewModel;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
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
    public class MallCardExportManager
    {
        #region 仓储
        private static Mc.ClientUser.ESRepository.MallCardRepo_ES mallCardRepoEs
        {
            get
            {
                return RepositoryContainer.Resolve<Mc.ClientUser.ESRepository.MallCardRepo_ES>();
            }
        }

        private static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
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

        private static UserInfoRepo userInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserInfoRepo>();
            }
        }

        private static MallCardSettingRepo mallCardSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSettingRepo>();
            }
        }

        private static MemberCardConfigRepo memberCardConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigRepo>();
            }
        }

        private static MemberTagRepo memberTagRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberTagRepo>();
            }
        }
        #endregion

        public static async Task<ResponseModel> Exec(Mc.ClientUser.Entity.Task.MpExportBusTask task)
        {
            var res = new ResponseModel();
            SearchMallCardViewModel mallCardModel = null;
            try
            {
                mallCardModel = Newtonsoft.Json.JsonConvert.DeserializeObject<SearchMallCardViewModel>(task.FilterExp);
            }
            catch (Exception ex)
            {

            }

            if (mallCardModel == null)
            {
                return res;
            }

            long count = 0;
            bool openEs = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["EsData_MallCard"]);

            if (openEs)
            {
                var data = await mallCardRepoEs.GetListExport(mallCardModel.MallID, mallCardModel.UserID, mallCardModel.CardNo, mallCardModel.Mobile, mallCardModel.CardTypeID, mallCardModel.ApplyTimeStart, mallCardModel.ApplyTimeEnd, mallCardModel.BonusStart, mallCardModel.BonusEnd, mallCardModel.IsBindUser, mallCardModel.Status, mallCardModel.DataSource, mallCardModel.RefID, mallCardModel.CreateTimeStart, mallCardModel.CreateTimeEnd, mallCardModel.SourceMallID, mallCardModel.ActiveTimeStart, mallCardModel.ActiveTimeEnd, 1, null);
                count = data.Item2;
            }
            else
            {
                count = await mallCardRepo.GetCount(mallCardModel.MallID, mallCardModel.UserID, mallCardModel.CardNo, mallCardModel.Mobile, mallCardModel.CardTypeID, mallCardModel.ApplyTimeStart, mallCardModel.ApplyTimeEnd, mallCardModel.BonusStart, mallCardModel.BonusEnd, mallCardModel.IsBindUser, mallCardModel.Status, mallCardModel.DataSource, mallCardModel.RefID, mallCardModel.CreateTimeStart, mallCardModel.CreateTimeEnd, mallCardModel.SourceMallID, mallCardModel.ActiveTimeStart, mallCardModel.ActiveTimeEnd);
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
                List<MallCard> list;
                if (openEs)
                {
                    var dataList = await mallCardRepoEs.GetListExport(mallCardModel.MallID, mallCardModel.UserID, mallCardModel.CardNo, mallCardModel.Mobile, mallCardModel.CardTypeID, mallCardModel.ApplyTimeStart, mallCardModel.ApplyTimeEnd, mallCardModel.BonusStart, mallCardModel.BonusEnd, mallCardModel.IsBindUser, mallCardModel.Status, mallCardModel.DataSource, mallCardModel.RefID, mallCardModel.CreateTimeStart, mallCardModel.CreateTimeEnd, mallCardModel.SourceMallID, mallCardModel.ActiveTimeStart, mallCardModel.ActiveTimeEnd, pagesize, null);
                    list = dataList.Item1;
                }
                else
                {
                    list = await mallCardRepo.GetListExport(mallCardModel.MallID, mallCardModel.UserID, mallCardModel.CardNo, mallCardModel.Mobile, mallCardModel.CardTypeID, mallCardModel.ApplyTimeStart, mallCardModel.ApplyTimeEnd, mallCardModel.BonusStart, mallCardModel.BonusEnd, mallCardModel.IsBindUser, mallCardModel.Status, mallCardModel.DataSource, mallCardModel.RefID, mallCardModel.CreateTimeStart, mallCardModel.CreateTimeEnd, mallCardModel.SourceMallID, mallCardModel.ActiveTimeStart, mallCardModel.ActiveTimeEnd, pagesize, null);
                }

                if (list == null || list.Count == 0)
                {
                    return res;
                }

                //导出Excel文件
                var title = "会员列表";
                DateTime dt = DateTime.Now;
                string filePath = System.Web.HttpContext.Current.Server.MapPath("~/Temp/MallCard/" + title + dt.ToString("yyyyMMddHHmmss") + "/").TrimEnd('/') + "/";

                var uidlist = list.Select(x => x.UID).ToList();
                //var userinfolist = await userInfoRepo.GetListAsync(x => uidlist.Contains(x.UID));
                var userinfolist = await getUserInfoByUIDList(pagesize, uidlist);
                var mallCardSetting = await mallCardSettingRepo.GetAsync(x => x.MallID == task.MallID);
                var memcardconfiglist = await memberCardConfigRepo.GetListAsync(x => x.MallID == task.MallID && x.Status == Status.Normal);
                var membertaglist = await memberTagRepo.GetListAsync(x => x.MallID == task.MallID && x.IsDel == false);
                var mallList = await mallRepo.GetListAsync(t =>t.Status == Status.Normal, includeFieldExp: t => new { t.ID, t.Name });
                
                //获取CMSUser信息
                var cmsUser = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCmsUserByID(task.MpUserID);

                if (list.Count < pagesize)
                {
                    string fileName = dt.ToString("yyyyMMddHHmmss") + "-[1].xls";
                    Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(DownExcelBLL.GetMallMemberExcelDataTable(list, mallCardSetting, memcardconfiglist, userinfolist, membertaglist, mallList, cmsUser), filePath, fileName);
                }
                else
                {
                    var firstdt = DownExcelBLL.GetMallMemberExcelDataTable(list, mallCardSetting, memcardconfiglist, userinfolist, membertaglist, mallList, cmsUser);
                    filedt.Merge(firstdt);
                    var tempid = list[list.Count - 1].ID;
                    int fileindex = 1;
                    for (int i = 1; i < pagecount; i++)
                    {
                        List<MallCard> _list;
                        if (openEs)
                        {
                            var _dataList = await mallCardRepoEs.GetListExport(mallCardModel.MallID, mallCardModel.UserID, mallCardModel.CardNo, mallCardModel.Mobile, mallCardModel.CardTypeID, mallCardModel.ApplyTimeStart, mallCardModel.ApplyTimeEnd, mallCardModel.BonusStart, mallCardModel.BonusEnd, mallCardModel.IsBindUser, mallCardModel.Status, mallCardModel.DataSource, mallCardModel.RefID, mallCardModel.CreateTimeStart, mallCardModel.CreateTimeEnd, mallCardModel.SourceMallID, mallCardModel.ActiveTimeStart, mallCardModel.ActiveTimeEnd, pagesize, tempid);
                            _list = _dataList.Item1;
                        }
                        else
                        {
                            _list = await mallCardRepo.GetListExport(mallCardModel.MallID, mallCardModel.UserID, mallCardModel.CardNo, mallCardModel.Mobile, mallCardModel.CardTypeID, mallCardModel.ApplyTimeStart, mallCardModel.ApplyTimeEnd, mallCardModel.BonusStart, mallCardModel.BonusEnd, mallCardModel.IsBindUser, mallCardModel.Status, mallCardModel.DataSource, mallCardModel.RefID, mallCardModel.CreateTimeStart, mallCardModel.CreateTimeEnd, mallCardModel.SourceMallID, mallCardModel.ActiveTimeStart, mallCardModel.ActiveTimeEnd, pagesize, tempid);
                        }

                        if (_list == null || _list.Count() == 0)
                        {
                            break;
                        }

                        tempid = _list[_list.Count() - 1].ID;
                        var _uidlist = _list.Select(x => x.UID).ToList();
                        //var _userinfolist = await userInfoRepo.GetListAsync(x => _uidlist.Contains(x.UID));
                        var _userinfolist = await getUserInfoByUIDList(pagesize, _uidlist);
                        var tempdt = DownExcelBLL.GetMallMemberExcelDataTable(_list, mallCardSetting, memcardconfiglist, _userinfolist, membertaglist, mallList, cmsUser);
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
                    bool issure = Mc.Web.Util.Zip.ZipFile(filePath, System.Web.HttpContext.Current.Server.MapPath("~/Temp/MallCard/").TrimEnd('/') + "/" + title + dt.ToString("yyyyMMddHHmmss"), out errStr, title + dt.ToString("yyyyMMddHHmmss"));
                    if (!issure)
                    {
                        await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == task.ExportExcelID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, "压缩文件出错"));
                    }
                    //删除临时导出目录
                    if (System.IO.Directory.Exists(filePath)) //如果存在这个文件夹删除之 
                    {
                        System.IO.Directory.Delete(filePath, true); //删除已空文件夹                 
                    }

                    var path = System.Web.HttpContext.Current.Server.MapPath("~/Temp/MallCard/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip");
                    var ossFileName = title + dt.ToString("yyyyMMddHHmmss") + ".zip";
                    var uploadUrl = ConfigurationManager.AppSettings["UploadBasePath"];
                    var uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(uploadUrl, "MallCard", path, MultiMedia.Upload.Client.Core.Enum.AuthType.Secret);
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

        private static async Task<List<UserInfo>> getUserInfoByUIDList(int pagesize, List<long> uidlist)
        {
            if(uidlist==null || uidlist.Count == 0)
            {
                return new List<UserInfo>();
            }
            var batchSize = 400;
            var userinfolist = new List<UserInfo>();

            try
            {
                for (int i = 0; i < uidlist.Count; i += batchSize)
                {
                    var batch = uidlist.Skip(i).Take(batchSize).ToList();
                    var batchResult = await userInfoRepo.GetListAsync(x => batch.Contains(x.UID));
                    userinfolist.AddRange(batchResult);
                }
            }
            catch (Exception ex) {
                // 处理异常，例如记录日志或重试
                Console.WriteLine($"Error processing batch: {ex.Message}");
                userinfolist = new List<UserInfo>();
                userinfolist = await userInfoRepo.GetListAsync(x => uidlist.Contains(x.UID));
            }

            return userinfolist;
        }
    }
}
