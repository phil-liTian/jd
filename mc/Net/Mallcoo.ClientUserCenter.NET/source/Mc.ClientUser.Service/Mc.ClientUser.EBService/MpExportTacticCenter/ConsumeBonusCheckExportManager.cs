using Mc.ClientUser.EBService.MpExportTacticCenter.Util;
using Mc.ClientUser.EBService.MpExportTacticCenter.ViewModel;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.Consumes;
using Mc.ClientUser.Entity.Task;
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
using System.Threading.Tasks;
using System.Web;

namespace Mc.ClientUser.EBService.MpExportTacticCenter
{
    public class ConsumeBonusCheckExportManager
    {
        #region 仓储
        private static ConsumeBonusCheckRecordRepo consumeBonusCheckRecordRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumeBonusCheckRecordRepo>();
            }
        }

        private static ExportExcelRepo exportExcelRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ExportExcelRepo>();
            }
        }

        private static Mc.ClientUser.ESRepository.ConsumeBonusCheckRecordRepo_ES consumeBonusCheckRecordRepoEs
        {
            get
            {
                return RepositoryContainer.Resolve<Mc.ClientUser.ESRepository.ConsumeBonusCheckRecordRepo_ES>();
            }
        }
        #endregion

        public static async Task<ResponseModel> Exec(Mc.ClientUser.Entity.Task.MpExportBusTask task)
        {
            var res = new ResponseModel();
            SearchConsumeBonusCheckViewModel checkModel = null;
            try
            {
                checkModel = Newtonsoft.Json.JsonConvert.DeserializeObject<SearchConsumeBonusCheckViewModel>(task.FilterExp);
            }
            catch (Exception ex)
            {

            }

            if (checkModel == null)
            {
                return res;
            }

            long count = 0;
            bool openEs = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["EsData_ConsumeBonusCheck"]);
            if (openEs)
            {
                var data = await consumeBonusCheckRecordRepoEs.GetListExport(checkModel.MallID, checkModel.CheckStatus, checkModel.ConsBonusOrigin, checkModel.CardNo, checkModel.Mobile, checkModel.TradeSerialNo, checkModel.ShopName, checkModel.TradeTimeStart, checkModel.TradeTimeEnd, checkModel.CreateTimeStart, checkModel.CreateTimeEnd, 1, null, checkModel.UserID, checkModel.ShopID, checkModel.ProcessingOnly);
                count = data.Item2;
            }
            else
            {
                var filter = consumeBonusCheckRecordRepo.GetFilter(checkModel.MallID, checkModel.CheckStatus, checkModel.ConsBonusOrigin, checkModel.CardNo, checkModel.Mobile, checkModel.TradeSerialNo, checkModel.ShopName, checkModel.TradeTimeStart, checkModel.TradeTimeEnd, checkModel.CreateTimeStart, checkModel.CreateTimeEnd, checkModel.UserID, checkModel.ShopID, checkModel.ProcessingOnly);
                count = await consumeBonusCheckRecordRepo.CountAsync(filter);
            }

            if (count == 0)
            {
                return res;
            }

            var title = "消费积分核查记录";
            DateTime dt = DateTime.Now;
            string filePath = System.Web.HttpContext.Current.Server.MapPath("~/Temp/BonusRecord/" + title + dt.ToString("yyyyMMddHHmmss") + "/").TrimEnd('/') + "/";

            try
            {
                int pagesize = 1000;
                int pagecount = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count) / pagesize));
                DataTable filedt = new DataTable();
                List<ConsumeBonusCheckRecord> list;
                if (openEs)
                {
                    var dataList = await consumeBonusCheckRecordRepoEs.GetListExport(checkModel.MallID, checkModel.CheckStatus, checkModel.ConsBonusOrigin, checkModel.CardNo, checkModel.Mobile, checkModel.TradeSerialNo, checkModel.ShopName, checkModel.TradeTimeStart, checkModel.TradeTimeEnd, checkModel.CreateTimeStart, checkModel.CreateTimeEnd, pagesize, null, checkModel.UserID, checkModel.ShopID, checkModel.ProcessingOnly);
                    list = dataList.Item1;
                }
                else
                {
                    list = await consumeBonusCheckRecordRepo.GetListrExcelAsync(checkModel.MallID, checkModel.CheckStatus, checkModel.ConsBonusOrigin, checkModel.CardNo, checkModel.Mobile, checkModel.TradeSerialNo, checkModel.ShopName, checkModel.TradeTimeStart, checkModel.TradeTimeEnd, checkModel.CreateTimeStart, checkModel.CreateTimeEnd, pagesize, null, checkModel.UserID, checkModel.ShopID, checkModel.ProcessingOnly);
                }

                if (list == null || list.Count == 0)
                {
                    return res;
                }

                //获取CMSUser信息
                var cmsUser = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCmsUserByID(task.MpUserID);

                //导出Excel文件
                if (list.Count < pagesize)
                {
                    string fileName = dt.ToString("yyyyMMddHHmmss") + "-[1].xls";
                    Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(DownExcelBLL.GetConsumeBonusCheckDataTable(list, cmsUser), filePath, fileName);
                }
                else
                {
                    var firstdt = DownExcelBLL.GetConsumeBonusCheckDataTable(list, cmsUser);
                    filedt.Merge(firstdt);
                    var tempid = list[list.Count - 1].ID;
                    int fileindex = 1;
                    for (int i = 1; i <= pagecount; i++)
                    {
                        List<ConsumeBonusCheckRecord> _list;
                        if (openEs)
                        {
                            var _dataList = await consumeBonusCheckRecordRepoEs.GetListExport(checkModel.MallID, checkModel.CheckStatus, checkModel.ConsBonusOrigin, checkModel.CardNo, checkModel.Mobile, checkModel.TradeSerialNo, checkModel.ShopName, checkModel.TradeTimeStart, checkModel.TradeTimeEnd, checkModel.CreateTimeStart, checkModel.CreateTimeEnd, pagesize, tempid, checkModel.UserID, checkModel.ShopID, checkModel.ProcessingOnly);
                            _list = _dataList.Item1;
                        }
                        else
                        {
                            _list = await consumeBonusCheckRecordRepo.GetListrExcelAsync(checkModel.MallID, checkModel.CheckStatus, checkModel.ConsBonusOrigin, checkModel.CardNo, checkModel.Mobile, checkModel.TradeSerialNo, checkModel.ShopName, checkModel.TradeTimeStart, checkModel.TradeTimeEnd, checkModel.CreateTimeStart, checkModel.CreateTimeEnd, pagesize, tempid, checkModel.UserID, checkModel.ShopID, checkModel.ProcessingOnly);
                        }

                        if (_list == null || _list.Count() == 0)
                        {
                            break;
                        }

                        tempid = _list[_list.Count() - 1].ID;
                        var tempdt = DownExcelBLL.GetConsumeBonusCheckDataTable(_list, cmsUser);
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
                    bool issure = Mc.Web.Util.Zip.ZipFile(filePath, System.Web.HttpContext.Current.Server.MapPath("~/Temp/BonusRecord/").TrimEnd('/') + "/" + title + dt.ToString("yyyyMMddHHmmss"), out errStr, title + dt.ToString("yyyyMMddHHmmss"));
                    if (!issure)
                    {
                        await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == task.ExportExcelID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, "压缩文件出错"));
                    }
                    //删除临时导出目录
                    if (System.IO.Directory.Exists(filePath)) //如果存在这个文件夹删除之
                    {
                        System.IO.Directory.Delete(filePath, true); //删除已空文件夹
                    }

                    var path = System.Web.HttpContext.Current.Server.MapPath("~/Temp/BonusRecord/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip");

                    var ossFileName = title + dt.ToString("yyyyMMddHHmmss") + ".zip";
                    var uploadUrl = ConfigurationManager.AppSettings["UploadBasePath"];
                    var uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(uploadUrl, "BonusRecord", path);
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
