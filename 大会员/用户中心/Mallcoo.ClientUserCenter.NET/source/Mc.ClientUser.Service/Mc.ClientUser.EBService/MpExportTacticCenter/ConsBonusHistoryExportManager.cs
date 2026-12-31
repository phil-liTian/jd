using Mc.ClientUser.EBService.MpExportTacticCenter.Util;
using Mc.ClientUser.EBService.MpExportTacticCenter.ViewModel;
using Mc.ClientUser.Entity;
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
    public class ConsBonusHistoryExportManager
    {
        #region 仓储
        private static Mc.ClientUser.ESRepository.ConsBonusHistoryRepo_ES consBonusHistoryRepoEs
        {
            get
            {
                return RepositoryContainer.Resolve<Mc.ClientUser.ESRepository.ConsBonusHistoryRepo_ES>();
            }
        }

        private static ConsBonusHistoryRepo consBonusHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsBonusHistoryRepo>();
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

        private static MallConfigRepo mallConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepo>();
            }
        }

        private static ConsumePayRepo consumePayRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumePayRepo>();
            }
        }

        private static ConsumePromotionRepo consumePromotionRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumePromotionRepo>();
            }
        }

        private static ShopRepo shopRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopRepo>();
            }
        }

        private static ConsumeRepo consumeRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumeRepo>();
            }
        }

        private static MemberCardConfigRepo memberCardConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigRepo>();
            }
        }

        #endregion
        public static async Task<ResponseModel> Exec(Mc.ClientUser.Entity.Task.MpExportBusTask task)
        {
            var res = new ResponseModel();
            SearchConsBonusHistoryViewModel bonusModel = null;
            try
            {
                bonusModel = Newtonsoft.Json.JsonConvert.DeserializeObject<SearchConsBonusHistoryViewModel>(task.FilterExp);
            }
            catch (Exception ex)
            {

            }

            if (bonusModel == null)
            {
                return res;
            }

            long count = 0;
            bool openEs = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["EsData_ConsBonusHistory"]);

            if (openEs)
            {
                var data = await consBonusHistoryRepoEs.GetListExport(bonusModel.ConsBonusOrigin, bonusModel.MallID, bonusModel.TradeTimeStart, bonusModel.TradeTimeEnd, bonusModel.Mobile, bonusModel.CardNo, bonusModel.TradeSerialNo, bonusModel.ShopName, bonusModel.PayType, bonusModel.BonusVerifyStatus, bonusModel.CreateTimeStart, bonusModel.CreateTimeEnd, bonusModel.DataStatus, bonusModel.AmountStart, bonusModel.AmountEnd, bonusModel.CardTypeID, 1, null);
                count = data.Item2;
            }
            else
            {
                count = await consBonusHistoryRepo.GetCount(bonusModel.ConsBonusOrigin, bonusModel.MallID, bonusModel.TradeTimeStart, bonusModel.TradeTimeEnd, "", bonusModel.Mobile, bonusModel.CardNo, bonusModel.TradeSerialNo, bonusModel.ShopName, bonusModel.PayType, bonusModel.BonusVerifyStatus, bonusModel.CreateTimeStart, bonusModel.CreateTimeEnd, bonusModel.DataStatus, bonusModel.AmountStart, bonusModel.AmountEnd, bonusModel.CardTypeID);
            }

            if (count == 0)
            {
                return res;
            }

            var title = "消费积分记录";
            DateTime dt = DateTime.Now;
            string filePath = System.Web.HttpContext.Current.Server.MapPath("~/Temp/BonusRecord/" + title + dt.ToString("yyyyMMddHHmmss") + "/").TrimEnd('/') + "/";

            try
            {
                int pagesize = 1000;
                int pagecount = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count) / pagesize));
                DataTable filedt = new DataTable();
                List<ConsBonusHistory> list;
                if (openEs)
                {
                    var dataList = await consBonusHistoryRepoEs.GetListExport(bonusModel.ConsBonusOrigin, bonusModel.MallID, bonusModel.TradeTimeStart, bonusModel.TradeTimeEnd, bonusModel.Mobile, bonusModel.CardNo, bonusModel.TradeSerialNo, bonusModel.ShopName, bonusModel.PayType, bonusModel.BonusVerifyStatus, bonusModel.CreateTimeStart, bonusModel.CreateTimeEnd, bonusModel.DataStatus, bonusModel.AmountStart, bonusModel.AmountEnd, bonusModel.CardTypeID, pagesize, null);
                    list = dataList.Item1;
                }
                else
                {
                    list = await consBonusHistoryRepo.GetListrExcel(bonusModel.ConsBonusOrigin, pagesize, bonusModel.MallID, bonusModel.TradeTimeStart, bonusModel.TradeTimeEnd, bonusModel.Mobile, bonusModel.CardNo, bonusModel.TradeSerialNo, bonusModel.ShopName, bonusModel.PayType, bonusModel.BonusVerifyStatus, bonusModel.CreateTimeStart, bonusModel.CreateTimeEnd, bonusModel.DataStatus, bonusModel.AmountStart, bonusModel.AmountEnd, cardtypeid: bonusModel.CardTypeID, id: null);
                }

                if (list == null || list.Count == 0)
                {
                    return res;
                }

                //获取CMSUser信息
                var cmsUser = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCmsUserByID(task.MpUserID);

                var shoplist = new List<Shop>();
                var consumePayList = new List<Entity.Consumes.ConsumePay>();
                var consumePromotionList = new List<Entity.Consumes.ConsumePromotion>();
                var mallConfig = await mallConfigRepo.GetAsync(t => t.MallID == task.MallID);
                bool isHidePhotoUrlExport = false;
                if (mallConfig != null)
                {
                    isHidePhotoUrlExport = mallConfig.IsHidePosTicketBonusUrlExport;
                }

                var tradeIDs = list.Select(x => x.TradeID).ToList();
                //consumePayList = await consumePayRepo.GetListAsync(x => x.MallID == task.MallID && tradeIDs.Contains(x.TradeID));
                consumePayList = await getConsumePayByTradeIDList(pagesize, task.MallID, tradeIDs);

                consumePromotionList = await consumePromotionRepo.GetListAsync(x => x.MallID == task.MallID && tradeIDs.Contains(x.TradeID));
                shoplist = await shopRepo.GetListAsync(x => x.MallID == task.MallID && x.Status == Status.Normal);
                //var consumeList = await consumeRepo.GetListAsync(t => tradeIDs.Contains(t.TradeID) && t.MallID == task.MallID, includeFieldExp: t => new { t.ConsumePhotoList, t.TotalAmount, t.PromotionAmount, t.TradeID, t.MallID });
                var consumeList = await getConsumeByTradeIDList(pagesize, task.MallID, tradeIDs);
                var memberCardConfigList = await memberCardConfigRepo.GetListAsync(t => t.MallID == task.MallID && t.Status == Status.Normal, includeFieldExp: t => new { t.ID, t.Title });
                //导出Excel文件
                if (list.Count < pagesize)
                {
                    string fileName = dt.ToString("yyyyMMddHHmmss") + "-[1].xls";
                    Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(DownExcelBLL.GetConsBonusHistoryExcelDataTable(list, shoplist, consumePayList, consumePromotionList, consumeList, cmsUser, memberCardConfigList, isHidePhotoUrlExport), filePath, fileName);
                }
                else
                {
                    var firstdt = DownExcelBLL.GetConsBonusHistoryExcelDataTable(list, shoplist, consumePayList, consumePromotionList, consumeList, cmsUser, memberCardConfigList, isHidePhotoUrlExport);
                    filedt.Merge(firstdt);
                    var tempid = list[list.Count - 1].ID;
                    int fileindex = 1;
                    for (int i = 1; i <= pagecount; i++)
                    {
                        List<ConsBonusHistory> _list;
                        if (openEs)
                        {
                            var _dataList = await consBonusHistoryRepoEs.GetListExport(bonusModel.ConsBonusOrigin, bonusModel.MallID, bonusModel.TradeTimeStart, bonusModel.TradeTimeEnd, bonusModel.Mobile, bonusModel.CardNo, bonusModel.TradeSerialNo, bonusModel.ShopName, bonusModel.PayType, bonusModel.BonusVerifyStatus, bonusModel.CreateTimeStart, bonusModel.CreateTimeEnd, bonusModel.DataStatus, bonusModel.AmountStart, bonusModel.AmountEnd, bonusModel.CardTypeID, pagesize, tempid);
                            _list = _dataList.Item1;
                        }
                        else
                        {
                            _list = await consBonusHistoryRepo.GetListrExcel(bonusModel.ConsBonusOrigin, pagesize, bonusModel.MallID, bonusModel.TradeTimeStart, bonusModel.TradeTimeEnd, bonusModel.Mobile, bonusModel.CardNo, bonusModel.TradeSerialNo, bonusModel.ShopName, bonusModel.PayType, bonusModel.BonusVerifyStatus, bonusModel.CreateTimeStart, bonusModel.CreateTimeEnd, bonusModel.DataStatus, bonusModel.AmountStart, bonusModel.AmountEnd, cardtypeid: bonusModel.CardTypeID, id: tempid);
                        }

                        if (_list == null || _list.Count() == 0)
                        {
                            break;
                        }

                        //导出Excel文件
                        tempid = _list[_list.Count() - 1].ID;
                        var _tradeIDs = _list.Select(x => x.TradeID).ToList();
                        //var _consumePayList = await consumePayRepo.GetListAsync(x => x.MallID == task.MallID && _tradeIDs.Contains(x.TradeID));
                        var _consumePayList = await getConsumePayByTradeIDList(pagesize, task.MallID, _tradeIDs);
                        var _consumePromotionList = await consumePromotionRepo.GetListAsync(x => x.MallID == task.MallID && _tradeIDs.Contains(x.TradeID));
                        //var _consumeList = await consumeRepo.GetListAsync(t => _tradeIDs.Contains(t.TradeID) && t.MallID == task.MallID, includeFieldExp: t => new { t.ConsumePhotoList, t.TotalAmount, t.PromotionAmount, t.TradeID, t.MallID });
                        var _consumeList = await getConsumeByTradeIDList(pagesize, task.MallID, _tradeIDs);
                        var tempdt = DownExcelBLL.GetConsBonusHistoryExcelDataTable(_list, shoplist, _consumePayList, _consumePromotionList, _consumeList, cmsUser, memberCardConfigList, isHidePhotoUrlExport);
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

        private static async Task<List<Mc.ClientUser.Entity.Consumes.Consume>> getConsumeByTradeIDList(int pagesize,long mallID, List<string> tradeIDList)
        {
            if (tradeIDList == null || tradeIDList.Count == 0)
            {
                return new List<Mc.ClientUser.Entity.Consumes.Consume>();
            }
            var batchSize = 250;
            var consumeList = new List<Mc.ClientUser.Entity.Consumes.Consume>();

            try
            {
                for (int i = 0; i < tradeIDList.Count; i += batchSize)
                {
                    var batch = tradeIDList.Skip(i).Take(batchSize).ToList();
                    var batchResult = await consumeRepo.GetListAsync(t => batch.Contains(t.TradeID) && t.MallID == mallID, includeFieldExp: 
                        t => new { t.ConsumePhotoList, t.TotalAmount, t.PromotionAmount, t.TradeID, t.MallID });

                    consumeList.AddRange(batchResult);
                }
            }
            catch (Exception ex)
            {
                // 处理异常，例如记录日志或重试
                Console.WriteLine($"Error processing batch: {ex.Message}");
                consumeList = new List<Mc.ClientUser.Entity.Consumes.Consume>();

                consumeList = await consumeRepo.GetListAsync(t => tradeIDList.Contains(t.TradeID) && t.MallID == mallID, includeFieldExp: 
                    t => new { t.ConsumePhotoList, t.TotalAmount, t.PromotionAmount, t.TradeID, t.MallID });
            }

            return consumeList;
        }

        private static async Task<List<Mc.ClientUser.Entity.Consumes.ConsumePay>> getConsumePayByTradeIDList(int pagesize, long mallID, List<string> tradeIDList)
        {
            if (tradeIDList == null || tradeIDList.Count == 0)
            {
                return new List<Mc.ClientUser.Entity.Consumes.ConsumePay>();
            }
            var batchSize = 250;
            var consumePayList = new List<Mc.ClientUser.Entity.Consumes.ConsumePay>();

            try
            {
                for (int i = 0; i < tradeIDList.Count; i += batchSize)
                {
                    var batch = tradeIDList.Skip(i).Take(batchSize).ToList();
                    var batchResult = await consumePayRepo.GetListAsync(t => batch.Contains(t.TradeID) && t.MallID == mallID);

                    consumePayList.AddRange(batchResult);
                }
            }
            catch (Exception ex)
            {
                // 处理异常，例如记录日志或重试
                Console.WriteLine($"Error processing batch: {ex.Message}");
                consumePayList = new List<Mc.ClientUser.Entity.Consumes.ConsumePay>();

                consumePayList = await consumePayRepo.GetListAsync(t => tradeIDList.Contains(t.TradeID) && t.MallID == mallID);
            }

            return consumePayList;
        }
        
    }
}
