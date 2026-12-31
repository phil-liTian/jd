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
using Mc.ClientUser.ESRepository;
using Mc.Mall.Entity;
using Org.BouncyCastle.Asn1.Ocsp;

namespace Mc.ClientUser.EBService.MpExportTacticCenter
{
    public class CsTicketBonusExportManager
    {
        private static Mc.ClientUser.ESRepository.CsTicketBonusRepo_ES csTicketBonusRepoEs
        {
            get
            {
                return RepositoryContainer.Resolve<Mc.ClientUser.ESRepository.CsTicketBonusRepo_ES>();
            }
        }
        private static CsTicketBonusRepo csTicketBonusRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CsTicketBonusRepo>();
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
            SearchCsTicketBonusViewModel bonusModel = null;
            try
            {
                bonusModel = Newtonsoft.Json.JsonConvert.DeserializeObject<SearchCsTicketBonusViewModel>(task.FilterExp);
            }
            catch (Exception ex)
            {

            }

            if (bonusModel == null)
            {
                return res;
            }
            long count = bonusModel.Count;
            bool openEs = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["EsData_CsTicketBonus"]);
            try
            {
                int pagesize = 2000;
                int pagecount = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count) / pagesize));
                //var list = await posTicketBonusRepo.GetListExport(mallId.Value, cardno, mobile, applytimestart, applytimeend, tradetimestart, tradetimeend, approvedtimestart, approvedtimeend, status, verifyErrCode, pagesize, null);
                DataTable filedt = new DataTable();
                List<CsTicketBonus> list;
                if (openEs)
                {
                    var dataList = await csTicketBonusRepoEs.GetListExport(bonusModel.MallID, bonusModel.CardNo, bonusModel.Mobile, bonusModel.ApplyTimeStart, bonusModel.ApplyTimeEnd, bonusModel.Status, bonusModel.VerifyErrCode, bonusModel.IsAIReceiptDiscern, bonusModel.PayType, bonusModel.ConsumePayList, pagesize, null);
                    list = dataList.Item1;
                }
                else
                {
                    list = await csTicketBonusRepo.GetListExport(bonusModel.MallID, bonusModel.CardNo, bonusModel.Mobile, bonusModel.ApplyTimeStart, bonusModel.ApplyTimeEnd, bonusModel.Status, bonusModel.VerifyErrCode, bonusModel.IsAIReceiptDiscern, bonusModel.PayType, bonusModel.ConsumePayList, pagesize, null);
                }
                if (list == null || list.Count == 0)
                {
                    return res;
                }

                //获取CMSUser信息
                var cmsUser = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCmsUserByID(task.MpUserID);
                //获取商场高级配置
                var mallConfig = await mallConfigRepo.GetAsync(t => t.MallID == bonusModel.MallID);

                //是否开启客服台积分AI小票识别
                var isOpenCsBonusReceiptDiscern = false;
                if (bonusModel.IsOpenCsTicketBonusReceiptDiscern == 1)
                {
                    isOpenCsBonusReceiptDiscern = true;
                }
                bool isHidePhotoUrlExport = false;
                if (mallConfig != null)
                {
                    isHidePhotoUrlExport = mallConfig.IsHidePosTicketBonusUrlExport;
                }

                //导出Excel文件
                var title = "客服台积分列表";
                DateTime dt = DateTime.Now;
                string filePath = System.Web.HttpContext.Current.Server.MapPath("~/Temp/CsTicketBonus/"+ title + dt.ToString("yyyyMMddHHmmss") + "/").TrimEnd('/') + "/";

                var shoplist = await shopRepo.GetListAsync(x => x.MallID == bonusModel.MallID && x.Status == Status.Normal);
                if (list.Count < pagesize)
                {
                    string fileName = dt.ToString("yyyyMMddHHmmss") + "-[1].xls";
                    Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(DownExcelBLL.GetCsTicketBonusDataTable(list, shoplist, cmsUser, isHidePhotoUrlExport, isOpenCsBonusReceiptDiscern), filePath, fileName);
                }
                else
                {
                    var firstdt = DownExcelBLL.GetCsTicketBonusDataTable(list, shoplist, cmsUser, isHidePhotoUrlExport, isOpenCsBonusReceiptDiscern);
                    filedt.Merge(firstdt);
                    var tempid = list[list.Count - 1].ID;
                    int fileindex = 1;
                    for (int i = 1; i < pagecount; i++)
                    {
                        //var _list = await posTicketBonusRepo.GetListExport(mallId.Value, cardno, mobile, applytimestart, applytimeend, tradetimestart, tradetimeend, approvedtimestart, approvedtimeend, status, verifyErrCode, pagesize, tempid);
                        List<CsTicketBonus> _list;
                        if (openEs)
                        {
                            var _dataList = await csTicketBonusRepoEs.GetListExport(bonusModel.MallID, bonusModel.CardNo, bonusModel.Mobile, bonusModel.ApplyTimeStart, bonusModel.ApplyTimeEnd, bonusModel.Status, bonusModel.VerifyErrCode, bonusModel.IsAIReceiptDiscern, bonusModel.PayType, bonusModel.ConsumePayList, pagesize, tempid);
                            _list = _dataList.Item1;
                        }
                        else
                        {
                            _list = await csTicketBonusRepo.GetListExport(bonusModel.MallID, bonusModel.CardNo, bonusModel.Mobile, bonusModel.ApplyTimeStart, bonusModel.ApplyTimeEnd, bonusModel.Status, bonusModel.VerifyErrCode, bonusModel.IsAIReceiptDiscern, bonusModel.PayType, bonusModel.ConsumePayList, pagesize, tempid);
                        }
                        if (_list != null && _list.Count() > 0)
                        {
                            tempid = _list[_list.Count() - 1].ID;
                            var tempdt = DownExcelBLL.GetCsTicketBonusDataTable(_list, shoplist, cmsUser, isHidePhotoUrlExport, isOpenCsBonusReceiptDiscern);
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
                    bool issure = Mc.Web.Util.Zip.ZipFile(filePath, System.Web.HttpContext.Current.Server.MapPath("~/Temp/CsTicketBonus/").TrimEnd('/') + "/" + title + dt.ToString("yyyyMMddHHmmss"), out errStr, title + dt.ToString("yyyyMMddHHmmss"));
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

                    var path = System.Web.HttpContext.Current.Server.MapPath("~/Temp/CsTicketBonus/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip");
                    var ossFileName = title + dt.ToString("yyyyMMddHHmmss") + ".zip";
                    var uploadUrl = ConfigurationManager.AppSettings["UploadBasePath"];
                    //var ossUrl = WebConfig.Site_Oss;
                    var uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(uploadUrl, "CsTicketBonus", path);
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
