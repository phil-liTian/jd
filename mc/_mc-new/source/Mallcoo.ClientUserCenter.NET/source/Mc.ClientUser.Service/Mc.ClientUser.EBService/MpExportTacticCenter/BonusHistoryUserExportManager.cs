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
    public class BonusHistoryUserExportManager
    {
        #region 仓储
        private static Mc.ClientUser.ESRepository.BonusHistoryUserRepo_ES bonusHistoryUserRepoEs
        {
            get
            {
                return RepositoryContainer.Resolve<Mc.ClientUser.ESRepository.BonusHistoryUserRepo_ES>();
            }
        }

        private static BonusHistoryUserRepo bonusHistoryUserRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BonusHistoryUserRepo>();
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
            SearchBonusHistoryUserViewModel bonusModel = null;
            try
            {
                bonusModel = Newtonsoft.Json.JsonConvert.DeserializeObject<SearchBonusHistoryUserViewModel>(task.FilterExp);
            }
            catch (Exception ex)
            {

            }

            if (bonusModel == null)
            {
                return res;
            }

            long count = 0;
            bool openEs = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["EsData_BonusHistoryUser"]);

            if (openEs)
            {
                var data = await bonusHistoryUserRepoEs.GetListExport(bonusModel.MallID, bonusModel.BonusTimeStart, bonusModel.BonusTimeEnd, bonusModel.Status, bonusModel.BonusType, "", bonusModel.Mobile, bonusModel.CardNo, bonusModel.BonusVerifyStatus,bonusModel.BonusAsyncStatus, bonusModel.CreateTimeStart, bonusModel.CreateTimeEnd, bonusModel.DataStatus, pageSize: 1, id: null);
                count = data.Item2;
            }
            else
            {
                count = await bonusHistoryUserRepo.GetCount(bonusModel.MallID, bonusModel.BonusTimeStart, bonusModel.BonusTimeEnd, bonusModel.Status, bonusModel.BonusType, "", bonusModel.Mobile, bonusModel.CardNo, bonusModel.BonusVerifyStatus, bonusModel.BonusAsyncStatus, bonusModel.CreateTimeStart, bonusModel.CreateTimeEnd, bonusModel.DataStatus);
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
                List<BonusHistoryUser> list;
                if (openEs)
                {
                    var dataList = await bonusHistoryUserRepoEs.GetListExport(bonusModel.MallID, bonusModel.BonusTimeStart, bonusModel.BonusTimeEnd, bonusModel.Status, bonusModel.BonusType, "", bonusModel.Mobile, bonusModel.CardNo, bonusModel.BonusVerifyStatus, bonusModel.BonusAsyncStatus, bonusModel.CreateTimeStart, bonusModel.CreateTimeEnd, bonusModel.DataStatus, pageSize: pagesize, id: null);
                    list = dataList.Item1;
                }
                else
                {
                    list = await bonusHistoryUserRepo.GetListrExcel(bonusModel.MallID, bonusModel.BonusTimeStart, bonusModel.BonusTimeEnd, bonusModel.Status, bonusModel.BonusType, "", bonusModel.Mobile, bonusModel.CardNo, bonusModel.BonusVerifyStatus, bonusModel.BonusAsyncStatus, bonusModel.CreateTimeStart, bonusModel.CreateTimeEnd, bonusModel.DataStatus, pageSize: pagesize, id: null);
                }

                if (list == null || list.Count == 0)
                {
                    return res;
                }

                //获取CMSUser信息
                var cmsUser = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCmsUserByID(task.MpUserID);

                //导出Excel文件
                var title = "会员积分历史列表";
                DateTime dt = DateTime.Now;
                string filePath = System.Web.HttpContext.Current.Server.MapPath("~/Temp/BonusHistoryUser/" + title + dt.ToString("yyyyMMddHHmmss") + "/").TrimEnd('/') + "/";
                if (list.Count < pagesize)
                {
                    string fileName = dt.ToString("yyyyMMddHHmmss") + "-[1].xls";
                    Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(DownExcelBLL.GetBonusHistoryUserDataTable(list, cmsUser), filePath, fileName);
                }
                else
                {
                    var firstdt = DownExcelBLL.GetBonusHistoryUserDataTable(list, cmsUser);
                    filedt.Merge(firstdt);
                    var tempid = list[list.Count - 1].ID;
                    int fileindex = 1;
                    for (int i = 1; i <= pagecount; i++)
                    {
                        List<BonusHistoryUser> _list;
                        if (openEs)
                        {
                            var _dataList = await bonusHistoryUserRepoEs.GetListExport(bonusModel.MallID, bonusModel.BonusTimeStart, bonusModel.BonusTimeEnd, bonusModel.Status, bonusModel.BonusType, "", bonusModel.Mobile, bonusModel.CardNo, bonusModel.BonusVerifyStatus, bonusModel.BonusAsyncStatus,bonusModel.CreateTimeStart, bonusModel.CreateTimeEnd, bonusModel.DataStatus, pageSize: pagesize, id: tempid);
                            _list = _dataList.Item1;
                        }
                        else
                        {
                            _list = await bonusHistoryUserRepo.GetListrExcel(bonusModel.MallID, bonusModel.BonusTimeStart, bonusModel.BonusTimeEnd, bonusModel.Status, bonusModel.BonusType, "", bonusModel.Mobile, bonusModel.CardNo, bonusModel.BonusVerifyStatus, bonusModel.BonusAsyncStatus, bonusModel.CreateTimeStart, bonusModel.CreateTimeEnd, bonusModel.DataStatus, pageSize: pagesize, id: tempid);
                        }

                        if (_list == null || _list.Count() == 0)
                        {
                            break;
                        }

                        tempid = _list[_list.Count() - 1].ID;
                        var tempdt = DownExcelBLL.GetBonusHistoryUserDataTable(_list, cmsUser);
                        filedt.Merge(tempdt);

                        if (filedt.Rows.Count == task.ExportExcelID)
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
                    bool issure = Mc.Web.Util.Zip.ZipFile(filePath, System.Web.HttpContext.Current.Server.MapPath("~/Temp/BonusHistoryUser/").TrimEnd('/') + "/" + title + dt.ToString("yyyyMMddHHmmss"), out errStr, title + dt.ToString("yyyyMMddHHmmss"));
                    if (!issure)
                    {
                        await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == task.ExportExcelID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, "压缩文件出错"));
                    }
                    //删除临时导出目录
                    if (System.IO.Directory.Exists(filePath)) //如果存在这个文件夹删除之 
                    {
                        System.IO.Directory.Delete(filePath, true); //删除已空文件夹                 
                    }

                    var path = System.Web.HttpContext.Current.Server.MapPath("~/Temp/BonusHistoryUser/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip");
                    var ossFileName = title + dt.ToString("yyyyMMddHHmmss") + ".zip";
                    var uploadUrl = ConfigurationManager.AppSettings["UploadBasePath"];
                    var uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(uploadUrl, "BonusHistoryUser", path);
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
