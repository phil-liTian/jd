using ICSharpCode.SharpZipLib.Zip;
using Mallcoo.PMS.Client;
using MallCoo.Framework.MongoDB;
using Mc.ClientUser.Entity.OCRTemplate;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Enum.OcrTemplate;
using Mc.ClientUser.MP.Business;
using Mc.ClientUser.MP.WebSite.Extensions;
using Mc.ClientUser.MP.WebSite.Filters;
using Mc.ClientUser.MP.WebSite.Models;
using Mc.ClientUser.MP.WebSite.Util;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Util;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using System.Data;
using System.IO;
using System.Net;
using System.Text;
using System.Web;
using Mc.MultiMedia.OSS.Client.Core.Enum;

namespace Mc.ClientUser.MP.WebSite.Controllers
{
    [CheckMaint("XTSCOMS")]
    public class OCRTemplateController : BaseController
    {
        #region 仓储
        private MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }
        private ExportExcelRepo exportExcelRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ExportExcelRepo>();
            }
        }
        private static OCRShopTemplateRepo _OCRShopTemplateRepo
        {
            get
            {
                return RepositoryContainer.Resolve<OCRShopTemplateRepo>();
            }
        }
        private static OCRShopTemplateRecordRepo _OCRShopTemplateRecordRepo
        {
            get
            {
                return RepositoryContainer.Resolve<OCRShopTemplateRecordRepo>();
            }
        }
        private RVMallRuleConfigRepo rvMallRuleConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RVMallRuleConfigRepo>();
            }
        }
        private OcrDiscernResultDetailRepo _OcrDiscernResultDetailRepo
        {
            get
            {
                return RepositoryContainer.Resolve<OcrDiscernResultDetailRepo>();
            }
        }
        private OcrBasicRepo _OcrBasicRepo
        {
            get
            {
                return RepositoryContainer.Resolve<OcrBasicRepo>();
            }
        }
        private OcrShopAutomationLockRepo _OcrShopAutomationLockRepo
        {
            get
            {
                return RepositoryContainer.Resolve<OcrShopAutomationLockRepo>();
            }
        }
        private RVShopRuleConfigRepo _RVShopRuleConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RVShopRuleConfigRepo>();
            }
        }
        private ReceiptPersonnelRepo receiptPersonnelRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ReceiptPersonnelRepo>();
            }
        }
        private RVMallGroupingRepo rVMallGroupingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RVMallGroupingRepo>();
            }
        }
        private MallConfigRepo mallConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepo>();
            }
        }
        private OcrRecognizeRepo _OcrRecognizeRepo
        {
            get
            {
                return RepositoryContainer.Resolve<OcrRecognizeRepo>();
            }
        }
        private OcrShopAutomationAliasTempRepo _OcrShopAutomationAliasTempRepo
        {
            get
            {
                return RepositoryContainer.Resolve<OcrShopAutomationAliasTempRepo>();
            }
        }
        private OcrBatchTestTaskRepo _OcrBatchTestTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<OcrBatchTestTaskRepo>();
            }
        }
        private OcrBatchTestDiscernResultRepo _OcrBatchTestDiscernResultRepo
        {
            get
            {
                return RepositoryContainer.Resolve<OcrBatchTestDiscernResultRepo>();
            }
        }
        private OcrBatchTestTemplateRepo _OcrBatchTestTemplateRepo
        {
            get
            {
                return RepositoryContainer.Resolve<OcrBatchTestTemplateRepo>();
            }
        }
        private OcrBatchTestBasicRepo _OcrBatchTestBasicRepo
        {
            get
            {
                return RepositoryContainer.Resolve<OcrBatchTestBasicRepo>();
            }
        }
        private OcrShopAliasStatisticsRepo _OcrShopAliasStatisticsRepo
        {
            get
            {
                return RepositoryContainer.Resolve<OcrShopAliasStatisticsRepo>();
            }
        }
        private OcrShopAutomationTimeResultRepo _OcrShopAutomationTimeResultRepo
        {
            get
            {
                return RepositoryContainer.Resolve<OcrShopAutomationTimeResultRepo>();
            }
        }
        private OcrShopAutomationTimeStatisticsRepo _OcrShopAutomationTimeStatisticsRepo
        {
            get
            {
                return RepositoryContainer.Resolve<OcrShopAutomationTimeStatisticsRepo>();
            }
        }
        private OcrShopAutomationDateResultRepo _OcrShopAutomationDateResultRepo
        {
            get
            {
                return RepositoryContainer.Resolve<OcrShopAutomationDateResultRepo>();
            }
        }
        private OcrShopAutomationDateStatisticsRepo _OcrShopAutomationDateStatisticsRepo
        {
            get
            {
                return RepositoryContainer.Resolve<OcrShopAutomationDateStatisticsRepo>();
            }
        }
        private OcrShopAutomationTradeNoResultRepo _OcrShopAutomationTradeNoResultRepo
        {
            get
            {
                return RepositoryContainer.Resolve<OcrShopAutomationTradeNoResultRepo>();
            }
        }
        private OcrShopAutomationTradeNoStatisticsRepo _OcrShopAutomationTradeNoStatisticsRepo
        {
            get
            {
                return RepositoryContainer.Resolve<OcrShopAutomationTradeNoStatisticsRepo>();
            }
        }
        private OcrShopAutomationAmountResultRepo _OcrShopAutomationAmountResultRepo
        {
            get
            {
                return RepositoryContainer.Resolve<OcrShopAutomationAmountResultRepo>();
            }
        }
        private OcrShopAmountStatisticsRepo _OcrShopAmountStatisticsRepo
        {
            get
            {
                return RepositoryContainer.Resolve<OcrShopAmountStatisticsRepo>();
            }
        }

        OCRTemplateBusiness _OCRTemplateBusiness = RepositoryContainer.Resolve<OCRTemplateBusiness>();

        #endregion

        #region 商户识别模版管理

        /// <summary>
        /// 商户识别模版新增
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.OCRTemplateEdit)]
        public async Task<ActionResult> OCRTemplateAdd(long id, long shopId = 0)
        {
            var mall = await mallRepo.GetAsync(x => x.ID == id && x.Status == Status.Normal);
            ViewBag.Mall = mall;
            if (shopId > 0)
            {
                var shop = await shopRepo.GetAsync(x => x.ID == shopId && x.Status == Status.Normal);
                ViewBag.Shop = shop;
            }
            return View();
        }
        /// <summary>
        /// 获取商家列表数据
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> GetShopListByMallID(long? mallId)
        {
            List<object> dataList = new List<object>();
            if (mallId.HasValue && mallId.Value > 0)
            {
                var shopList = await shopRepo.GetListAsync(t => t.MallID == mallId && t.Status == Status.Normal);
                if (shopList != null)
                {
                    foreach (var shop in shopList)
                    {
                        dataList.Add(new
                        {
                            ID = shop.ID,
                            Name = shop.Name,
                            //Floor = shop.FloorName,
                            Logo = shop.Logo ?? "",
                        });
                    }
                }
            }

            return Json(new { total = dataList.Count(), shops = dataList });
        }
        /// <summary>
        /// 商户识别模版修改
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.OCRTemplateEdit)]
        public async Task<ActionResult> OCRTemplateEdit(long mId, long templateId)
        {
            var mall = await mallRepo.GetAsync(x => x.ID == mId && x.Status == Status.Normal);
            ViewBag.Mall = mall;
            var template = await _OCRShopTemplateRepo.GetAsync(x => x.ID == templateId && x.Status != Status.Deleted);
            ViewBag.Template = template;
            if (template != null)
            {
                ViewBag.Template = template.ToSpec();
                var tempList = await _OCRShopTemplateRecordRepo.GetListAsync(x => x.TemplateID == template.ID,
                    sortExp: s => s.ID, sortType: SortType.Descending);
                var tempLateRecordList = tempList.Where(x => x.EditType != EditType.AutoArchiv && x.EditType != EditType.DayAutoArchiv).ToList();
                var autoList = tempList.Where(x => x.EditType == EditType.AutoArchiv).ToList();
                var autoDayList = tempList.Where(x => x.EditType == EditType.DayAutoArchiv).ToList();
                tempLateRecordList.AddRange(autoList);
                tempLateRecordList.AddRange(autoDayList);
                ViewBag.TempLateList = tempLateRecordList;
                var OcrMallLock = await _OcrShopAutomationLockRepo.GetAsync(x => x.MallID == mId && x.ShopID == template.ShopID && x.TemplateID == templateId);
                ViewBag.OcrMallLock = OcrMallLock;
            }

            return View();
        }
        public async Task<JsonResult> GetOCRTemplateRecord(long templateId, int type)
        {
            if (type == 1)
            {
                var template = await _OCRShopTemplateRepo.GetAsync(x => x.ID == templateId && x.Status != Status.Deleted);
                if (template == null)
                    return JsonResult(new { success = false, mess = "未找到该模版" });
                else
                    return JsonResult(new { success = true, data = template.ToSpec() });
            }
            else
            {
                var template = await _OCRShopTemplateRecordRepo.GetAsync(x => x.ID == templateId && x.Status != Status.Deleted);
                if (template == null)
                    return JsonResult(new { success = false, mess = "未找到该模版" });
                else
                    return JsonResult(new { success = true, data = template.ToSpec() });
            }
        }
        /// <summary>
        /// 商户识别模版管理列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.OCRTemplateList)]
        public async Task<ActionResult> OCRTemplateList(long? id, long shopId = 0)
        {
            if (id.HasValue)
            {
                var mall = await mallRepo.GetAsync(x => x.ID == id.Value && x.Status == Status.Normal);
                if (mall != null)
                {
                    ViewBag.Mall = mall;
                }
            }
            ViewBag.ShopID = shopId;
            return View();
        }
        /// <summary>
        /// 商户识别模版管理列表
        /// </summary> 
        /// <returns></returns>
        [CheckPermission(PermissionList.OCRTemplateList)]
        public async Task<ActionResult> OCRTemplateListView(long mallId, long? shopId, string shopName, int missConfigItem, int templateStatus, int shopBonusType, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var shopIds = new List<long>();
            if (shopBonusType > 0)
            {
                var shopRuleList = await _RVShopRuleConfigRepo.GetListAsync(x => x.MallID == mallId && x.ShopBonusType == (ShopBonusType)shopBonusType && x.Status != Status.Deleted);
                shopIds = shopRuleList.Select(x => x.ShopID).ToList();
            }
            else
                shopIds = null;
            var list = await _OCRShopTemplateRepo.GetList(mallId, shopId, shopName, missConfigItem, templateStatus, shopIds, pageIndex, pageSize);
            ViewBag.OCRShopTemplateList = await GetOCRShopTempLateView(mallId, list);
            long count = await _OCRShopTemplateRepo.GetCount(mallId, shopId, shopName, missConfigItem, templateStatus, shopIds);
            ViewBag.pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            var OcrMallLock = await _OcrShopAutomationLockRepo.GetAsync(x => x.MallID == mallId && x.ShopID == 0 && x.TemplateID == 0);
            if (OcrMallLock == null)
                OcrMallLock = new OcrShopAutomationLock
                {
                    IsLockTemplateLevel = true,
                    IsLockShopAlias = true,
                    IsLockShopAlias2 = true,
                    IsLockInvoiceAlias = true,
                    IsLockTradeAmountPrefix = true,
                    IsLockTradeDatePrefix = true,
                    IsLockTradeTimePrefix = true,
                    IsLockTradeNoPrefix = true,
                };
            ViewBag.OcrMallLock = OcrMallLock;
            ViewBag.MallID = mallId;
            return View();
        }
        private async Task<List<OcrShopTemplateView>> GetOCRShopTempLateView(long mallId, List<OcrShopTemplate> list)
        {
            var OcrShopLockList = await _OcrShopAutomationLockRepo.GetListAsync(x => x.MallID == mallId && x.ShopID != 0 && x.TemplateID != 0);
            var OCRShopTempLateViewList = ModelConverter.ConvertObject<List<OcrShopTemplate>, List<OcrShopTemplateView>>(list);
            foreach (var item in OCRShopTempLateViewList)
            {
                var OcrShopLock = GetOcrShopLock(OcrShopLockList, item.ShopID, item.ID);
                item.IsLockTemplateLevel = OcrShopLock.IsLockTemplateLevel;
                item.IsLockShopAlias = OcrShopLock.IsLockShopAlias;
                item.IsLockShopAlias2 = OcrShopLock.IsLockShopAlias2;
                item.IsLockInvoiceAlias = OcrShopLock.IsLockInvoiceAlias;
                item.IsLockTradeAmountPrefix = OcrShopLock.IsLockTradeAmountPrefix;
                item.IsLockTradeDatePrefix = OcrShopLock.IsLockTradeDatePrefix;
                item.IsLockTradeTimePrefix = OcrShopLock.IsLockTradeTimePrefix;
                item.IsLockTradeNoPrefix = OcrShopLock.IsLockTradeNoPrefix;
            }
            return OCRShopTempLateViewList;
        }
        private OcrShopAutomationLock GetOcrShopLock(List<OcrShopAutomationLock> OcrShopLockList, long shopID, long templateID)
        {
            var OcrShopLock = OcrShopLockList.FirstOrDefault(x => x.ShopID == shopID && x.TemplateID == templateID);
            if (OcrShopLock == null)
                OcrShopLock = new OcrShopAutomationLock();
            return OcrShopLock;
        }
        /// <summary>
        /// 商户识别模版批量导入
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.OCRTemplateBatchUpload)]
        public async Task<JsonResult> UploadOCRTemplate(long mallId)
        {
            var filePath = string.Empty;
            var unFilePath = string.Empty;
            try
            {
                var curTime = DateTime.Now;
                var upLoadFile = Request.Form.Files["Filedata"];
                var strFileName = upLoadFile.FileName;
                filePath = Request.GetServerMapPath(string.Format("~/Temp/{0}{1}{2}", DateTime.Now.ToString("yyyy-MM-dd-HH-mm-"), new Random().Next(99), strFileName));
                upLoadFile.SaveAs(filePath);
                System.Threading.Thread.Sleep(1000);
                unFilePath = Path.GetDirectoryName(filePath) + string.Format("/{0}{1}{2}", DateTime.Now.ToString("yyyy-MM-dd-HH-mm-"), new Random().Next(99), "OCRTemplate");
                //解压zip文件
                if (!Mc.ClientUser.Util.FileUtil.UnZipFile(filePath, unFilePath))
                {
                    return Json(new { IsSuccess = false, err = "没有找到这个压缩文件：" + filePath });
                }

                //判断解压后的文件夹是否存在
                if (!Directory.Exists(unFilePath))
                {
                    return Json(new { IsSuccess = false, err = "没有找到这个压缩包解压后的文件：" + unFilePath });
                }

                var excelFile = Directory.GetFiles(unFilePath).FirstOrDefault(x => x.ToLower().EndsWith(".xlsx") || x.ToLower().EndsWith(".xls") || x.ToLower().EndsWith("csv"));
                if (!System.IO.File.Exists(excelFile))
                {
                    CleanUploadFileAndFolder(filePath, unFilePath);
                    return Json(new { IsSuccess = false, err = "没有找到Excel文件" });
                }

                var dt = Mc.Web.Util.ExcelHelper.ExcelToDataTable(excelFile, "商户识别模版", true);

                if (dt == null || dt.Rows.Count < 1)
                {
                    CleanUploadFileAndFolder(filePath, unFilePath);
                    return Json(new { IsSuccess = false, err = "Excel数据格式不正确，请参考模板" });
                }
                var mallInfo = await mallRepo.GetAsync(t => t.ID == mallId && t.Status == Status.Normal);
                if (mallInfo == null)
                {
                    return Json(new { IsSuccess = false, err = "商场不存在或商场为非正常状态" });
                }
                // 获取本商场的商户列表
                var shopList = await shopRepo.GetListAsync(t => t.MallID == mallId && t.Status == Status.Normal);
                // 获取本商场的模板列表
                var allOcrShopTemplateList = await _OCRShopTemplateRepo.GetListAsync(t => t.MallID == mallId);
                var ocrShopTemplateList = allOcrShopTemplateList.Where(t => t.Status != Status.Deleted).ToList();

                var specList = new List<OcrShopTemplateEntrySpec>();
                foreach (DataRow dr in dt.Rows)
                {
                    var spec = ConvertToOcrShopTemplateEntrySpec(ocrShopTemplateList, dr);
                    spec.IsImported = true;
                    specList.Add(spec);
                }

                var errorResult = new StringBuilder();
                var addItems = new List<OcrShopTemplate>();
                var deleteIds = new List<long>();
                var updateItems = new List<(OcrShopTemplate NewItem, OcrShopTemplate OldItem)>();
                var validator = new OcrShopTemplateEntryValidator();
                var rowCounter = 1L;
                var errorNum = 0L;
                foreach (var spec in specList)
                {
                    // 超过20条验证异常信息，则提前中断验证
                    if (errorNum >= 20)
                    {
                        break;
                    }

                    rowCounter++;
                    if (spec.MallID != mallId)
                    {
                        errorResult.Append($"第 {rowCounter} 行错误,只能上传本商场数据;");
                        errorNum++;
                        continue;
                    }

                    var shopInfo = shopList.FirstOrDefault(t => t.ID == spec.ShopID);
                    if (shopInfo == null)
                    {
                        errorResult.Append($"第 {rowCounter} 行错误,未找到商户;");
                        errorNum++;
                        continue;
                    }

                    var validatorResult = await validator.ValidateAsync(spec);
                    if (!validatorResult.IsValid)
                    {
                        var errorMessages = validatorResult.Errors.Select(x => $"{x.PropertyName}:{x.ErrorMessage}");
                        errorResult.Append($"第 {rowCounter} 行错误,{string.Join(",", errorMessages)}");
                        errorNum++;
                        continue;
                    }

                    var entity = spec.ToEntity();

                    entity.EditType = EditType.Import;
                    entity.Version = $"NO{DateTime.Now:yyyyMMddHHmmss}{new Random().Next(1000, 9999)}";
                    entity.UpdatorID = Identity.CMSUser.ID;
                    entity.Updator = Identity.CMSUser.Name;
                    entity.UpdateTime = curTime;
                    entity.CreatorID = Identity.CMSUser.ID;
                    entity.Creator = Identity.CMSUser.Name;
                    entity.CreateTime = curTime;

                    var ocrShopTemplate = allOcrShopTemplateList.FirstOrDefault(t => t.MallID == spec.MallID && t.ShopID == spec.ShopID && t.TemplateCode == spec.TemplateCode);
                    if (ocrShopTemplate?.ID > 0)
                    {
                        if (spec.Status == Status.Deleted)
                        {
                            deleteIds.Add(ocrShopTemplate.ID);
                        }
                        else
                        {
                            entity.ID = ocrShopTemplate.ID;
                            updateItems.Add((entity, ocrShopTemplate));
                        }
                    }
                    else
                    {
                        entity.ShopName = shopInfo.Name;
                        entity.MallName = mallInfo.Name;
                        addItems.Add(entity);
                    }
                }

                // 优先清理上传的临时文件和临时目录
                CleanUploadFileAndFolder(filePath, unFilePath);
                // 有错误则不上传
                if (errorResult?.Length > 0)
                {
                    return Json(new { IsSuccess = false, err = $"{errorResult}。请修改数据后重新上传！" });
                }

                if (addItems?.Count > 0)
                {
                    await _OCRShopTemplateRepo.InsertBatchAsync(addItems);
                }

                if (updateItems?.Count > 0)
                {
                    foreach (var (newItem, oldItem) in updateItems)
                    {
                        // 创建历史版本记录
                        await CreateOCRShopTemplateRecord(oldItem, EditType.Import, Identity.CMSUser.ID, Identity.CMSUser.Name);
                        await _OCRShopTemplateRepo.FindOneAndUpdateAsync(t => t.ID == newItem.ID, newItem);
                    }
                }
                if (deleteIds?.Count > 0)
                {
                    foreach (var templateId in deleteIds)
                    {
                        //await _OCRShopTemplateRepo.FindOneAndUpdateAsync(x => x.ID == templateId, OCRShopTemplateRepo.Update
                        //        .Set(x => x.Status, Status.Deleted)
                        //       .Set(x => x.UpdatorID, Identity.CMSUser.ID)
                        //       .Set(x => x.Updator, Identity.CMSUser.Name)
                        //       .Set(x => x.UpdateTime, DateTime.Now));
                        await _OCRShopTemplateRepo.DeleteOneAsync(x => x.ID == templateId);
                        await _OCRShopTemplateRecordRepo.DeleteManyAsync(x => x.TemplateID == templateId);
                    }
                }

                return Json(new { IsSuccess = true, err = "" });
            }
            catch (Exception e)
            {
                CleanUploadFileAndFolder(filePath, unFilePath);
                return Json(new { IsSuccess = false, err = e.Message });
            }
        }

        /// <summary>
        /// 将Excel行数据转为Spec对象
        /// </summary>
        /// <param name="ocrShopTemplateEntrySpec"></param>
        /// <param name="dr"></param>
        /// <returns></returns>
        private static OcrShopTemplateEntrySpec ConvertToOcrShopTemplateEntrySpec(IEnumerable<OcrShopTemplate> ocrShopTemplateList, DataRow dr)
        {
            var mallID = dr.GetInt64("market_code");
            var shopID = dr.GetInt64("out_merchant_code");
            var templateCode = dr.GetString("template_code");
            var ocrShopTemplate = ocrShopTemplateList.FirstOrDefault(t => t.MallID == mallID && t.ShopID == shopID && t.TemplateCode == templateCode);
            var spec = new OcrShopTemplateEntrySpec();
            if (ocrShopTemplate?.ID > 0)
            {
                spec = ocrShopTemplate.ToSpec();
            }
            spec.MallID = mallID;
            spec.ShopID = shopID;
            spec.TemplateCode = templateCode;
            spec.TemplateIndependent = dr.GetInt32("independent_template");
            spec.MallAlias = dr.GetString("market_alias");
            spec.ShopAlias = dr.GetString("out_merchant_alias");
            spec.ShopAlias2 = dr.GetString("out_merchant_alias2");
            spec.TemplateDivide = dr.GetString("template_divide");
            spec.InvoiceAlias = dr.GetString("invoice_alias");
            spec.TradeNoOut = dr.GetInt32("trade_no_out");
            spec.TradeNoPrefix = dr.GetString("trade_no_prefix");
            spec.TradeNoType = dr.GetInt32("trade_no_type");
            spec.TradeNoAdvcomp = dr.GetString("trade_no_advcomp");
            spec.TradeNoStart = dr.GetInt32("trade_no_start");
            spec.TradeNoBaseLen = dr.GetInt32("trade_no_base_len");
            spec.TradeNoMinLen = dr.GetInt32("trade_no_min_len");
            spec.TradeAmountPrefix = dr.GetString("trade_amount_prefix");
            spec.TradeAmountMax = dr.GetDecimal("trade_amount_max");
            spec.TradeAmountMin = dr.GetDecimal("trade_amount_min");
            spec.TradeAmountNumType = dr.GetInt32("trade_amount_num_type");
            spec.TradeDatePrefix = dr.GetString("trade_date_prefix");
            spec.TradeTimePrefix = dr.GetString("trade_time_prefix");
            spec.TradeDateTpl = dr.GetString("trade_date_tpl");
            spec.TradeTimeTpl = dr.GetString("trade_time_tpl");
            spec.TradeDateReverse = dr.GetInt32("trade_date_reverse");
            spec.TradeTimeReverse = dr.GetInt32("trade_time_reverse");
            spec.TradeTimeZero = dr.GetInt32("trade_time_zero");
            spec.TradeTimeZeroDefault = dr.GetString("trade_time_zero_default");
            spec.RiskAlias = dr.GetString("risk_alias");
            spec.InvalidAlias = dr.GetString("invalid_alias");
            spec.StatusText = dr.GetString("status_text");
            spec.Status = dr.GetStatus("status_text");
            return spec;
        }

        /// <summary>
        /// 删除上传的临时文件和临时目录
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="unFilePath"></param>
        private void CleanUploadFileAndFolder(string filePath, string unFilePath)
        {
            if (!string.IsNullOrEmpty(filePath) && System.IO.File.Exists(filePath))
            {
                //删除文件
                System.IO.File.Delete(filePath);
            }

            if (!string.IsNullOrEmpty(unFilePath) && System.IO.Directory.Exists(unFilePath))
            {
                //清空文件夹
                Mc.ClientUser.Util.FileUtil.DeleteDir(unFilePath);
                //删除文件夹
                System.IO.Directory.Delete(unFilePath);
            }
        }
        #region 导出商户识别模版_old
        ///// <summary>
        ///// 导出商户识别模版
        ///// </summary>
        ///// <param name="mallid"></param>
        ///// <param name="exportCount"></param>
        ///// <returns></returns>
        //[CheckPermission(PermissionList.ExportExcelList, 2)]
        //[CheckPermission(PermissionList.OCRTemplateExport)]
        //public async Task<JsonResult> ExportOCRShopTemplateList(long mallId, long? shopId, string shopName, DateTime? exportTime, int exportCount = 200000)
        //{
        //    long count = 0;

        //    count = await _OCRShopTemplateRepo.GetCount(mallId, shopId, shopName);
        //    if (count == 0)
        //    {
        //        return JsonResult(new { success = false, mess = "没有可以导出的数据" });
        //    }

        //    var vm = Json(new
        //    {
        //        MallID = mallId,
        //        ShopID = shopId.HasValue ? shopId.Value : 0,
        //        ShopName = shopName,
        //    });

        //    var exportExcel = new ExportExcel();
        //    exportExcel.UID = Identity.CMSUser.ID;
        //    exportExcel.MallID = mallId;
        //    exportExcel.ExportExcelType = ExportExcelType.OCRTemplate;
        //    exportExcel.FilterExp = vm.ToString();
        //    exportExcel.ExportExcelStatus = ExportExcelStatus.ExportIn;
        //    exportExcel.ExportInTime = DateTime.Now;
        //    await exportExcelRepo.InsertAsync(exportExcel);


        //    try
        //    {
        //        var pagesize = 2000;
        //        var pagecount = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count) / pagesize));
        //        var filedt = new DataTable();
        //        List<OcrShopTemplate> list;

        //        list = await _OCRShopTemplateRepo.GetExportList(mallId, shopId, shopName, exportTime, pagesize, null);
        //        if (list != null && list.Count > 0)
        //        {
        //            //导出Excel文件
        //            var title = "商户识别模版列表";
        //            var dt = DateTime.Now;
        //            var filePath = Server.MapPath("~/Temp/OCRShopTemplate/" + title + dt.ToString("yyyyMMddHHmmss") + "/");

        //            if (list.Count < pagesize)
        //            {
        //                var fileName = dt.ToString("yyyyMMddHHmmss") + "-[1].xlsx";
        //                Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(DownExcelBLL.GetOCRShopTemplateDataTable(list), filePath, fileName);
        //            }
        //            else
        //            {
        //                var firstdt = DownExcelBLL.GetOCRShopTemplateDataTable(list);
        //                filedt.Merge(firstdt);
        //                var tempid = list[list.Count - 1].ID;
        //                int fileindex = 1;
        //                for (int i = 1; i < pagecount; i++)
        //                {
        //                    List<OcrShopTemplate> _list;
        //                    _list = await _OCRShopTemplateRepo.GetExportList(mallId, shopId, shopName, exportTime, pagesize, tempid);
        //                    if (_list != null && _list.Count() > 0)
        //                    {
        //                        tempid = _list[_list.Count() - 1].ID;

        //                        var tempdt = DownExcelBLL.GetOCRShopTemplateDataTable(_list);
        //                        filedt.Merge(tempdt);

        //                        if (filedt.Rows.Count == exportCount)
        //                        {
        //                            string _fileName = dt.ToString("yyyyMMddHHmmss") + "-[" + fileindex + "].xlsx";
        //                            Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(filedt, filePath, _fileName);
        //                            fileindex++;
        //                            filedt.Clear();
        //                        }
        //                    }
        //                    else
        //                    {
        //                        break;
        //                    }
        //                }
        //                if (filedt.Rows.Count > 0)
        //                {
        //                    string _fileName = dt.ToString("yyyyMMddHHmmss") + "-[" + fileindex + "].xlsx";
        //                    Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(filedt, filePath, _fileName);
        //                    filedt.Clear();
        //                }
        //            }
        //            if (System.IO.Directory.Exists(filePath) && System.IO.Directory.GetFiles(filePath, "*.xlsx").Length > 0)
        //            {
        //                string errStr = "";
        //                bool issure = Mc.Web.Util.Zip.ZipFile(filePath, Server.MapPath("~/Temp/OCRShopTemplate/") + title + dt.ToString("yyyyMMddHHmmss"), out errStr, title + dt.ToString("yyyyMMddHHmmss"));
        //                if (!issure)
        //                {
        //                    var itemDesc = "压缩文件出错";
        //                    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportExcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));
        //                    return JsonResult(new { success = false, mess = "导出失败，请重试" });
        //                }
        //                //删除临时导出目录
        //                if (System.IO.Directory.Exists(filePath)) //如果存在这个文件夹删除之 
        //                {
        //                    System.IO.Directory.Delete(filePath, true); //删除已空文件夹                 
        //                }

        //                var path = Server.MapPath("~/Temp/OCRShopTemplate/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip");
        //                var dpath = "OCRShopTemplate/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip";
        //                var isFlag = Mallcoo.Web.Upload.Lib.UpCompressBag.UploadCompressFiles(endpoint: WebConfig.SiteDomain_OSS, buketName: WebConfig.UploadFile_OSS, key: dpath, filePath: path);
        //                if (System.IO.File.Exists(path))
        //                {
        //                    System.IO.File.Delete(path);
        //                }
        //                if (isFlag)
        //                {
        //                    var downloadurl = WebConfig.DownloadUrl_OSS + dpath;
        //                    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportExcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.ExportSuccess).Set(x => x.DownloadUrl, downloadurl));
        //                    return JsonResult(new { success = true, mess = "请等待一段时间后去下载中心下载" });
        //                }
        //                else
        //                {
        //                    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportExcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, "文件上传OSS失败"));
        //                    return JsonResult(new { success = false, mess = "导出失败，请重试" });
        //                }

        //            }
        //            else
        //            {
        //                var itemDesc = "生成失败，异常原因：【服务器异常】";
        //                await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportExcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));
        //                return JsonResult(new { success = false, mess = "导出失败，请重试" });
        //            }
        //        }
        //        else
        //        {
        //            return JsonResult(new { success = false, mess = "导出失败，请重试" });
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportExcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, ex.ToString()));
        //        return JsonResult(new { success = false, mess = "导出失败，请重试" });
        //    }
        //}
        #endregion
        /// <summary>
        /// 导出商户识别模版
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="exportCount"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ExportExcelList, 2)]
        [CheckPermission(PermissionList.OCRTemplateExport)]
        public async Task<JsonResult> ExportOCRShopTemplateList(long mallId, long? shopId, string shopName, DateTime? exportTime, int missConfigItem, int templateStatus, int shopBonusType, int exportCount = 200000)
        {
            var shopIds = new List<long>();
            if (shopBonusType > 0)
            {
                var shopRuleList = await _RVShopRuleConfigRepo.GetListAsync(x => x.MallID == mallId && x.ShopBonusType == (ShopBonusType)shopBonusType && x.Status != Status.Deleted);
                shopIds = shopRuleList.Select(x => x.ShopID).ToList();
            }
            else
                shopIds = null;
            long count = 0;

            count = await _OCRShopTemplateRepo.GetExportCount(mallId, shopId, shopName, exportTime, missConfigItem, templateStatus, shopIds);
            //if (count == 0)
            //{
            //    return JsonResult(new { success = false, mess = "没有可以导出的数据" });
            //}
            var exportExcel = new ExportExcel();
            try
            {
                var list = await _OCRShopTemplateRepo.GetExportList(mallId, shopId, shopName, exportTime, missConfigItem, templateStatus, shopIds, int.MaxValue, null);
                var recordList = await _OCRShopTemplateRecordRepo.GetList(mallId, shopId, shopName, exportTime);
                var newList = GetExportOcrShopTemplateList(recordList, list);
                if (newList.Count() == 0)
                {
                    return JsonResult(new { success = false, mess = "没有可以导出的数据" });
                }
                var vm = Json(new
                {
                    MallID = mallId,
                    ShopID = shopId.HasValue ? shopId.Value : 0,
                    ShopName = shopName,
                    MissConfigItem = missConfigItem,
                    TemplateStatus = templateStatus,
                    ShopBonusType = shopBonusType,
                    ExportTime = exportTime
                });
                exportExcel.UID = Identity.CMSUser.ID;
                exportExcel.MallID = mallId;
                exportExcel.ExportExcelType = ExportExcelType.OCRTemplate;
                exportExcel.FilterExp = vm.ToString();
                exportExcel.ExportExcelStatus = ExportExcelStatus.ExportIn;
                exportExcel.ExportInTime = DateTime.Now;
                await exportExcelRepo.InsertAsync(exportExcel);

                if (newList != null && newList.Count > 0)
                {
                    //导出Excel文件
                    var title = "商户识别模版列表";
                    var dt = DateTime.Now;
                    var filePath = Request.GetServerMapPath("~/Temp/OCRShopTemplate/" + title + dt.ToString("yyyyMMddHHmmss") + "/");
                    var fileName = dt.ToString("yyyyMMddHHmmss") + "-[1].xlsx";
                    Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(DownExcelBLL.GetOCRShopTemplateDataTable(newList), filePath, fileName);
                    if (System.IO.Directory.Exists(filePath) && System.IO.Directory.GetFiles(filePath, "*.xlsx").Length > 0)
                    {
                        string errStr = "";
                        bool issure = Mc.Web.Util.Zip.ZipFile(filePath, Request.GetServerMapPath("~/Temp/OCRShopTemplate/") + title + dt.ToString("yyyyMMddHHmmss"), out errStr, title + dt.ToString("yyyyMMddHHmmss"));
                        if (!issure)
                        {
                            var itemDesc = "压缩文件出错";
                            await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportExcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));
                            return JsonResult(new { success = false, mess = "导出失败，请重试" });
                        }
                        //删除临时导出目录
                        if (System.IO.Directory.Exists(filePath)) //如果存在这个文件夹删除之 
                        {
                            System.IO.Directory.Delete(filePath, true); //删除已空文件夹                 
                        }

                        var path = Request.GetServerMapPath("~/Temp/OCRShopTemplate/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip");
                        //var dpath = "OCRShopTemplate/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip";
                        //var isFlag = Mallcoo.Web.Upload.Lib.UpCompressBag.UploadCompressFiles(endpoint: WebConfig.SiteDomain_OSS, buketName: WebConfig.UploadFile_OSS, key: dpath, filePath: path);
                        var ossFileName = title + dt.ToString("yyyyMMddHHmmss") + ".zip";
                        var uploadUrl = WebConfig.Site_Upload;
                        //var ossUrl = WebConfig.Site_Oss;
                        var uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(uploadUrl, "OCRShopTemplate", path);
                        if (System.IO.File.Exists(path))
                        {
                            System.IO.File.Delete(path);
                        }
                        if (string.IsNullOrEmpty(uploadResult.Item1))
                        {
                            //修改下载地址以及状态
                            await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportExcel.ID, t => t
                            .Set(x => x.ExportExcelStatus, ExportExcelStatus.ExportSuccess)
                            .Set(x => x.DownloadUrl, uploadResult.Item2 + "?alias=" + HttpUtility.UrlEncode(ossFileName)));
                            return JsonResult(new { success = true, mess = "请等待一段时间后去下载中心下载" });
                        }
                        else
                        {
                            //修改下载地址以及状态
                            await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportExcel.ID, t => t
                            .Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure)
                            .Set(x => x.Desc, "文件上传OSS失败"));
                            return JsonResult(new { success = false, mess = "导出失败，请重试" });
                        }
                        //if (isFlag)
                        //{
                        //    var downloadurl = WebConfig.DownloadUrl_OSS + dpath;
                        //    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportExcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.ExportSuccess).Set(x => x.DownloadUrl, downloadurl));
                        //    return JsonResult(new { success = true, mess = "请等待一段时间后去下载中心下载" });
                        //}
                        //else
                        //{
                        //    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportExcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, "文件上传OSS失败"));
                        //    return JsonResult(new { success = false, mess = "导出失败，请重试" });
                        //}

                    }
                    else
                    {
                        var itemDesc = "生成失败，异常原因：【服务器异常】";
                        await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportExcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));
                        return JsonResult(new { success = false, mess = "导出失败，请重试" });
                    }
                }
                else
                {
                    return JsonResult(new { success = false, mess = "导出失败，请重试" });
                }
            }
            catch (Exception ex)
            {
                await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportExcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, ex.ToString()));
                return JsonResult(new { success = false, mess = "导出失败，请重试" });
            }
        }

        /// <summary>
        /// 导出自动化运维商户识别符
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="exportCount"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ExportExcelList, 2)]
        [CheckPermission(PermissionList.OCRTemplateExport)]
        public async Task<JsonResult> ExportOcrTemplateShopAlias(long mallId, long? shopId, string shopName, DateTime? exportTime, int exportCount = 200000)
        {
            long count = 0;

            count = await _OcrShopAutomationAliasTempRepo.GetExportCount(mallId, shopId, shopName, exportTime);
            if (count == 0)
            {
                return JsonResult(new { success = false, mess = "没有可以导出的数据" });
            }
            var exportExcel = new ExportExcel();
            try
            {
                var list = await _OcrShopAutomationAliasTempRepo.GetExportList(mallId, shopId, shopName, exportTime, int.MaxValue, null);
                var vm = Json(new
                {
                    MallID = mallId,
                    ShopID = shopId.HasValue ? shopId.Value : 0,
                    ShopName = shopName,
                    ExportTime = exportTime
                });
                exportExcel.UID = Identity.CMSUser.ID;
                exportExcel.MallID = mallId;
                exportExcel.ExportExcelType = ExportExcelType.OCRTemplate;
                exportExcel.FilterExp = vm.ToString();
                exportExcel.ExportExcelStatus = ExportExcelStatus.ExportIn;
                exportExcel.ExportInTime = DateTime.Now;
                await exportExcelRepo.InsertAsync(exportExcel);

                if (list != null && list.Count > 0)
                {
                    //导出Excel文件
                    var title = "自动化运维商户识别符";
                    var dt = DateTime.Now;
                    var filePath = Request.GetServerMapPath("~/Temp/ShopAutomationAlias/" + title + dt.ToString("yyyyMMddHHmmss") + "/");
                    var fileName = dt.ToString("yyyyMMddHHmmss") + "-[1].xlsx";
                    Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(DownExcelBLL.GetOCRShopAutomationAliasTable(list), filePath, fileName);
                    if (System.IO.Directory.Exists(filePath) && System.IO.Directory.GetFiles(filePath, "*.xlsx").Length > 0)
                    {
                        string errStr = "";
                        bool issure = Mc.Web.Util.Zip.ZipFile(filePath, Request.GetServerMapPath("~/Temp/ShopAutomationAlias/") + title + dt.ToString("yyyyMMddHHmmss"), out errStr, title + dt.ToString("yyyyMMddHHmmss"));
                        if (!issure)
                        {
                            var itemDesc = "压缩文件出错";
                            await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportExcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));
                            return JsonResult(new { success = false, mess = "导出失败，请重试" });
                        }
                        //删除临时导出目录
                        if (System.IO.Directory.Exists(filePath)) //如果存在这个文件夹删除之 
                        {
                            System.IO.Directory.Delete(filePath, true); //删除已空文件夹                 
                        }

                        var path = Request.GetServerMapPath("~/Temp/ShopAutomationAlias/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip");
                        //var dpath = "ShopAutomationAlias/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip";
                        //var isFlag = Mallcoo.Web.Upload.Lib.UpCompressBag.UploadCompressFiles(endpoint: WebConfig.SiteDomain_OSS, buketName: WebConfig.UploadFile_OSS, key: dpath, filePath: path);
                        var ossFileName = title + dt.ToString("yyyyMMddHHmmss") + ".zip";
                        var uploadUrl = WebConfig.Site_Upload;
                        //var ossUrl = WebConfig.Site_Oss;
                        var uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(uploadUrl, "ShopAutomationAlias", path);
                        if (System.IO.File.Exists(path))
                        {
                            System.IO.File.Delete(path);
                        }
                        if (string.IsNullOrEmpty(uploadResult.Item1))
                        {
                            //修改下载地址以及状态
                            await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportExcel.ID, t => t
                            .Set(x => x.ExportExcelStatus, ExportExcelStatus.ExportSuccess)
                            .Set(x => x.DownloadUrl, uploadResult.Item2 + "?alias=" + HttpUtility.UrlEncode(ossFileName)));
                            return JsonResult(new { success = true, mess = "请等待一段时间后去下载中心下载" });
                        }
                        else
                        {
                            //修改下载地址以及状态
                            await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportExcel.ID, t => t
                            .Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure)
                            .Set(x => x.Desc, "文件上传OSS失败"));
                            return JsonResult(new { success = false, mess = "导出失败，请重试" });
                        }
                        //if (System.IO.File.Exists(path))
                        //{
                        //    System.IO.File.Delete(path);
                        //}
                        //if (isFlag)
                        //{
                        //    var downloadurl = WebConfig.DownloadUrl_OSS + dpath;
                        //    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportExcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.ExportSuccess).Set(x => x.DownloadUrl, downloadurl));
                        //    return JsonResult(new { success = true, mess = "请等待一段时间后去下载中心下载" });
                        //}
                        //else
                        //{
                        //    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportExcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, "文件上传OSS失败"));
                        //    return JsonResult(new { success = false, mess = "导出失败，请重试" });
                        //}

                    }
                    else
                    {
                        var itemDesc = "生成失败，异常原因：【服务器异常】";
                        await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportExcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));
                        return JsonResult(new { success = false, mess = "导出失败，请重试" });
                    }
                }
                else
                {
                    return JsonResult(new { success = false, mess = "导出失败，请重试" });
                }
            }
            catch (Exception ex)
            {
                await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportExcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, ex.ToString()));
                return JsonResult(new { success = false, mess = "导出失败，请重试" });
            }
        }
        /// <summary>
        /// 导出自动化运维中间数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopId"></param>
        /// <param name="shopName"></param>
        /// <param name="exportTime"></param>
        /// <param name="exportType"></param>
        /// <param name="exportCount"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ExportExcelList, 2)]
        [CheckPermission(PermissionList.OCRTemplateExport)]
        public async Task<JsonResult> ExportOcrTemplateAutoMation(long mallId, long? shopId, string shopName, DateTime? exportTime, int exportType, int exportCount = 200000)
        {
            var exportExcelID = 0L;
            try
            {
                switch (exportType)
                {
                    case 1:
                        var dataResultCount = await _OcrShopAutomationAliasTempRepo.GetExportCount(mallId, shopId, shopName, exportTime);
                        var dataStatisticsCount = await _OcrShopAliasStatisticsRepo.GetExportCount(mallId, shopId, shopName, exportTime);
                        if (dataResultCount == 0 && dataStatisticsCount == 0)
                            return JsonResult(new { success = false, mess = "没有可以导出的数据" });
                        exportExcelID = await InsertExportExcel(mallId, shopId, shopName, exportTime);
                        var dataResult = await _OcrShopAutomationAliasTempRepo.GetExportList(mallId, shopId, shopName, exportTime, int.MaxValue, null);
                        var dataStatistics = await _OcrShopAliasStatisticsRepo.GetExportList(mallId, shopId, shopName, exportTime, int.MaxValue, null);
                        return await ExportOcrTemplateAutoMationFile(dataResult, dataStatistics, exportType, exportExcelID);
                    case 2:
                        var amountResultCount = await _OcrShopAutomationAmountResultRepo.GetExportCount(mallId, shopId, shopName, exportTime);
                        var amountStatisticsCount = await _OcrShopAmountStatisticsRepo.GetExportCount(mallId, shopId, shopName, exportTime);
                        if (amountResultCount == 0 && amountStatisticsCount == 0)
                            return JsonResult(new { success = false, mess = "没有可以导出的数据" });
                        exportExcelID = await InsertExportExcel(mallId, shopId, shopName, exportTime);
                        var amountResult = await _OcrShopAutomationAmountResultRepo.GetExportList(mallId, shopId, shopName, exportTime, int.MaxValue, null);
                        var amountStatistics = await _OcrShopAmountStatisticsRepo.GetExportList(mallId, shopId, shopName, exportTime, int.MaxValue, null);
                        return await ExportOcrTemplateAutoMationFile(amountResult, amountStatistics, exportType, exportExcelID);
                    case 3:
                        var dateResultCount = await _OcrShopAutomationDateResultRepo.GetExportCount(mallId, shopId, shopName, exportTime);
                        var dateStatisticsCount = await _OcrShopAutomationDateStatisticsRepo.GetExportCount(mallId, shopId, shopName, exportTime);
                        if (dateResultCount == 0 && dateStatisticsCount == 0)
                            return JsonResult(new { success = false, mess = "没有可以导出的数据" });
                        exportExcelID = await InsertExportExcel(mallId, shopId, shopName, exportTime);
                        var dateResult = await _OcrShopAutomationDateResultRepo.GetExportList(mallId, shopId, shopName, exportTime, int.MaxValue, null);
                        var dateStatistics = await _OcrShopAutomationDateStatisticsRepo.GetExportList(mallId, shopId, shopName, exportTime, int.MaxValue, null);
                        return await ExportOcrTemplateAutoMationFile(dateResult, dateStatistics, exportType, exportExcelID);
                    case 4:
                        var timeResultCount = await _OcrShopAutomationTimeResultRepo.GetExportCount(mallId, shopId, shopName, exportTime);
                        var timeStatisticsCount = await _OcrShopAutomationTimeStatisticsRepo.GetExportCount(mallId, shopId, shopName, exportTime);
                        if (timeResultCount == 0 && timeStatisticsCount == 0)
                            return JsonResult(new { success = false, mess = "没有可以导出的数据" });
                        exportExcelID = await InsertExportExcel(mallId, shopId, shopName, exportTime);
                        var timeResult = await _OcrShopAutomationTimeResultRepo.GetExportList(mallId, shopId, shopName, exportTime, int.MaxValue, null);
                        var timeStatistics = await _OcrShopAutomationTimeStatisticsRepo.GetExportList(mallId, shopId, shopName, exportTime, int.MaxValue, null);
                        return await ExportOcrTemplateAutoMationFile(timeResult, timeStatistics, exportType, exportExcelID);
                    case 5:
                        var tradeNoResultCount = await _OcrShopAutomationTradeNoResultRepo.GetExportCount(mallId, shopId, shopName, exportTime);
                        var tradeNoStatisticsCount = await _OcrShopAutomationTradeNoStatisticsRepo.GetExportCount(mallId, shopId, shopName, exportTime);
                        if (tradeNoResultCount == 0 && tradeNoStatisticsCount == 0)
                            return JsonResult(new { success = false, mess = "没有可以导出的数据" });
                        exportExcelID = await InsertExportExcel(mallId, shopId, shopName, exportTime);
                        var tradeNoResult = await _OcrShopAutomationTradeNoResultRepo.GetExportList(mallId, shopId, shopName, exportTime, int.MaxValue, null);
                        var tradeNoStatistics = await _OcrShopAutomationTradeNoStatisticsRepo.GetExportList(mallId, shopId, shopName, exportTime, int.MaxValue, null);
                        return await ExportOcrTemplateAutoMationFile(tradeNoResult, tradeNoStatistics, exportType, exportExcelID);
                }
                return JsonResult(new { success = false, mess = "没有可以导出的数据" });
            }
            catch (Exception ex)
            {
                if (exportExcelID != 0)
                    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportExcelID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, ex.ToString()));
                return JsonResult(new { success = false, mess = "导出失败，请重试" });
            }
        }
        private async Task<JsonResult> ExportOcrTemplateAutoMationFile<T1, T2>(List<T1> list1, List<T2> list2, int exportType, long exportExcelID)
            where T1 : class where T2 : class
        {
            string title = string.Empty;
            Dictionary<string, DataTable> dic_dt = new Dictionary<string, DataTable>();
            switch (exportType)
            {
                case 1:
                    title = "自动化运维商户数据";
                    var tablelist1 = new List<OcrShopAutomationAliasTemp>();
                    var tablelist2 = new List<OcrShopAliasStatistics>();
                    foreach (var item in list1)
                    {
                        object temp = item;
                        tablelist1.Add((OcrShopAutomationAliasTemp)temp);
                    }
                    foreach (var item in list2)
                    {
                        object temp = item;
                        tablelist2.Add((OcrShopAliasStatistics)temp);
                    }
                    var table1 = DownExcelBLL.GetOCRShopAutomationAliasTable(tablelist1);
                    var table2 = DownExcelBLL.GetOcrShopAliasStatisticsTable(tablelist2);
                    dic_dt.Add("商户结果集", table1);
                    dic_dt.Add("商户中间数据集", table2);
                    break;
                case 2:
                    title = "自动化运维商户数据";
                    var amountList1 = new List<OcrShopAutomationAmountResult>();
                    var amountList2 = new List<OcrShopAmountStatistics>();
                    foreach (var item in list1)
                    {
                        object temp = item;
                        amountList1.Add((OcrShopAutomationAmountResult)temp);
                    }
                    foreach (var item in list2)
                    {
                        object temp = item;
                        amountList2.Add((OcrShopAmountStatistics)temp);
                    }
                    var tempAmountList = ModelConverter.ConvertObject<List<OcrShopAmountStatistics>, List<ExportOcrShopAutomationStatistics>>(amountList2);
                    var amountTable1 = DownExcelBLL.GetOCRShopAmountResultTable(amountList1);
                    var amountTable2 = DownExcelBLL.GetOcrAutomationStatisticsTable(tempAmountList);
                    dic_dt.Add("金额结果集", amountTable1);
                    dic_dt.Add("金额中间数据集", amountTable2);
                    break;
                case 3:
                    title = "自动化运维商户数据";
                    var dateList1 = new List<OcrShopAutomationDateResult>();
                    var dateList2 = new List<OcrShopAutomationDateStatistics>();
                    foreach (var item in list1)
                    {
                        object temp = item;
                        dateList1.Add((OcrShopAutomationDateResult)temp);
                    }
                    foreach (var item in list2)
                    {
                        object temp = item;
                        dateList2.Add((OcrShopAutomationDateStatistics)temp);
                    }
                    var tempDateList = ModelConverter.ConvertObject<List<OcrShopAutomationDateStatistics>, List<ExportOcrShopAutomationStatistics>>(dateList2);
                    var dateTable1 = DownExcelBLL.GetOCRShopDateResultTable(dateList1);
                    var dateTable2 = DownExcelBLL.GetOcrAutomationStatisticsTable(tempDateList, exportType);
                    dic_dt.Add("日期结果集", dateTable1);
                    dic_dt.Add("日期中间数据集", dateTable2);
                    break;
                case 4:
                    title = "自动化运维商户数据";
                    var timeList1 = new List<OcrShopAutomationTimeResult>();
                    var timeList2 = new List<OcrShopAutomationTimeStatistics>();
                    foreach (var item in list1)
                    {
                        object temp = item;
                        timeList1.Add((OcrShopAutomationTimeResult)temp);
                    }
                    foreach (var item in list2)
                    {
                        object temp = item;
                        timeList2.Add((OcrShopAutomationTimeStatistics)temp);
                    }
                    var tempTimeList = ModelConverter.ConvertObject<List<OcrShopAutomationTimeStatistics>, List<ExportOcrShopAutomationStatistics>>(timeList2);
                    var timeTable1 = DownExcelBLL.GetOCRShopTimeResultTable(timeList1);
                    var timeTable2 = DownExcelBLL.GetOcrAutomationStatisticsTable(tempTimeList);
                    dic_dt.Add("时间结果集", timeTable1);
                    dic_dt.Add("时间中间数据集", timeTable2);
                    break;
                case 5:
                    title = "自动化运维商户数据";
                    var tradeNoList1 = new List<OcrShopAutomationTradeNoResult>();
                    var tradeNoList2 = new List<OcrShopAutomationTradeNoStatistics>();
                    foreach (var item in list1)
                    {
                        object temp = item;
                        tradeNoList1.Add((OcrShopAutomationTradeNoResult)temp);
                    }
                    foreach (var item in list2)
                    {
                        object temp = item;
                        tradeNoList2.Add((OcrShopAutomationTradeNoStatistics)temp);
                    }
                    var tempTradeNoList = ModelConverter.ConvertObject<List<OcrShopAutomationTradeNoStatistics>, List<ExportOcrShopAutomationStatistics>>(tradeNoList2);
                    var tradeNoTable1 = DownExcelBLL.GetOCRShopTradeNoResultTable(tradeNoList1);
                    var tradeNoTable2 = DownExcelBLL.GetOcrAutomationStatisticsTable(tempTradeNoList);
                    dic_dt.Add("交易流水号结果集", tradeNoTable1);
                    dic_dt.Add("交易流水号中间数据集", tradeNoTable2);
                    break;
            }
            if ((list1 != null && list1.Count > 0) || (list2 != null && list2.Count > 0))
            {
                //导出Excel文件
                var dt = DateTime.Now;
                var filePath = Request.GetServerMapPath("~/Temp/ShopAutomation/" + title + dt.ToString("yyyyMMddHHmmss") + "/");
                var fileName = dt.ToString("yyyyMMddHHmmss") + "-[1].xlsx";
                var tempPath = filePath.TrimEnd('\\') + "\\" + fileName;
                Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(dic_dt, tempPath);
                if (System.IO.Directory.Exists(filePath) && System.IO.Directory.GetFiles(filePath, "*.xlsx").Length > 0)
                {
                    string errStr = "";
                    bool issure = Mc.Web.Util.Zip.ZipFile(filePath, Request.GetServerMapPath("~/Temp/ShopAutomation/") + title + dt.ToString("yyyyMMddHHmmss"), out errStr, title + dt.ToString("yyyyMMddHHmmss"));
                    if (!issure)
                    {
                        var itemDesc = "压缩文件出错";
                        await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportExcelID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));
                        return JsonResult(new { success = false, mess = "导出失败，请重试" });
                    }
                    //删除临时导出目录
                    if (System.IO.Directory.Exists(filePath)) //如果存在这个文件夹删除之 
                    {
                        System.IO.Directory.Delete(filePath, true); //删除已空文件夹                 
                    }

                    var path = Request.GetServerMapPath("~/Temp/ShopAutomation/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip");
                    //var dpath = "ShopAutomation/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip";
                    //var isFlag = Mallcoo.Web.Upload.Lib.UpCompressBag.UploadCompressFiles(endpoint: WebConfig.SiteDomain_OSS, buketName: WebConfig.UploadFile_OSS, key: dpath, filePath: path);
                    var ossFileName = title + dt.ToString("yyyyMMddHHmmss") + ".zip";
                    var uploadUrl = WebConfig.Site_Upload;
                    //var ossUrl = WebConfig.Site_Oss;
                    var uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(uploadUrl, "ShopAutomation", path);
                    if (System.IO.File.Exists(path))
                    {
                        System.IO.File.Delete(path);
                    }
                    if (string.IsNullOrEmpty(uploadResult.Item1))
                    {
                        //修改下载地址以及状态
                        await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportExcelID, t => t
                        .Set(x => x.ExportExcelStatus, ExportExcelStatus.ExportSuccess)
                        .Set(x => x.DownloadUrl, uploadResult.Item2 + "?alias=" + HttpUtility.UrlEncode(ossFileName)));
                        return JsonResult(new { success = true, mess = "请等待一段时间后去下载中心下载" });
                    }
                    else
                    {
                        //修改下载地址以及状态
                        await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportExcelID, t => t
                        .Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure)
                        .Set(x => x.Desc, "文件上传OSS失败"));
                        return JsonResult(new { success = false, mess = "导出失败，请重试" });
                    }
                    //if (System.IO.File.Exists(path))
                    //{
                    //    System.IO.File.Delete(path);
                    //}
                    //if (isFlag)
                    //{
                    //    var downloadurl = WebConfig.DownloadUrl_OSS + dpath;
                    //    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportExcelID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.ExportSuccess).Set(x => x.DownloadUrl, downloadurl));
                    //    return JsonResult(new { success = true, mess = "请等待一段时间后去下载中心下载" });
                    //}
                    //else
                    //{
                    //    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportExcelID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, "文件上传OSS失败"));
                    //    return JsonResult(new { success = false, mess = "导出失败，请重试" });
                    //}

                }
                else
                {
                    var itemDesc = "生成失败，异常原因：【服务器异常】";
                    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportExcelID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));
                    return JsonResult(new { success = false, mess = "导出失败，请重试" });
                }
            }
            else
            {
                return JsonResult(new { success = false, mess = "导出失败，请重试" });
            }
        }
        private async Task<long> InsertExportExcel(long mallId, long? shopId, string shopName, DateTime? exportTime)
        {
            var exportExcel = new ExportExcel();
            var vm = Json(new
            {
                MallID = mallId,
                ShopID = shopId.HasValue ? shopId.Value : 0,
                ShopName = shopName,
                ExportTime = exportTime
            });
            exportExcel.UID = Identity.CMSUser.ID;
            exportExcel.MallID = mallId;
            exportExcel.ExportExcelType = ExportExcelType.OCRDiscernResult;
            exportExcel.FilterExp = vm.ToString();
            exportExcel.ExportExcelStatus = ExportExcelStatus.ExportIn;
            exportExcel.ExportInTime = DateTime.Now;
            await exportExcelRepo.InsertAsync(exportExcel);
            return exportExcel.ID;
        }
        private List<OcrShopTemplateRecord> GetExportOcrShopTemplateList(List<OcrShopTemplateRecord> recordList, List<OcrShopTemplate> list)
        {
            var newList = ModelConverter.ConvertObject<List<OcrShopTemplate>, List<OcrShopTemplateRecord>>(list);
            foreach (var item in newList)
            {
                item.TemplateID = item.ID;
            }
            recordList.AddRange(newList);
            return recordList.GroupBy(x => new { x.MallID, x.ShopID, x.TemplateID }).Select(x => x.OrderByDescending(o => o.UpdateTime).FirstOrDefault()).ToList();
        }
        /// <summary>
        /// 保存
        /// </summary>
        /// <param name="postData"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.OCRTemplateEdit)]
        public async Task<JsonResult> OCRTemplateSave(OcrShopTemplateEntrySpec spec)
        {
            try
            {
                var validator = new OcrShopTemplateEntryValidator();
                var results = await validator.ValidateAsync(spec);

                if (!results.IsValid)
                {
                    var failures = results.Errors.Select(x => new
                    {
                        Name = x.PropertyName,
                        Code = x.ErrorCode,
                        Message = x.ErrorMessage
                    });
                    return JsonResult(new { success = false, mess = "参数错误,参数值不符合规则", errors = failures });
                }

                OcrShopTemplate ocrShopTemplate;
                var shop = await shopRepo.GetAsync(x => x.ID == spec.ShopID && x.Status == Status.Normal);
                if (shop == null)
                    return JsonResult(new { success = false, mess = "参数错误,不存在该商户" });
                if (spec.ID > 0)
                {
                    ocrShopTemplate = await _OCRShopTemplateRepo.GetAsync(x => x.ID == spec.ID);
                    if (ocrShopTemplate == null)
                        return JsonResult(new { success = false, mess = "参数错误,不存在该数据" });
                    var validTemplate = await _OCRShopTemplateRepo.GetAsync(x => x.ID != spec.ID && x.MallID == spec.MallID && x.ShopID == spec.ShopID && x.TemplateCode == spec.TemplateCode && x.Status != Status.Deleted);
                    if (validTemplate != null)
                        return JsonResult(new { success = false, mess = "参数错误,模版编号已存在" });
                    await CreateOCRShopTemplateRecord(ocrShopTemplate, EditType.Edit, Identity.CMSUser.ID, Identity.CMSUser.Name);
                }
                else
                {
                    var validTemplate = await _OCRShopTemplateRepo.GetAsync(x => x.MallID == spec.MallID && x.ShopID == spec.ShopID && x.TemplateCode == spec.TemplateCode && x.Status != Status.Deleted);
                    if (validTemplate != null)
                        return JsonResult(new { success = false, mess = "参数错误,模版编号已存在" });
                }

                ocrShopTemplate = spec.ToEntity();
                ocrShopTemplate.EditType = EditType.Edit;
                ocrShopTemplate.ShopName = shop.Name;
                ocrShopTemplate.Version = string.Format("NO{0}{1}", DateTime.Now.ToString("yyyyMMddHHmmss"), new Random().Next(1000, 9999));
                ocrShopTemplate.UpdatorID = Identity.CMSUser.ID;
                ocrShopTemplate.Updator = Identity.CMSUser.Name;
                ocrShopTemplate.CreatorID = Identity.CMSUser.ID;
                ocrShopTemplate.Creator = Identity.CMSUser.Name;
                if (ocrShopTemplate.ID > 0)
                {
                    await _OCRShopTemplateRepo.FindOneAndUpdateAsync(x => x.ID == ocrShopTemplate.ID, ocrShopTemplate);
                }
                else
                {
                    await _OCRShopTemplateRepo.InsertAsync(ocrShopTemplate);
                }

                return JsonResult(new { success = true, mess = "操作成功!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }

        /// <summary>
        /// 商户识别模版自动归档
        /// </summary>
        /// <returns></returns>
        public async Task OCRShopTemplateAutoArchiv()
        {
            var ocrShopTemplateList = await _OCRShopTemplateRepo.GetListAsync(x => x.Status == Status.Normal);
            if (ocrShopTemplateList != null && ocrShopTemplateList.Any())
            {
                List<OcrShopTemplateRecord> newRecordList = new List<OcrShopTemplateRecord>();
                List<long> deleteRecordIds = new List<long>();
                ocrShopTemplateList.ForEach(async item =>
                {
                    var newRecord = ModelConverter.ConvertObject<OcrShopTemplate, OcrShopTemplateRecord>(item);
                    newRecord.ID = 0;
                    newRecord.TemplateID = item.ID;
                    newRecord.EditType = EditType.AutoArchiv;
                    newRecord.CreateTime = DateTime.Now;
                    newRecord.UpdateTime = DateTime.Now;
                    newRecord.Updator = EditType.AutoArchiv.GetDesc();
                    newRecord.Creator = EditType.AutoArchiv.GetDesc();
                    newRecordList.Add(newRecord);

                    var ocrShopTemplateRecordList = await _OCRShopTemplateRecordRepo.GetListAsync(x => x.TemplateID == item.ID && x.EditType == EditType.AutoArchiv,
                    sortExp: s => s.ID, sortType: SortType.Ascending,
                    includeFieldExp: t => new { t.ID });
                    if (ocrShopTemplateRecordList != null && ocrShopTemplateRecordList.Count > 2)
                        deleteRecordIds.Add(ocrShopTemplateRecordList.FirstOrDefault().ID);
                });
                if (newRecordList.Any())
                    await _OCRShopTemplateRecordRepo.InsertBatchAsync(newRecordList);
                if (deleteRecordIds.Any())
                    await _OCRShopTemplateRecordRepo.DeleteManyAsync(x => deleteRecordIds.Contains(x.ID));
            }
        }
        private async Task CreateOCRShopTemplateRecord(OcrShopTemplate ocrShopTemplate, EditType editType, long updatorId, string updator)
        {
            var ocrShopTemplateRecord = ModelConverter.ConvertObject<OcrShopTemplate, OcrShopTemplateRecord>(ocrShopTemplate);
            ocrShopTemplateRecord.ID = 0;
            ocrShopTemplateRecord.TemplateID = ocrShopTemplate.ID;

            await _OCRShopTemplateRecordRepo.InsertAsync(ocrShopTemplateRecord);

            //删除模版历史记录
            long deleteID = 0;
            if (editType == EditType.AutoArchiv)
            {
                var ocrShopTemplateRecordList = await _OCRShopTemplateRecordRepo.GetListAsync(x => x.TemplateID == ocrShopTemplate.ID && x.EditType == EditType.AutoArchiv,
                    sortExp: s => s.ID, sortType: SortType.Ascending,
                    includeFieldExp: t => new { t.ID });
                if (ocrShopTemplateRecordList != null && ocrShopTemplateRecordList.Count > 3)
                    deleteID = ocrShopTemplateRecordList.FirstOrDefault().ID;
            }
            else
            {
                var ocrShopTemplateRecordList = await _OCRShopTemplateRecordRepo.GetListAsync(x => x.TemplateID == ocrShopTemplate.ID && x.EditType != EditType.AutoArchiv && x.EditType != EditType.DayAutoArchiv,
                    sortExp: s => s.ID, sortType: SortType.Ascending,
                    includeFieldExp: t => new { t.ID });
                if (ocrShopTemplateRecordList != null && ocrShopTemplateRecordList.Count > 5)
                    deleteID = ocrShopTemplateRecordList.FirstOrDefault().ID;
            }
            if (deleteID > 0)
                await _OCRShopTemplateRecordRepo.DeleteOneAsync(x => x.ID == deleteID);
        }
        /// <summary>
        /// 删除模板
        /// </summary>
        /// <param name="templateId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.OCRTemplateRemove)]
        public async Task<JsonResult> RemoveOCRShopTemplate(long templateId)
        {
            var template = await _OCRShopTemplateRepo.GetAsync(x => x.ID == templateId && x.Status != Status.Deleted);
            if (template == null)
                return JsonResult(new { success = false, mess = "参数错误,模版不存在或已删除" });
            //await _OCRShopTemplateRepo.FindOneAndUpdateAsync(x => x.ID == template.ID, OCRShopTemplateRepo.Update
            //               .Set(x => x.Status, Status.Deleted)
            //              .Set(x => x.UpdatorID, Identity.CMSUser.ID)
            //              .Set(x => x.Updator, Identity.CMSUser.Name)
            //              .Set(x => x.UpdateTime, DateTime.Now));
            await _OCRShopTemplateRepo.DeleteOneAsync(x => x.ID == template.ID);
            await _OCRShopTemplateRecordRepo.DeleteManyAsync(x => x.TemplateID == templateId);
            return JsonResult(new { success = true, mess = "操作成功!" });
        }
        /// <summary>
        /// 启用/禁用
        /// </summary>
        /// <param name="templateId"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.OCRTemplateEdit)]
        public async Task<JsonResult> UpdateStatusOCRShopTemplate(long templateId, Status status)
        {
            var template = await _OCRShopTemplateRepo.GetAsync(x => x.ID == templateId && x.Status != Status.Deleted);
            if (template == null)
                return JsonResult(new { success = false, mess = "参数错误,模版不存在" });
            if (status == Status.Normal)
            {
                var spec = template.ToSpec();
                var validator = new OcrShopTemplateEntryValidator();
                var results = await validator.ValidateAsync(spec);

                if (!results.IsValid)
                {
                    return JsonResult(new { success = false, mess = "无法启用,该模版参数值不符合模版规则", });
                }
            }
            await _OCRShopTemplateRepo.FindOneAndUpdateAsync(x => x.ID == template.ID, OCRShopTemplateRepo.Update
                          .Set(x => x.Status, status)
                          .Set(x => x.UpdatorID, Identity.CMSUser.ID)
                          .Set(x => x.Updator, Identity.CMSUser.Name)
                          .Set(x => x.UpdateTime, DateTime.Now));
            return JsonResult(new { success = true, mess = "操作成功!" });
        }
        /// <summary>
        /// 商户模版初始化
        /// </summary>
        /// <param name="templateId"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.OCRTemplateEdit)]
        public async Task<JsonResult> InitOCRShopTemplate(long mallId)
        {
            var rvRule = await rvMallRuleConfigRepo.GetAsync(x => x.MallID == mallId && x.Status != Status.Deleted && !x.IsInitOCRShopTemplate);
            if (rvRule == null)
                return JsonResult(new { success = false, mess = "参数错误,商场规则不存在或已初始化" });
            var shopList = await shopRepo.GetListAsync(x => x.MallID == mallId && x.Status == Status.Normal);
            if (!shopList.Any())
                return JsonResult(new { success = false, mess = "初始化失败,该商场下未找到商户" });
            var ocrTemplateList = await _OCRShopTemplateRepo.GetListAsync(x => x.MallID == mallId && x.TemplateCode == "001" && x.Status != Status.Deleted);
            var addTemplateList = new List<OcrShopTemplate>();
            shopList.ForEach(item =>
            {
                var orcDefaultTemplate = ocrTemplateList.FirstOrDefault(x => x.ShopID == item.ID);
                if (orcDefaultTemplate == null)
                {
                    var OcrShopTemplateSpec = new OcrShopTemplateEntrySpec
                    {
                        ShopID = item.ID,
                        ShopName = item.Name,
                        MallID = item.MallID,
                        MallName = rvRule.MallName,
                        TemplateCode = "001",
                        TemplateIndependent = 1,
                        TradeAmountNumType = 0,
                        TradeAmountMax = 2000,
                        TradeAmountMin = 5,
                        TradeDateTpl = "yyyy-mm-dd",
                        TradeTimeTpl = "hh:mm:ss",
                        TradeDateReverse = 0,
                        TradeTimeReverse = 1,
                        TradeTimeZero = 0,
                        TradeNoOut = 0,
                        TradeNoType = 1,
                        TradeNoStart = 0,
                        TradeNoMinLen = 6,
                        TradeNoBaseLen = 6,
                        EditType = EditType.AutoInit,
                        Status = Status.Freezed,
                        Version = string.Format("NO{0}{1}", DateTime.Now.ToString("yyyyMMddHHmmss"), new Random().Next(1000, 9999)),
                        UpdatorID = Identity.CMSUser.ID,
                        Updator = Identity.CMSUser.Name,
                        CreatorID = Identity.CMSUser.ID,
                        Creator = Identity.CMSUser.Name
                    };
                    var ocrShopTemplate = OcrShopTemplateSpec.ToEntity();
                    addTemplateList.Add(ocrShopTemplate);
                }
            });
            if (addTemplateList?.Count > 0)
                await _OCRShopTemplateRepo.InsertBatchAsync(addTemplateList);

            await rvMallRuleConfigRepo.FindOneAndUpdateAsync(x => x.ID == rvRule.ID, RVMallRuleConfigRepo.Update
                          .Set(x => x.IsInitOCRShopTemplate, true)
                          .Set(x => x.UpdatorID, Identity.CMSUser.ID)
                          .Set(x => x.Updator, Identity.CMSUser.Name)
                          .Set(x => x.UpdateTime, DateTime.Now));
            return JsonResult(new { success = true, mess = "操作成功!" });
        }
        /// <summary>
        /// 测试自研小票识别
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="url"></param>
        /// <returns></returns>
        public async Task<JsonResult> TestOCRShopTemplate(long mallId, string url)
        {
            var traceId = Guid.NewGuid().ToString();
            var result = await _OCRTemplateBusiness.GetSelfDevOcrReceipt(mallId, traceId, url);
            return JsonResult(new { success = true, data = result, traceId = traceId });
        }
        /// <summary>
        /// 测试自研小票识别
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="url"></param>
        /// <returns></returns>
        public async Task<JsonResult> SyncOCRShopTemplate(long mallId, int syncType)
        {
            var mall = await mallRepo.GetAsync(x => x.ID == mallId);
            if (mall == null)
                return JsonResult(new { success = false, mess = "未找到该商场!" });
            var shopList = await shopRepo.GetListAsync(x => x.MallID == mallId);
            var ocrTemplateList = await _OCRShopTemplateRepo.GetListAsync(x => x.MallID == mallId);
            var deleteShopIds = new List<long>();
            switch (syncType)
            {
                case 1:
                    var addTemplateList = new List<OcrShopTemplate>();
                    var normalShopList = shopList.Where(x => x.Status == Status.Normal).ToList();
                    normalShopList.ForEach(item =>
                    {
                        var orcDefaultTemplate = ocrTemplateList.FirstOrDefault(x => x.ShopID == item.ID && x.Status != Status.Deleted);
                        if (orcDefaultTemplate == null)
                        {
                            var OcrShopTemplateSpec = new OcrShopTemplateEntrySpec
                            {
                                ShopID = item.ID,
                                ShopName = item.Name,
                                MallID = mallId,
                                MallName = mall.Name,
                                TemplateCode = "001",
                                TemplateIndependent = 1,
                                TradeAmountNumType = 0,
                                TradeAmountMax = 2000,
                                TradeAmountMin = 5,
                                TradeDateTpl = "yyyy-mm-dd",
                                TradeTimeTpl = "hh:mm:ss",
                                TradeDateReverse = 0,
                                TradeTimeReverse = 1,
                                TradeTimeZero = 0,
                                TradeNoOut = 0,
                                TradeNoType = 1,
                                TradeNoStart = 0,
                                TradeNoMinLen = 6,
                                TradeNoBaseLen = 6,
                                EditType = EditType.AutoInit,
                                Status = Status.Freezed,
                                Version = string.Format("NO{0}{1}", DateTime.Now.ToString("yyyyMMddHHmmss"), new Random().Next(1000, 9999)),
                                UpdatorID = Identity.CMSUser.ID,
                                Updator = Identity.CMSUser.Name,
                                CreatorID = Identity.CMSUser.ID,
                                Creator = Identity.CMSUser.Name
                            };
                            var ocrShopTemplate = OcrShopTemplateSpec.ToEntity();
                            addTemplateList.Add(ocrShopTemplate);
                        }
                    });
                    if (addTemplateList?.Count > 0)
                        await _OCRShopTemplateRepo.InsertBatchAsync(addTemplateList);
                    break;
                case 2:
                    deleteShopIds.AddRange(shopList.Where(x => x.Status != Status.Normal).Select(s => s.ID));
                    if (deleteShopIds?.Count > 0)
                    {
                        await _OCRShopTemplateRepo.UpdateManyAsync(x => deleteShopIds.Contains(x.ShopID), t => t.Set(x => x.Status, Status.Deleted));
                        await _OCRShopTemplateRecordRepo.UpdateManyAsync(x => deleteShopIds.Contains(x.ShopID), t => t.Set(x => x.Status, Status.Deleted));
                    }
                    break;
            }
            return JsonResult(new { success = true, mess = "操作成功!" });
        }
        /// <summary>
        /// 更新模板锁定状态
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopId"></param>
        /// <param name="templateId"></param>
        /// <param name="locktype"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.OCRTemplateEdit)]
        public async Task<JsonResult> UpdateOcrTemplateLock(long mallId, long shopId, long templateId, int locktype, bool status)
        {
            OcrShopAutomationLock ocrTemplateLock = await _OcrShopAutomationLockRepo.GetAsync(x => x.MallID == mallId && x.ShopID == shopId && x.TemplateID == templateId);
            if (ocrTemplateLock == null)
            {
                ocrTemplateLock = new OcrShopAutomationLock
                {
                    MallID = mallId,
                    ShopID = shopId,
                    TemplateID = templateId,
                    CreatorID = Identity.CMSUser.ID,
                    Creator = Identity.CMSUser.Name
                };
                if (shopId == 0)
                {
                    ocrTemplateLock.IsLockTemplateLevel = true;
                    ocrTemplateLock.IsLockShopAlias = true;
                    ocrTemplateLock.IsLockShopAlias2 = true;
                    ocrTemplateLock.IsLockInvoiceAlias = true;
                    ocrTemplateLock.IsLockTradeAmountPrefix = true;
                    ocrTemplateLock.IsLockTradeDatePrefix = true;
                    ocrTemplateLock.IsLockTradeTimePrefix = true;
                    ocrTemplateLock.IsLockTradeNoPrefix = true;
                }
                ocrTemplateLock = GetOcrTemplateLockEntity(ocrTemplateLock, locktype, status);
                await _OcrShopAutomationLockRepo.InsertAsync(ocrTemplateLock);
            }
            else
            {
                ocrTemplateLock = GetOcrTemplateLockEntity(ocrTemplateLock, locktype, status);
                ocrTemplateLock.UpdatorID = Identity.CMSUser.ID;
                ocrTemplateLock.Updator = Identity.CMSUser.Name;
                ocrTemplateLock.UpdateTime = DateTime.Now;
                await _OcrShopAutomationLockRepo.FindOneAndUpdateAsync(x => x.ID == ocrTemplateLock.ID, ocrTemplateLock);
            }
            return JsonResult(new { success = true, mess = "操作成功!" });
        }
        private OcrShopAutomationLock GetOcrTemplateLockEntity(OcrShopAutomationLock ocrTemplateLock, int lockType, bool lockStatus)
        {
            switch (lockType)
            {
                //模板等级
                case 1:
                    ocrTemplateLock.IsLockTemplateLevel = lockStatus;
                    break;
                //商户一级识别符
                case 2:
                    ocrTemplateLock.IsLockShopAlias = lockStatus;
                    break;
                //商户二级识别符
                case 3:
                    ocrTemplateLock.IsLockShopAlias2 = lockStatus;
                    break;
                //发票识别符
                case 4:
                    ocrTemplateLock.IsLockInvoiceAlias = lockStatus;
                    break;
                //交易金额识别符
                case 5:
                    ocrTemplateLock.IsLockTradeAmountPrefix = lockStatus;
                    break;
                //交易日期识别符
                case 6:
                    ocrTemplateLock.IsLockTradeDatePrefix = lockStatus;
                    break;
                //交易时间识别符
                case 7:
                    ocrTemplateLock.IsLockTradeTimePrefix = lockStatus;
                    break;
                //交易流水号前置词
                case 8:
                    ocrTemplateLock.IsLockTradeNoPrefix = lockStatus;
                    break;
            }
            return ocrTemplateLock;
        }
        [CheckPermission(PermissionList.OCRTemplateEdit)]
        public async Task<JsonResult> GetOcrTemplateLock(long mallId, long shopId, long templateId)
        {
            var ocrTemplateLock = await _OcrShopAutomationLockRepo.GetAsync(x => x.MallID == mallId && x.ShopID == shopId && x.TemplateID == templateId);
            if (ocrTemplateLock == null)
                ocrTemplateLock = new OcrShopAutomationLock();
            return JsonResult(new { success = true, data = ocrTemplateLock });
        }

        /// <summary>
        /// 更新自动化运维金额模式
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopId"></param>
        /// <param name="templateId"></param>
        /// <param name="locktype"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.OCRTemplateEdit)]
        public async Task<JsonResult> UpdateAutomationAmountMode(long mallId, long shopId, long templateId, int mode)
        {
            OcrShopAutomationLock ocrTemplateLock = await _OcrShopAutomationLockRepo.GetAsync(x => x.MallID == mallId && x.ShopID == shopId && x.TemplateID == templateId);
            if (ocrTemplateLock == null)
            {
                ocrTemplateLock = new OcrShopAutomationLock
                {
                    MallID = mallId,
                    ShopID = shopId,
                    TemplateID = templateId,
                    CreatorID = Identity.CMSUser.ID,
                    Creator = Identity.CMSUser.Name
                };
                if (shopId == 0)
                {
                    ocrTemplateLock.IsLockTemplateLevel = true;
                    ocrTemplateLock.IsLockShopAlias = true;
                    ocrTemplateLock.IsLockShopAlias2 = true;
                    ocrTemplateLock.IsLockInvoiceAlias = true;
                    ocrTemplateLock.IsLockTradeAmountPrefix = true;
                    ocrTemplateLock.IsLockTradeDatePrefix = true;
                    ocrTemplateLock.IsLockTradeTimePrefix = true;
                    ocrTemplateLock.IsLockTradeNoPrefix = true;
                }
                ocrTemplateLock.AutomationAmountMode = GetOcrTemplateDateMode(mode);
                await _OcrShopAutomationLockRepo.InsertAsync(ocrTemplateLock);
            }
            else
            {
                ocrTemplateLock.AutomationAmountMode = GetOcrTemplateDateMode(mode);
                ocrTemplateLock.UpdatorID = Identity.CMSUser.ID;
                ocrTemplateLock.Updator = Identity.CMSUser.Name;
                ocrTemplateLock.UpdateTime = DateTime.Now;
                await _OcrShopAutomationLockRepo.FindOneAndUpdateAsync(x => x.ID == ocrTemplateLock.ID, ocrTemplateLock);
            }
            return JsonResult(new { success = true, mess = "操作成功!" });
        }
        private int GetOcrTemplateDateMode(int mode)
        {
            switch (mode)
            {
                case 0:
                case 4:
                    return 1;
                case 1:
                    return 2;
                case 2:
                    return 3;
                case 3:
                    return 4;
                default:
                    return 0;
            }
        }
        #endregion

        #region 识别结果明细
        /// <summary>
        /// 众包审核-获取审核商场集合
        /// </summary>
        /// <returns></returns>
        private async Task<List<long>> GetReceiptMallIDList()
        {
            List<long> mallIDList = new List<long>();
            //获取审核人员配置信息
            var receiptPersonnel = await receiptPersonnelRepo.GetAsync(t => t.Account == Identity.CMSUser.Name && t.Status == Status.Normal && t.IsEnable);
            if (receiptPersonnel == null || receiptPersonnel.MallGroupingList == null || receiptPersonnel.MallGroupingList.Count == 0)
            {
                return mallIDList;
            }
            //获取商场分组信息
            var mallGroupList = await rVMallGroupingRepo.GetListAsync(t => receiptPersonnel.MallGroupingList.Contains(t.ID));
            if (mallGroupList == null || mallGroupList.Count == 0)
            {
                return mallIDList;
            }

            foreach (var mg in mallGroupList)
            {
                if (mg.MallIDList != null && mg.MallIDList.Count > 0)
                {
                    mallIDList.AddRange(mg.MallIDList);
                }
            }
            //mallGroupList.ForEach(t => mallIDList.AddRange(t.MallIDList));
            if (mallIDList == null || mallIDList.Count == 0)
            {
                return mallIDList;
            }
            //获取商场配置信息
            var mallConfigList = await mallConfigRepo.GetListAsync(t => t.IsOpenInvoiceDiscern && t.IsMallcooOutSource && mallIDList.Contains(t.MallID));
            if (mallConfigList == null || mallConfigList.Count == 0)
            {
                mallIDList = new List<long>();
                return mallIDList;
            }
            mallIDList = new List<long>();
            mallConfigList.ForEach(t => mallIDList.Add(t.MallID));
            //获取商场规则配置信息
            var rvMallRuleConfigList = await rvMallRuleConfigRepo.GetListAsync(t => mallIDList.Contains(t.MallID) && t.IsEnable && t.Status == Status.Normal);
            if (rvMallRuleConfigList == null || rvMallRuleConfigList.Count == 0)
            {
                mallIDList = new List<long>();
                return mallIDList;
            }
            mallIDList = new List<long>();
            rvMallRuleConfigList.ForEach(t => mallIDList.Add(t.MallID));

            return mallIDList;
        }
        public async Task<ActionResult> OCRDiscernResultList(long posTicketID = 0, long mallId = 0, long shopId = 0)
        {
            //var mallIDList = await GetReceiptMallIDList();
            //if (mallIDList != null && mallIDList.Count > 0)
            //{
            //    var mallList = await mallRepo.GetListAsync(x => mallIDList.Contains(x.ID) && x.Status == Status.Normal,
            //    includeFieldExp: t => new { t.ID, t.Name });
            //    ViewBag.MallList = mallList ?? new List<Mall.Entity.Mall>();
            //}

            var mallList = await mallRepo.GetListAsync(x => x.Status == Status.Normal,
            includeFieldExp: t => new { t.ID, t.Name });
            ViewBag.MallList = mallList ?? new List<Mall.Entity.Mall>();

            ViewBag.MallID = mallId;
            ViewBag.ShopID = shopId;
            ViewBag.PosTicketID = posTicketID;
            return View();
        }
        [CheckPermission(PermissionList.OCRDiscernResultList)]
        public async Task<ActionResult> OCRDiscernResultListView(long? MallID, DateTime? ApplyTimeStart, DateTime? ApplyTimeEnd, long? ShopID, int AuditStatus,
            int ReplyType, long? OcrShopID, double? MinWholeConfidence, double? MaxWholeConfidence, int OcrFourResult, int OcrShopIDResult, int OcrAmountResult,
             int OcrReplyTypeResult, int OcrTradeTimeResult, int OcrTradeDateResult, int OcrSerialNoResult, int OcrHasMallResult, int OcrStopTypeResult, int AuditType, long? PosTicketBonusID, int? ReVerifyStatus, int SortType, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var list = await _OcrDiscernResultDetailRepo.GetList(MallID, ApplyTimeStart, ApplyTimeEnd, ShopID, AuditStatus, ReplyType, OcrShopID, MinWholeConfidence, MaxWholeConfidence,
                OcrFourResult, OcrShopIDResult, OcrAmountResult, OcrReplyTypeResult, OcrTradeTimeResult, OcrTradeDateResult, OcrSerialNoResult, OcrHasMallResult, OcrStopTypeResult, AuditType, PosTicketBonusID, ReVerifyStatus, SortType, pageIndex, pageSize);
            var viewList = GetOcrFourResultView(list);
            ViewBag.OCRDiscernResultList = viewList;
            long count = await _OcrDiscernResultDetailRepo.GetCount(MallID, ApplyTimeStart, ApplyTimeEnd, ShopID, AuditStatus, ReplyType, OcrShopID, MinWholeConfidence, MaxWholeConfidence,
                OcrFourResult, OcrShopIDResult, OcrAmountResult, OcrReplyTypeResult, OcrTradeTimeResult, OcrTradeDateResult, OcrSerialNoResult, OcrHasMallResult, OcrStopTypeResult, AuditType, PosTicketBonusID, ReVerifyStatus);
            ViewBag.pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            return View();
        }
        private List<OcrDiscernResultDetailView> GetOcrFourResultView(List<OcrDiscernResultDetail> list)
        {
            var OcrFourResultList = ModelConverter.ConvertObject<List<OcrDiscernResultDetail>, List<OcrDiscernResultDetailView>>(list);
            foreach (var item in OcrFourResultList)
            {
                item.OcrFourResult = GetOcrFourResult(item);

                var photo = WebConfig.img_folder + "/" + item.PosTicketPhoto;
                item.PosTicketPhoto = Mc.Web.Util.ImageUtility.GetPhotoByUrl(photo, 1080, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase);
            }
            return OcrFourResultList;
        }
        private int GetOcrFourResult(OcrDiscernResultDetailView item)
        {
            int result = 0;
            if (item.OcrShopResultType == OcrResultType.Equal && item.OcrAmountResultType == OcrResultType.Equal
                && item.OcrTradeDateResultType == OcrResultType.Equal && item.OcrTradeTimeResultType == OcrResultType.Equal)
                result = 1;
            else
                result = 2;
            if (item.OcrShopOutputType == OcrOutputType.Invalid || item.OcrAmountOutputType == OcrOutputType.Invalid
                || item.OcrTradeDateOutputType == OcrOutputType.Invalid || item.OcrTradeTimeOutputType == OcrOutputType.Invalid)
                result = 3;
            return result;
        }
        /// <summary>
        /// 导出AI识别明细记录
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="exportCount"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.ExportExcelList, 2)]
        [CheckPermission(PermissionList.OCRDiscernResultExport)]
        public async Task<JsonResult> ExportOCRDiscernResultList(long? MallID, DateTime? ApplyTimeStart, DateTime? ApplyTimeEnd, long? ShopID, int AuditStatus,
            int ReplyType, long? OcrShopID, double? MinWholeConfidence, double? MaxWholeConfidence, int OcrFourResult, int OcrShopIDResult, int OcrAmountResult,
             int OcrReplyTypeResult, int OcrTradeTimeResult, int OcrTradeDateResult, int OcrSerialNoResult, int OcrHasMallResult, int OcrStopTypeResult, int AuditType, long? PosTicketBonusID, int? ReVerifyStatus, int exportCount = 200000)
        {
            long count = 0;

            count = await _OcrDiscernResultDetailRepo.GetCount(MallID, ApplyTimeStart, ApplyTimeEnd, ShopID, AuditStatus, ReplyType, OcrShopID, MinWholeConfidence, MaxWholeConfidence,
                OcrFourResult, OcrShopIDResult, OcrAmountResult, OcrReplyTypeResult, OcrTradeTimeResult, OcrTradeDateResult, OcrSerialNoResult, OcrHasMallResult, OcrStopTypeResult, AuditType, PosTicketBonusID, ReVerifyStatus);
            if (count == 0)
            {
                return JsonResult(new { success = false, mess = "没有可以导出的数据" });
            }

            var vm = Json(new
            {
                MallID = MallID,
                ApplyTimeStart = ApplyTimeStart,
                ApplyTimeEnd = ApplyTimeEnd,
                ShopID = ShopID,
                AuditStatus = AuditStatus,
                ReplyType = ReplyType,
                OcrShopID = OcrShopID,
                MinWholeConfidence = MinWholeConfidence,
                MaxWholeConfidence = MaxWholeConfidence,
                OcrFourResult = OcrFourResult,
                OcrShopIDResult = OcrShopIDResult,
                OcrAmountResult = OcrAmountResult,
                OcrReplyTypeResult = OcrReplyTypeResult,
                OcrTradeTimeResult = OcrTradeTimeResult,
                OcrTradeDateResult = OcrTradeDateResult,
                OcrSerialNoResult = OcrSerialNoResult,
                OcrHasMallResult = OcrHasMallResult,
                OcrStopTypeResult = OcrStopTypeResult,
                ReVerifyStatus = ReVerifyStatus,
                exportCount = exportCount
            });

            var exportExcel = new ExportExcel();
            exportExcel.UID = Identity.CMSUser.ID;
            exportExcel.MallID = 0;
            exportExcel.ExportExcelType = ExportExcelType.OCRDiscernResult;
            exportExcel.FilterExp = vm.ToString();
            exportExcel.ExportExcelStatus = ExportExcelStatus.ExportIn;
            exportExcel.ExportInTime = DateTime.Now;
            await exportExcelRepo.InsertAsync(exportExcel);


            try
            {
                var pagesize = 2000;
                var pagecount = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count) / pagesize));
                var filedt = new DataTable();
                List<OcrDiscernResultDetail> list;

                list = await _OcrDiscernResultDetailRepo.GetExportList(MallID, ApplyTimeStart, ApplyTimeEnd, ShopID, AuditStatus, ReplyType, OcrShopID, MinWholeConfidence, MaxWholeConfidence,
                OcrFourResult, OcrShopIDResult, OcrAmountResult, OcrReplyTypeResult, OcrTradeTimeResult, OcrTradeDateResult, OcrSerialNoResult, OcrHasMallResult, OcrStopTypeResult, AuditType, PosTicketBonusID, ReVerifyStatus, pagesize, null);
                if (list != null && list.Count > 0)
                {
                    //导出Excel文件
                    var title = "AI识别明细记录";
                    var dt = DateTime.Now;
                    var filePath = Request.GetServerMapPath("~/Temp/OCRDiscernResult/" + title + dt.ToString("yyyyMMddHHmmss") + "/");

                    var tarceIDs = list.Select(x => x.TraceID).ToList();
                    var ocrBasicList = await _OcrBasicRepo.GetListAsync(x => tarceIDs.Contains(x.TraceID), x => new { x.TraceID, x.OcrEvaluationOrigin });
                    if (list.Count < pagesize)
                    {
                        var fileName = dt.ToString("yyyyMMddHHmmss") + "-[1].xlsx";
                        Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(DownExcelBLL.GetOCRDiscernResultDataTable(list, ocrBasicList), filePath, fileName);
                    }
                    else
                    {
                        var firstdt = DownExcelBLL.GetOCRDiscernResultDataTable(list, ocrBasicList);
                        filedt.Merge(firstdt);
                        var tempid = list[list.Count - 1].ID;
                        int fileindex = 1;
                        for (int i = 1; i < pagecount; i++)
                        {
                            List<OcrDiscernResultDetail> _list;
                            _list = await _OcrDiscernResultDetailRepo.GetExportList(MallID, ApplyTimeStart, ApplyTimeEnd, ShopID, AuditStatus, ReplyType, OcrShopID, MinWholeConfidence, MaxWholeConfidence,
                            OcrFourResult, OcrShopIDResult, OcrAmountResult, OcrReplyTypeResult, OcrTradeTimeResult, OcrTradeDateResult, OcrSerialNoResult, OcrHasMallResult, OcrStopTypeResult, AuditType, PosTicketBonusID, ReVerifyStatus, pagesize, tempid);
                            if (_list != null && _list.Count() > 0)
                            {
                                tempid = _list[_list.Count() - 1].ID;

                                var _tarceIDs = _list.Select(x => x.TraceID).ToList();
                                var _ocrBasicList = await _OcrBasicRepo.GetListAsync(x => _tarceIDs.Contains(x.TraceID), x => new { x.TraceID, x.OcrEvaluationOrigin });

                                var tempdt = DownExcelBLL.GetOCRDiscernResultDataTable(_list, _ocrBasicList);
                                filedt.Merge(tempdt);

                                if (filedt.Rows.Count == exportCount)
                                {
                                    string _fileName = dt.ToString("yyyyMMddHHmmss") + "-[" + fileindex + "].xlsx";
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
                            string _fileName = dt.ToString("yyyyMMddHHmmss") + "-[" + fileindex + "].xlsx";
                            Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(filedt, filePath, _fileName);
                            filedt.Clear();
                        }
                    }
                    if (System.IO.Directory.Exists(filePath) && System.IO.Directory.GetFiles(filePath, "*.xlsx").Length > 0)
                    {
                        string errStr = "";
                        bool issure = Mc.Web.Util.Zip.ZipFile(filePath, Request.GetServerMapPath("~/Temp/OCRDiscernResult/") + title + dt.ToString("yyyyMMddHHmmss"), out errStr, title + dt.ToString("yyyyMMddHHmmss"));
                        if (!issure)
                        {
                            var itemDesc = "压缩文件出错";
                            await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportExcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));
                            return JsonResult(new { success = false, mess = "导出失败，请重试" });
                        }
                        //删除临时导出目录
                        if (System.IO.Directory.Exists(filePath)) //如果存在这个文件夹删除之 
                        {
                            System.IO.Directory.Delete(filePath, true); //删除已空文件夹                 
                        }

                        var path = Request.GetServerMapPath("~/Temp/OCRDiscernResult/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip");
                        //var dpath = "OCRDiscernResult/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip";
                        //var isFlag = Mallcoo.Web.Upload.Lib.UpCompressBag.UploadCompressFiles(endpoint: WebConfig.SiteDomain_OSS, buketName: WebConfig.UploadFile_OSS, key: dpath, filePath: path);
                        var ossFileName = title + dt.ToString("yyyyMMddHHmmss") + ".zip";
                        var uploadUrl = WebConfig.Site_Upload;
                        //var ossUrl = WebConfig.Site_Oss;
                        var uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(uploadUrl, "OCRDiscernResult", path);
                        if (System.IO.File.Exists(path))
                        {
                            System.IO.File.Delete(path);
                        }
                        if (string.IsNullOrEmpty(uploadResult.Item1))
                        {
                            //修改下载地址以及状态
                            await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportExcel.ID, t => t
                            .Set(x => x.ExportExcelStatus, ExportExcelStatus.ExportSuccess)
                            .Set(x => x.DownloadUrl, uploadResult.Item2 + "?alias=" + HttpUtility.UrlEncode(ossFileName)));
                            return JsonResult(new { success = true, mess = "请等待一段时间后去下载中心下载" });
                        }
                        else
                        {
                            //修改下载地址以及状态
                            await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportExcel.ID, t => t
                            .Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure)
                            .Set(x => x.Desc, "文件上传OSS失败"));
                            return JsonResult(new { success = false, mess = "导出失败，请重试" });
                        }
                        //if (isFlag)
                        //{
                        //    var downloadurl = WebConfig.DownloadUrl_OSS + dpath;
                        //    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportExcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.ExportSuccess).Set(x => x.DownloadUrl, downloadurl));
                        //    return JsonResult(new { success = true, mess = "请等待一段时间后去下载中心下载" });
                        //}
                        //else
                        //{
                        //    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportExcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, "文件上传OSS失败"));
                        //    return JsonResult(new { success = false, mess = "导出失败，请重试" });
                        //}

                    }
                    else
                    {
                        var itemDesc = "生成失败，异常原因：【服务器异常】";
                        await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportExcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));
                        return JsonResult(new { success = false, mess = "导出失败，请重试" });
                    }
                }
                else
                {
                    return JsonResult(new { success = false, mess = "导出失败，请重试" });
                }
            }
            catch (Exception ex)
            {
                await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportExcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, ex.ToString()));
                return JsonResult(new { success = false, mess = "导出失败，请重试" });
            }
        }
        /// <summary>
        /// 查看自研小票识别结果详情
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="url"></param>
        /// <returns></returns>
        public async Task<JsonResult> GetOCRDiscernResultDetail(string traceId, int detailType)
        {
            var result = string.Empty;
            var ocrBasic = await _OcrBasicRepo.GetAsync(x => x.TraceID == traceId, x => new { x.TraceID, x.OcrEvaluationOrigin, x.OcrRecognize });
            if (ocrBasic == null)
                return JsonResult(new { success = true, data = result });
            try
            {
                var ocrEvaluationOriginText = JsonConvert.SerializeObject(ocrBasic.OcrEvaluationOrigin);
                var ocrEvaluationOrigin = JsonConvert.DeserializeObject<OcrEvaluationOrigin>(ocrEvaluationOriginText);
                switch (detailType)
                {
                    case 1:
                        try
                        {
                            var str = ocrEvaluationOrigin.MMInfo.Replace("'", "\"").Replace("False", "false");
                            var temp = JsonConvert.DeserializeObject(str);
                            result = JsonConvert.SerializeObject(temp, Formatting.Indented);
                        }
                        catch
                        {
                            result = ocrEvaluationOrigin.MMInfo;
                        }
                        break;
                    case 2:
                        result = JsonConvert.SerializeObject(ocrEvaluationOrigin.TimeDate, Formatting.Indented);
                        break;
                    case 3:
                        result = JsonConvert.SerializeObject(ocrEvaluationOrigin.TradeAmount, Formatting.Indented);
                        break;
                    case 4:
                        result = JsonConvert.SerializeObject(ocrEvaluationOrigin.TradeNo, Formatting.Indented);
                        break;
                    case 5:
                        var ocrImgOriginText = ocrBasic.OcrRecognize;
                        var ocrImgOrigin = JsonConvert.DeserializeObject<OcrImgOrigin>(ocrImgOriginText);
                        result = JsonConvert.SerializeObject(ocrImgOrigin.forward_word, Formatting.Indented); ;
                        break;
                    case 6:
                        var ocrRecognize = await _OcrRecognizeRepo.GetAsync(x => x.TraceID == traceId);
                        if (ocrRecognize != null)
                        {
                            //var str = ocrRecognize.Content.Replace("'", "\"").Replace("False", "false");
                            //var temp = JsonConvert.DeserializeObject(str);
                            result = JsonConvert.SerializeObject(ocrRecognize.Content, Formatting.Indented);
                        }
                        break;

                }
                return JsonResult(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return JsonResult(new { success = true, data = result });
            }
        }
        #endregion

        #region 批量沙箱测试
        public async Task<ActionResult> OCRBatchTest(long id)
        {
            var mall = await mallRepo.GetAsync(x => x.ID == id);
            ViewBag.mallInfo = mall;
            return View();
        }
        public async Task<ActionResult> OCRBatchTestList(long id)
        {
            var mall = await mallRepo.GetAsync(x => x.ID == id);
            ViewBag.mallInfo = mall;
            return View();
        }
        public async Task<ActionResult> OCRBatchTestListView(long mallID, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var environmentType = WebConfig.EnvironmentType;
            var mall = await mallRepo.GetAsync(x => x.ID == mallID);
            ViewBag.mallInfo = mall;
            var list = await _OcrBatchTestTaskRepo.GetListAsync(x => x.MallID == mallID && x.EnvironmentType == environmentType, null, sortExp: t => t.ID, sortType: SortType.Descending, pageSize, (pageIndex - 1) * pageSize);

            ViewBag.OCRBatchTestTasList = list;
            var count = await _OcrBatchTestTaskRepo.CountAsync(x => x.MallID == mallID && x.EnvironmentType == environmentType);
            ViewBag.pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            return View();
        }
        public async Task<JsonResult> GetOCRBatchTestDetail(long taskId)
        {
            var result = new BatchTestResultDetail();
            var batchTestTask = await _OcrBatchTestTaskRepo.GetAsync(x => x.ID == taskId);
            var batchTestResultList = await _OcrBatchTestDiscernResultRepo.GetListAsync(x => x.BatchTestTaskID == taskId,
                includeFieldExp: t => new
                {
                    t.ID,
                    t.BatchTestTaskID,
                    t.TaskStatus,
                    t.OcrShopResultType,
                    t.OcrAmountResultType,
                    t.OcrTradeDateResultType,
                    t.OcrTradeTimeResultType,
                    t.OcrSerialNoResultType
                });
            if (batchTestTask == null || !batchTestResultList.Any())
                return JsonResult(new { success = true, data = result });
            result.TemplateType = (int)batchTestTask.TemplateType;
            result.SampleRangeType = (int)batchTestTask.SampleRangeType;
            if (batchTestTask.SampleRangeType == SampleRangeType.Online)
                result.SampleRangeTypeStr = $"{ batchTestTask.SampleRangeType.GetDesc()} {batchTestTask.SubmitTimeStart.Value:yyyy-MM-dd}至{batchTestTask.SubmitTimeEnd.Value:yyyy-MM-dd}";
            else
            {
                result.SampleRangeTypeStr = batchTestTask.SampleRangeType.GetDesc();
                result.SampleFileName = batchTestTask.SampleFileName;
                result.SampleFilePath = batchTestTask.SampleFilePath;
            }
            if (batchTestTask.TemplateType == TemplateType.Online)
                result.TemplateTypeStr = $"{ batchTestTask.TemplateType.GetDesc()} {batchTestTask.TemplateTime.Value:yyyy-MM-dd HH:mm:ss}";
            else
            {
                result.TemplateTypeStr = batchTestTask.TemplateType.GetDesc();
                result.TemplateFileName = batchTestTask.TemplateFileName;
                result.TemplateFilePath = batchTestTask.TemplateFilePath;
            }

            result.SampleCount = batchTestResultList.Count();
            result.ExecutionCount = batchTestResultList.Count(x => x.TaskStatus == QueueTaskStatus.Finished || x.TaskStatus == QueueTaskStatus.DequeueFailed);
            var fourRightCount = batchTestResultList.Count(x => x.OcrShopResultType == OcrResultType.Equal
                                                                && x.OcrAmountResultType == OcrResultType.Equal
                                                                && x.OcrTradeDateResultType == OcrResultType.Equal
                                                                && x.OcrTradeTimeResultType == OcrResultType.Equal);
            result.FourAccuracy = GetAccuracy(fourRightCount, result.SampleCount);

            var shopRightCount = batchTestResultList.Count(x => x.OcrShopResultType == OcrResultType.Equal);
            result.ShopAccuracy = GetAccuracy(shopRightCount, result.SampleCount);

            var amountRightCount = batchTestResultList.Count(x => x.OcrAmountResultType == OcrResultType.Equal);
            result.AmountAccuracy = GetAccuracy(amountRightCount, result.SampleCount);

            var datetimeRightCount = batchTestResultList.Count(x => x.OcrTradeDateResultType == OcrResultType.Equal
                                                                    && x.OcrTradeTimeResultType == OcrResultType.Equal);
            result.DatetimeAccuracy = GetAccuracy(datetimeRightCount, result.SampleCount);

            var serialNoRightCount = batchTestResultList.Count(x => x.OcrSerialNoResultType == OcrResultType.Equal);
            result.SerialNoAccuracy = GetAccuracy(serialNoRightCount, result.SampleCount);

            return JsonResult(new { success = true, data = result });
        }

        private decimal GetAccuracy(int rightCount, int totalCount)
        {
            var result = 0M;
            if (totalCount == 0)
                return result;
            var tempRightCount = (decimal)rightCount;
            var tempTotalCount = (decimal)totalCount;
            var tempResult = decimal.Parse((tempRightCount / tempTotalCount).ToString("0.000"));
            result = Math.Round(tempResult, 2) * 100;
            return result;
        }

        public async Task<JsonResult> OCRBatchTestTaskSave(OcrBatchTestTask task)
        {
            switch (task.SampleRangeType)
            {
                case SampleRangeType.Online:
                    task.TaskStatus = QueueTaskStatus.DequeueFailed;
                    task.EnvironmentType = WebConfig.EnvironmentType;
                    await _OcrBatchTestTaskRepo.InsertAsync(task);
                    var timeEnd = task.SubmitTimeEnd?.AddDays(1).AddMinutes(-1) ?? DateTime.Now;
                    var discernResultList = await _OcrDiscernResultDetailRepo.GetListAsync(x => x.MallID == task.MallID && x.ApplyTime >= task.SubmitTimeStart && x.ApplyTime <= timeEnd);
                    var sampleList = new List<OcrBatchTestDiscernResult>();
                    foreach (var discernResult in discernResultList)
                    {
                        var sample = new OcrBatchTestDiscernResult();
                        sample.BatchTestTaskID = task.ID;
                        sample.MallID = discernResult.MallID;
                        sample.MallName = discernResult.MallName;
                        sample.ShopID = discernResult.ShopID;
                        sample.ShopName = discernResult.ShopName;
                        sample.Amount = discernResult.Amount;
                        sample.PosTicketBonusID = discernResult.PosTicketBonusID;
                        sample.TraceID = discernResult.TraceID;
                        sample.SerialNo = discernResult.SerialNo;
                        sample.ApplyTime = discernResult.ApplyTime;
                        sample.TradeTime = discernResult.TradeTime;
                        sample.AuditStatus = discernResult.AuditStatus;
                        sample.RVReplyMaxType = discernResult.RVReplyMaxType;
                        sample.RVReplyReason = discernResult.RVReplyReason;
                        sample.PosTicketPhoto = GetImaUrl(discernResult.PosTicketPhoto);
                        sample.ReVerifyStatus = discernResult.ReVerifyStatus;
                        sample.UpdatorID = Identity.CMSUser.ID;
                        sample.Updator = Identity.CMSUser.Name;
                        sample.UpdateTime = DateTime.Now;
                        sample.CreatorID = Identity.CMSUser.ID;
                        sample.Creator = Identity.CMSUser.Name;
                        sample.CreateTime = DateTime.Now;
                        sampleList.Add(sample);
                    }
                    if (sampleList?.Count > 0)
                        await _OcrBatchTestDiscernResultRepo.InsertBatchAsync(sampleList);
                    break;
                case SampleRangeType.ImportTraceID:
                case SampleRangeType.ImportUrl:
                    var (success, msg) = await OCRBatchTestSampleSave(task);
                    if (!success)
                        return JsonResult(new { success = success, mess = msg });
                    break;
            }
            if (task.TemplateType == TemplateType.ImportTemplate)
                return await OCRBatchTestTemplateSave(task);
            if (task.TemplateType == TemplateType.Online)
                return await OCRBatchTestTemplateSaveOnline(task);

            return JsonResult(new { success = true, mess = "操作成功!" });
        }
        private static string GetImaUrl(string orgin_url)
        {
            var url = string.Empty;
            if (orgin_url.StartsWith("http://") || orgin_url.StartsWith("https://"))
            {
                url = orgin_url;
            }
            else
            {
                if (orgin_url.StartsWith("//"))
                {
                    url = "https:" + orgin_url;
                }
                else
                {
                    var photo = WebConfig.img_folder + "/" + orgin_url;
                    var tempurl = Mc.Web.Util.ImageUtility.GetPhotoByUrl(photo, 1080, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase);
                    if (tempurl.StartsWith("//"))
                    {
                        url = "https:" + tempurl;
                    }
                    else if (tempurl.StartsWith("http"))
                    {
                        url = tempurl;
                    }
                }
            }
            return url;
        }
        /// <summary>
        /// 商户识别明细批量导入
        /// </summary>
        /// <returns></returns>
        private async Task<(bool success, string Msg)> OCRBatchTestSampleSave(OcrBatchTestTask task)
        {
            var sampleFilePath = task.SampleFilePath;
            var unFilePath = string.Empty;
            var curTime = DateTime.Now;
            var filePath = Request.GetServerMapPath(string.Format("~/Temp/{0}{1}{2}", DateTime.Now.ToString("yyyyMMddHHmmss"), new Random().Next(99), "OcrBatchTestSample.zip"));
            try
            {
                await GetFileContentAsync(sampleFilePath, filePath);
                unFilePath = Path.GetDirectoryName(filePath) + string.Format("/{0}{1}{2}", DateTime.Now.ToString("yyyyMMddHHmmss"), new Random().Next(99), "OcrBatchTestSample");
                //解压zip文件
                if (!Mc.ClientUser.Util.FileUtil.UnZipFile(filePath, unFilePath))
                {
                    return (success: false, Msg: "没有找到这个压缩文件：" + filePath);
                }

                //判断解压后的文件夹是否存在
                if (!Directory.Exists(unFilePath))
                {
                    return (success: false, Msg: "没有找到这个压缩包解压后的文件：" + unFilePath);
                }
                var excelFile = Directory.GetFiles(unFilePath).FirstOrDefault(x => x.ToLower().EndsWith(".xlsx") || x.ToLower().EndsWith(".xls") || x.ToLower().EndsWith("csv"));
                if (!System.IO.File.Exists(excelFile))
                {
                    CleanUploadFileAndFolder(filePath, unFilePath);
                    return (success: false, Msg: "没有找到Excel文件");
                }

                var dt = Mc.Web.Util.ExcelHelper.ExcelToDataTable(excelFile, "批量测试样本", true);

                if (dt == null || dt.Rows.Count < 1)
                {
                    CleanUploadFileAndFolder(filePath, unFilePath);
                    return (success: false, Msg: "Excel数据格式不正确，请参考模板");
                }
                task.TaskStatus = QueueTaskStatus.DequeueFailed;
                task.EnvironmentType = WebConfig.EnvironmentType;
                await _OcrBatchTestTaskRepo.InsertAsync(task);
                var specList = new List<OcrBatchTestDiscernResult>();
                foreach (DataRow dr in dt.Rows)
                {
                    var spec = ConvertToBatchTestDiscernResultSpec(task.SampleRangeType, dr);
                    spec.BatchTestTaskID = task.ID;
                    specList.Add(spec);
                }

                var errorResult = new StringBuilder();
                var rowCounter = 1L;
                var errorNum = 0L;
                foreach (var spec in specList)
                {
                    // 超过20条验证异常信息，则提前中断验证
                    if (errorNum >= 20)
                    {
                        break;
                    }

                    rowCounter++;
                    if (spec.MallID != task.MallID)
                    {
                        errorResult.Append($"第 {rowCounter} 行错误,只能上传本商场数据;");
                        errorNum++;
                        continue;
                    }

                    spec.UpdatorID = Identity.CMSUser.ID;
                    spec.Updator = Identity.CMSUser.Name;
                    spec.UpdateTime = curTime;
                    spec.CreatorID = Identity.CMSUser.ID;
                    spec.Creator = Identity.CMSUser.Name;
                    spec.CreateTime = curTime;
                }

                // 优先清理上传的临时文件和临时目录
                CleanUploadFileAndFolder(filePath, unFilePath);
                // 有错误则不上传
                if (errorResult?.Length > 0)
                {
                    return (success: false, Msg: $"{errorResult}。请修改数据后重新上传！");
                }

                if (specList?.Count > 0)
                {
                    await _OcrBatchTestDiscernResultRepo.InsertBatchAsync(specList);
                }
                return (success: true, Msg: "");
            }
            catch (Exception e)
            {
                CleanUploadFileAndFolder(filePath, unFilePath);
                return (success: false, Msg: e.Message);
            }
        }
        private async Task<JsonResult> OCRBatchTestTemplateSaveOnline(OcrBatchTestTask task)
        {
            try
            {
                var list = await _OCRShopTemplateRepo.GetListAsync(x => x.MallID == task.MallID && x.CreateTime <= task.TemplateTime && x.Status == Status.Normal);
                var recordList = await _OCRShopTemplateRecordRepo.GetListAsync(x => x.MallID == task.MallID && x.CreateTime <= task.TemplateTime && x.Status != Status.Deleted);
                var newList = GetExportOcrShopTemplateList(recordList, list);
                var specList = new List<OcrBatchTestTemplate>();
                foreach (var item in newList)
                {
                    var spec = ModelConverter.ConvertObject<OcrShopTemplateRecord, OcrBatchTestTemplate>(item);
                    spec.BatchTestTaskID = task.ID;
                    specList.Add(spec);
                }
                if (specList?.Count > 0)
                {
                    await _OcrBatchTestTemplateRepo.InsertBatchAsync(specList);
                }
                await _OcrBatchTestTaskRepo.UpdateOneAsync(x => x.ID == task.ID,
                 OcrBatchTestTaskRepo.Update.Set(t => t.TaskStatus, QueueTaskStatus.Awaiting));
                return Json(new { success = true, err = "" });
            }
            catch (Exception e)
            {
                return Json(new { success = false, err = e.Message });
            }
        }
        private async Task<JsonResult> OCRBatchTestTemplateSave(OcrBatchTestTask task)
        {
            var templateFilePath = task.TemplateFilePath;
            var unFilePath = string.Empty;
            var curTime = DateTime.Now;
            var filePath = Request.GetServerMapPath(string.Format("~/Temp/{0}{1}{2}", DateTime.Now.ToString("yyyyMMddHHmmss"), new Random().Next(99), "OcrBatchTestTemplate.zip"));
            try
            {
                await GetFileContentAsync(templateFilePath, filePath);
                unFilePath = Path.GetDirectoryName(filePath) + string.Format("/{0}{1}{2}", DateTime.Now.ToString("yyyyMMddHHmmss"), new Random().Next(99), "OcrBatchTestTemplate");
                //解压zip文件
                if (!Mc.ClientUser.Util.FileUtil.UnZipFile(filePath, unFilePath))
                {
                    return Json(new { success = false, err = "没有找到这个压缩文件：" + filePath });
                }

                //判断解压后的文件夹是否存在
                if (!Directory.Exists(unFilePath))
                {
                    return Json(new { success = false, err = "没有找到这个压缩包解压后的文件：" + unFilePath });
                }
                var excelFile = Directory.GetFiles(unFilePath).FirstOrDefault(x => x.ToLower().EndsWith(".xlsx") || x.ToLower().EndsWith(".xls") || x.ToLower().EndsWith("csv"));
                if (!System.IO.File.Exists(excelFile))
                {
                    CleanUploadFileAndFolder(filePath, unFilePath);
                    return Json(new { success = false, err = "没有找到Excel文件" });
                }

                var dt = Mc.Web.Util.ExcelHelper.ExcelToDataTable(excelFile, "批量测试模版", true);

                if (dt == null || dt.Rows.Count < 1)
                {
                    CleanUploadFileAndFolder(filePath, unFilePath);
                    return Json(new { success = false, err = "Excel数据格式不正确，请参考模板" });
                }

                var specList = new List<OcrBatchTestTemplate>();
                var addItems = new List<OcrBatchTestTemplate>();
                foreach (DataRow dr in dt.Rows)
                {
                    var spec = ConvertToOcrBatchTestTemplateSpec(dr);
                    spec.BatchTestTaskID = task.ID;
                    specList.Add(spec);
                }

                var errorResult = new StringBuilder();
                var rowCounter = 1L;
                var errorNum = 0L;
                foreach (var spec in specList)
                {
                    // 超过20条验证异常信息，则提前中断验证
                    if (errorNum >= 20)
                    {
                        break;
                    }

                    rowCounter++;
                    if (spec.MallID != task.MallID)
                    {
                        errorResult.Append($"第 {rowCounter} 行错误,只能上传本商场数据;");
                        errorNum++;
                        continue;
                    }
                    var entity = spec.ToEntity();
                    entity.UpdatorID = Identity.CMSUser.ID;
                    entity.Updator = Identity.CMSUser.Name;
                    entity.UpdateTime = curTime;
                    entity.CreatorID = Identity.CMSUser.ID;
                    entity.Creator = Identity.CMSUser.Name;
                    entity.CreateTime = curTime;
                    addItems.Add(entity);
                }

                // 优先清理上传的临时文件和临时目录
                CleanUploadFileAndFolder(filePath, unFilePath);
                // 有错误则不上传
                if (errorResult?.Length > 0)
                {
                    return Json(new { success = false, err = $"{errorResult}。请修改数据后重新上传！" });
                }

                if (addItems?.Count > 0)
                {
                    await _OcrBatchTestTemplateRepo.InsertBatchAsync(addItems);
                }

                await _OcrBatchTestTaskRepo.UpdateOneAsync(x => x.ID == task.ID,
                  OcrBatchTestTaskRepo.Update.Set(t => t.TaskStatus, QueueTaskStatus.Awaiting));

                return Json(new { success = true, err = "" });
            }
            catch (Exception e)
            {
                CleanUploadFileAndFolder(filePath, unFilePath);
                return Json(new { success = false, err = e.Message });
            }
        }
        /// <summary>
        /// 将Excel行数据转为Spec对象
        /// </summary>
        /// <param name="ocrShopTemplateEntrySpec"></param>
        /// <param name="dr"></param>
        /// <returns></returns>
        private static OcrBatchTestDiscernResult ConvertToBatchTestDiscernResultSpec(SampleRangeType sampleType, DataRow dr)
        {
            var spec = new OcrBatchTestDiscernResult();
            spec.MallID = dr.GetInt64("商场ID");
            spec.MallName = dr.GetString("商场名称");
            spec.ShopID = dr.GetInt64("商户ID"); ;
            spec.ShopName = dr.GetString("商户名称");
            spec.PosTicketBonusID = dr.GetInt64("拍照积分单ID");
            spec.ApplyTime = dr.GetDatetime("申请提交时间");
            spec.TradeTime = dr.GetDatetimeOrNull("消费时间");
            spec.Amount = dr.GetDouble("消费金额");
            spec.SerialNo = dr.GetString("交易流水号");
            spec.AuditStatus = dr.GetAuditStatus("审核状态");
            spec.RVReplyMaxType = dr.GetRVReplyMaxType("驳回类型"); // TODO: 驳回类型无默认值，后续导出的时候判断审核状态（通过审核时不显示）
            spec.RVReplyReason = dr.GetString("驳回原因");
            spec.PosTicketPhoto = GetImaUrl(dr.GetString("Pos小票图片"));
            spec.ReVerifyStatus = dr.GetReVerifyStatus("抽样复审结果");
            if (sampleType == SampleRangeType.ImportTraceID)
                spec.TraceID = dr.GetString("小票识别流水号");
            if (sampleType == SampleRangeType.ImportUrl)
                spec.TraceID = Guid.NewGuid().ToString();
            return spec;
        }
        /// <summary>
        /// 将Excel行数据转为Spec对象
        /// </summary>
        /// <param name="ocrShopTemplateEntrySpec"></param>
        /// <param name="dr"></param>
        /// <returns></returns>
        private static OcrBatchTestTemplate ConvertToOcrBatchTestTemplateSpec(DataRow dr)
        {
            var mallID = dr.GetInt64("market_code");
            var shopID = dr.GetInt64("out_merchant_code");
            var shopName = dr.GetString("out_merchant_name");
            var templateCode = dr.GetString("template_code");
            var spec = new OcrBatchTestTemplate();

            spec.MallID = mallID;
            spec.ShopID = shopID;
            spec.ShopName = shopName;
            spec.TemplateCode = templateCode;
            spec.TemplateIndependent = dr.GetInt32("independent_template");
            spec.MallAlias = dr.GetString("market_alias");
            spec.ShopAlias = dr.GetString("out_merchant_alias");
            spec.ShopAlias2 = dr.GetString("out_merchant_alias2");
            spec.TemplateDivide = dr.GetString("template_divide");
            spec.InvoiceAlias = dr.GetString("invoice_alias");
            spec.TradeNoOut = dr.GetInt32("trade_no_out");
            spec.TradeNoPrefix = dr.GetString("trade_no_prefix");
            spec.TradeNoType = dr.GetInt32("trade_no_type");
            spec.TradeNoAdvcomp = dr.GetString("trade_no_advcomp");
            spec.TradeNoStart = dr.GetInt32("trade_no_start");
            spec.TradeNoBaseLen = dr.GetInt32("trade_no_base_len");
            spec.TradeNoMinLen = dr.GetInt32("trade_no_min_len");
            spec.TradeAmountPrefix = dr.GetString("trade_amount_prefix");
            spec.TradeAmountMax = dr.GetDecimal("trade_amount_max");
            spec.TradeAmountMin = dr.GetDecimal("trade_amount_min");
            spec.TradeAmountNumType = dr.GetInt32("trade_amount_num_type");
            spec.TradeDatePrefix = dr.GetString("trade_date_prefix");
            spec.TradeTimePrefix = dr.GetString("trade_time_prefix");
            spec.TradeDateTpl = dr.GetString("trade_date_tpl");
            spec.TradeTimeTpl = dr.GetString("trade_time_tpl");
            spec.TradeDateReverse = dr.GetInt32("trade_date_reverse");
            spec.TradeTimeReverse = dr.GetInt32("trade_time_reverse");
            spec.TradeTimeZero = dr.GetInt32("trade_time_zero");
            spec.TradeTimeZeroDefault = dr.GetString("trade_time_zero_default");
            spec.RiskAlias = dr.GetString("risk_alias");
            spec.InvalidAlias = dr.GetString("invalid_alias");
            spec.Status = dr.GetStatus("status_text");
            return spec;
        }
        /// <summary>
        /// 上传文件
        /// </summary>
        /// <returns></returns>
        public JsonResult UploadBatchTestFile()
        {
            try
            {
                var upLoadFile = Request.Form.Files["Filedata"];
                var strFileName = upLoadFile.FileName;

                var filePath = Request.GetServerMapPath(string.Format("~/Temp/{0}{1}{2}", DateTime.Now.ToString("yyyy-MM-dd-HH-mm-"), new Random().Next(99), strFileName));
                upLoadFile.SaveAs(filePath);
                var dtime = DateTime.Now;
                var dpath = "OCRBatchTest/TestFile" + dtime.ToString("yyyyMMddHHmmss") + ".zip";
                var (uploadErr, uploadFullPath, _) = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(WebConfig.Site_Upload, "OCRBatchTest", filePath);
                var downloadurl = uploadFullPath;
                if (!string.IsNullOrEmpty(filePath) && System.IO.File.Exists(filePath))
                {
                    //删除文件
                    System.IO.File.Delete(filePath);
                }
                if (string.IsNullOrEmpty(uploadErr))
                {
                    return Json(new { success = true, filePath = downloadurl, fileName = strFileName });
                }
                else
                {
                    return Json(new { success = false, err = "文件上传失败" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }
        private async Task GetFileContentAsync(string downloadUrl, string filepath)
        {
            if (downloadUrl.StartsWith("//"))
            {
                downloadUrl = $"https:{downloadUrl}";
            }
            
            var bytes = Mc.MultiMedia.OSS.Client.Core.PubUtil.GetContent(downloadUrl, AuthType.MP);
            using var stream = new MemoryStream(bytes);
            await using var fileStream = System.IO.File.Create(filepath);
            await stream.CopyToAsync(fileStream);
        }
        /// <summary>
        /// 导出批量测试AI识别明细记录
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="exportCount"></param>
        /// <returns></returns>
        public async Task<JsonResult> ExportOCRBatchTestDiscernResultList(long? TaskID, int exportCount = 200000)
        {
            long count = 0;

            count = await _OcrBatchTestDiscernResultRepo.GetCount(TaskID);
            if (count == 0)
            {
                return JsonResult(new { success = false, mess = "没有可以导出的数据" });
            }

            var vm = Json(new
            {
                MallID = TaskID,
                exportCount = exportCount
            });

            var exportExcel = new ExportExcel();
            exportExcel.UID = Identity.CMSUser.ID;
            exportExcel.MallID = 0;
            exportExcel.ExportExcelType = ExportExcelType.OCRDiscernResult;
            exportExcel.FilterExp = vm.ToString();
            exportExcel.ExportExcelStatus = ExportExcelStatus.ExportIn;
            exportExcel.ExportInTime = DateTime.Now;
            await exportExcelRepo.InsertAsync(exportExcel);


            try
            {
                var pagesize = 2000;
                var pagecount = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count) / pagesize));
                var filedt = new DataTable();
                var list = await _OcrBatchTestDiscernResultRepo.GetExportList(TaskID, pagesize, null);
                var title = "AI识别明细记录";
                if (list != null && list.Count > 0)
                {
                    //导出Excel文件
                    var dt = DateTime.Now;
                    var filePath = Request.GetServerMapPath("~/Temp/OCRBatchTestDiscernResult/" + title + dt.ToString("yyyyMMddHHmmss") + "/");

                    var tarceIDs = list.Select(x => x.TraceID).ToList();
                    var ocrBatchTestBasicList = await _OcrBatchTestBasicRepo.GetListAsync(x => x.BatchTestTaskID == TaskID.Value && tarceIDs.Contains(x.TraceID), x => new { x.TraceID, x.OcrEvaluationOrigin });
                    var tempList = ModelConverter.ConvertObject<List<OcrBatchTestDiscernResult>, List<OcrDiscernResultDetail>>(list);
                    var tempOcrBasicList = ModelConverter.ConvertObject<List<OcrBatchTestBasic>, List<OcrBasic>>(ocrBatchTestBasicList);
                    if (list.Count < pagesize)
                    {
                        var fileName = dt.ToString("yyyyMMddHHmmss") + "-[1].xlsx";

                        Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(DownExcelBLL.GetOCRDiscernResultDataTable(tempList, tempOcrBasicList), filePath, fileName);
                    }
                    else
                    {
                        var firstdt = DownExcelBLL.GetOCRDiscernResultDataTable(tempList, tempOcrBasicList);
                        filedt.Merge(firstdt);
                        var tempid = list[list.Count - 1].ID;
                        int fileindex = 1;
                        for (int i = 1; i < pagecount; i++)
                        {
                            List<OcrBatchTestDiscernResult> _list;
                            _list = await _OcrBatchTestDiscernResultRepo.GetExportList(TaskID, pagesize, tempid);
                            if (_list != null && _list.Count() > 0)
                            {
                                tempid = _list[_list.Count() - 1].ID;

                                var _tarceIDs = _list.Select(x => x.TraceID).ToList();
                                var _ocrBatchTestBasicList = await _OcrBatchTestBasicRepo.GetListAsync(x => x.BatchTestTaskID == TaskID.Value && _tarceIDs.Contains(x.TraceID), x => new { x.TraceID, x.OcrEvaluationOrigin });

                                var _tempList = ModelConverter.ConvertObject<List<OcrBatchTestDiscernResult>, List<OcrDiscernResultDetail>>(_list);
                                var _tempOcrBasicList = ModelConverter.ConvertObject<List<OcrBatchTestBasic>, List<OcrBasic>>(_ocrBatchTestBasicList);
                                var tempdt = DownExcelBLL.GetOCRDiscernResultDataTable(_tempList, _tempOcrBasicList);
                                filedt.Merge(tempdt);

                                if (filedt.Rows.Count == exportCount)
                                {
                                    string _fileName = dt.ToString("yyyyMMddHHmmss") + "-[" + fileindex + "].xlsx";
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
                            string _fileName = dt.ToString("yyyyMMddHHmmss") + "-[" + fileindex + "].xlsx";
                            Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(filedt, filePath, _fileName);
                            filedt.Clear();
                        }
                    }
                    if (System.IO.Directory.Exists(filePath) && System.IO.Directory.GetFiles(filePath, "*.xlsx").Length > 0)
                    {
                        string errStr = "";
                        bool issure = Mc.Web.Util.Zip.ZipFile(filePath, Request.GetServerMapPath("~/Temp/OCRBatchTestDiscernResult/") + title + dt.ToString("yyyyMMddHHmmss"), out errStr, title + dt.ToString("yyyyMMddHHmmss"));
                        if (!issure)
                        {
                            var itemDesc = "压缩文件出错";
                            await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportExcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));
                            return JsonResult(new { success = false, mess = "导出失败，请重试" });
                        }
                        //删除临时导出目录
                        if (System.IO.Directory.Exists(filePath)) //如果存在这个文件夹删除之 
                        {
                            System.IO.Directory.Delete(filePath, true); //删除已空文件夹                 
                        }

                        var path = Request.GetServerMapPath("~/Temp/OCRBatchTestDiscernResult/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip");
                        //var dpath = "OCRDiscernResult/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip";
                        //var isFlag = Mallcoo.Web.Upload.Lib.UpCompressBag.UploadCompressFiles(endpoint: WebConfig.SiteDomain_OSS, buketName: WebConfig.UploadFile_OSS, key: dpath, filePath: path);
                        var ossFileName = title + dt.ToString("yyyyMMddHHmmss") + ".zip";
                        var uploadUrl = WebConfig.Site_Upload;
                        //var ossUrl = WebConfig.Site_Oss;
                        var uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(uploadUrl, "OCRBatchTestDiscernResult", path);
                        if (System.IO.File.Exists(path))
                        {
                            System.IO.File.Delete(path);
                        }
                        if (string.IsNullOrEmpty(uploadResult.Item1))
                        {
                            //修改下载地址以及状态
                            await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportExcel.ID, t => t
                            .Set(x => x.ExportExcelStatus, ExportExcelStatus.ExportSuccess)
                            .Set(x => x.DownloadUrl, uploadResult.Item2 + "?alias=" + HttpUtility.UrlEncode(ossFileName)));
                            return JsonResult(new { success = true, mess = "请等待一段时间后去下载中心下载" });
                        }
                        else
                        {
                            //修改下载地址以及状态
                            await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportExcel.ID, t => t
                            .Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure)
                            .Set(x => x.Desc, "文件上传OSS失败"));
                            return JsonResult(new { success = false, mess = "导出失败，请重试" });
                        }
                        //if (isFlag)
                        //{
                        //    var downloadurl = WebConfig.DownloadUrl_OSS + dpath;
                        //    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportExcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.ExportSuccess).Set(x => x.DownloadUrl, downloadurl));
                        //    return JsonResult(new { success = true, mess = "请等待一段时间后去下载中心下载" });
                        //}
                        //else
                        //{
                        //    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportExcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, "文件上传OSS失败"));
                        //    return JsonResult(new { success = false, mess = "导出失败，请重试" });
                        //}

                    }
                    else
                    {
                        var itemDesc = "生成失败，异常原因：【服务器异常】";
                        await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportExcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));
                        return JsonResult(new { success = false, mess = "导出失败，请重试" });
                    }
                }
                else
                {
                    return JsonResult(new { success = false, mess = "导出失败，请重试" });
                }
            }
            catch (Exception ex)
            {
                await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportExcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, ex.ToString()));
                return JsonResult(new { success = false, mess = "导出失败，请重试" });
            }
        }
        #endregion
    }
}