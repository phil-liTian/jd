using Mc.ClientUser.EBService.MpExportTacticCenter.ViewModel;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Enum;
using Mc.ClientUser.EBService.MpExportTacticCenter.Util;
using MongoDB.Driver;
using System.Configuration;
using System.Web;

namespace Mc.ClientUser.EBService.MpExportTacticCenter
{
    public class PosTicketBonusExportManager
    {
        private static Mc.ClientUser.ESRepository.PosTicketBonusRepo_ES posTicketBonusRepoEs
        {
            get
            {
                return RepositoryContainer.Resolve<Mc.ClientUser.ESRepository.PosTicketBonusRepo_ES>();
            }
        }
        private static PosTicketBonusRepo posTicketBonusRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PosTicketBonusRepo>();
            }
        }
        public static ShopRepo shopRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopRepo>();
            }
        }
        private static MallConfigRepo mallConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepo>();
            }
        }
        private static ExportExcelRepo exportExcelRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ExportExcelRepo>();
            }
        }
        public static async Task<ResponseModel> Exec(Mc.ClientUser.Entity.Task.MpExportBusTask task)
        {
            var res = new ResponseModel();
            SearchPosTicketBonusViewModel bonusModel = null;
            try
            {
                bonusModel = Newtonsoft.Json.JsonConvert.DeserializeObject<SearchPosTicketBonusViewModel>(task.FilterExp);
            }
            catch (Exception ex)
            {

            }

            if (bonusModel == null)
            {
                return res;
            }
            long count = bonusModel.Count;
            bool openEs = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["EsData_PosTicketBonus"]);
            try
            {
                int pagesize = 2000;
                int pagecount = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count) / pagesize));
                List<PosTicketBonus> list;
                DataTable filedt = new DataTable();
                if (openEs)
                {
                    var dataList = await posTicketBonusRepoEs.GetListExport(bonusModel.MallID, bonusModel.CardNo, bonusModel.Mobile, bonusModel.ApplyTimeStart, bonusModel.ApplyTimeEnd, bonusModel.TradeTimeStart, bonusModel.TradeTimeEnd, bonusModel.ApprovedTimeStart, bonusModel.ApprovedTimeEnd, bonusModel.Status, bonusModel.VerifyErrCode, bonusModel.Approver, bonusModel.IsInvoiceAutomaticPass, bonusModel.ReceiptActionStatus, bonusModel.ReceiptSampleReVerifyStatus, pagesize, null);
                    list = dataList.Item1;
                }
                else
                {
                    list = await posTicketBonusRepo.GetListExport(bonusModel.MallID, bonusModel.CardNo, bonusModel.Mobile, bonusModel.ApplyTimeStart, bonusModel.ApplyTimeEnd, bonusModel.TradeTimeStart, bonusModel.TradeTimeEnd, bonusModel.ApprovedTimeStart, bonusModel.ApprovedTimeEnd, bonusModel.Status, bonusModel.VerifyErrCode, bonusModel.Approver, bonusModel.IsAssignOrIntervene, bonusModel.IsInvoiceAutomaticPass, bonusModel.ReceiptActionStatus, bonusModel.ReceiptSampleReVerifyStatus, pagesize, null);
                }
                if (list == null || list.Count == 0)
                {
                    return res;
                }
                //获取CMSUser信息
                var cmsUser = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCmsUserByID(task.MpUserID);
                //导出Excel文件
                var title = "拍照积分列表";
                DateTime dt = DateTime.Now;
                string filePath = System.Web.HttpContext.Current.Server.MapPath("~/Temp/PosTicketBonus/" +title + dt.ToString("yyyyMMddHHmmss") + "/").TrimEnd('/') + "/";

                var shoplist = await shopRepo.GetListAsync(x => x.MallID == bonusModel.MallID && x.Status == Status.Normal);

                var mallConfig = await mallConfigRepo.GetAsync(t => t.MallID == bonusModel.MallID);
                bool isHidePosTicketBonusUrlExport = false;
                if (mallConfig != null)
                {
                    isHidePosTicketBonusUrlExport = mallConfig.IsHidePosTicketBonusUrlExport;
                }
                if (list.Count < pagesize)
                {
                    string fileName = dt.ToString("yyyyMMddHHmmss") + "-[1].xls";
                    Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(DownExcelBLL.GetPosTicketBonusDataTable(list, shoplist, cmsUser, isHidePosTicketBonusUrlExport), filePath, fileName);
                }
                else
                {
                    var firstdt = DownExcelBLL.GetPosTicketBonusDataTable(list, shoplist, cmsUser, isHidePosTicketBonusUrlExport);
                    filedt.Merge(firstdt);
                    var tempid = list[list.Count - 1].ID;
                    int fileindex = 1;
                    for (int i = 1; i < pagecount; i++)
                    {
                        List<PosTicketBonus> _list;
                        if (openEs)
                        {
                            var _dataList = await posTicketBonusRepoEs.GetListExport(bonusModel.MallID, bonusModel.CardNo, bonusModel.Mobile, bonusModel.ApplyTimeStart, bonusModel.ApplyTimeEnd, bonusModel.TradeTimeStart, bonusModel.TradeTimeEnd, bonusModel.ApprovedTimeStart, bonusModel.ApprovedTimeEnd, bonusModel.Status, bonusModel.VerifyErrCode,bonusModel.Approver, bonusModel.IsInvoiceAutomaticPass, bonusModel.ReceiptActionStatus, bonusModel.ReceiptSampleReVerifyStatus, pagesize, tempid);
                            _list = _dataList.Item1;
                        }
                        else
                        {
                            _list = await posTicketBonusRepo.GetListExport(bonusModel.MallID, bonusModel.CardNo, bonusModel.Mobile, bonusModel.ApplyTimeStart, bonusModel.ApplyTimeEnd, bonusModel.TradeTimeStart, bonusModel.TradeTimeEnd, bonusModel.ApprovedTimeStart, bonusModel.ApprovedTimeEnd, bonusModel.Status, bonusModel.VerifyErrCode, bonusModel.Approver, bonusModel.IsAssignOrIntervene, bonusModel.IsInvoiceAutomaticPass, bonusModel.ReceiptActionStatus, bonusModel.ReceiptSampleReVerifyStatus, pagesize, tempid);
                        }
                        if (_list != null && _list.Count() > 0)
                        {
                            tempid = _list[_list.Count() - 1].ID;
                            var tempdt = DownExcelBLL.GetPosTicketBonusDataTable(_list, shoplist, cmsUser, isHidePosTicketBonusUrlExport);
                            filedt.Merge(tempdt);

                            if (filedt.Rows.Count == task.ExportCount)
                            {
                                string _fileName = dt.ToString("yyyyMMddHHmmss") + "-[" + fileindex + "].xls";
                                Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(filedt, filePath, _fileName);
                                fileindex++;
                                filedt.Clear();
                            }
                        }
                        else
                        {
                            break;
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
                    bool issure = Mc.Web.Util.Zip.ZipFile(filePath, System.Web.HttpContext.Current.Server.MapPath("~/Temp/PosTicketBonus/").TrimEnd('/') + "/" + title + dt.ToString("yyyyMMddHHmmss"), out errStr, title + dt.ToString("yyyyMMddHHmmss"));
                    if (!issure)
                    {
                        var itemDesc = "压缩文件出错:"+ errStr;
                        await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == task.ExportExcelID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));
                    }
                    //删除临时导出目录
                    if (System.IO.Directory.Exists(filePath)) //如果存在这个文件夹删除之 
                    {
                        System.IO.Directory.Delete(filePath, true); //删除已空文件夹                 
                    }

                    var path = System.Web.HttpContext.Current.Server.MapPath("~/Temp/PosTicketBonus/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip");
                    var ossFileName = title + dt.ToString("yyyyMMddHHmmss") + ".zip";
                    var uploadUrl = ConfigurationManager.AppSettings["UploadBasePath"];
                    var uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(uploadUrl, "PosTicketBonus", path);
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
                    var itemDesc = "生成失败，异常原因：【服务器异常】";
                    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == task.ExportExcelID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));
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
