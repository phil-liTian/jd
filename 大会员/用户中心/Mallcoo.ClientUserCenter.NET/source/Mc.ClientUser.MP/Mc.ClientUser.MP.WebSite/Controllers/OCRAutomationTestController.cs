using ICSharpCode.SharpZipLib.Zip;
using Mallcoo.PMS.Client;
using MallCoo.Framework.MongoDB;
using Mc.ClientUser.Entity.OCRTemplate;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Enum.OcrTemplate;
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
using System.Data;
using System.Net;
using System.Text;
using System.Web;
using Mc.MultiMedia.OSS.Client.Core.Enum;

namespace Mc.ClientUser.MP.WebSite.Controllers
{
    [CheckMaint("XTSCOMS")]
    public class OCRAutomationTestController : BaseController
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
        private OcrAutomationTestTaskRepo _OcrAutomationTestTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<OcrAutomationTestTaskRepo>();
            }
        }
        private OcrAutomationTestTemplateRepo _OcrAutomationTestTemplateRepo
        {
            get
            {
                return RepositoryContainer.Resolve<OcrAutomationTestTemplateRepo>();
            }
        }
        private OcrAutomationTestDiscernResultRepo _OcrAutomationTestDiscernResultRepo
        {
            get
            {
                return RepositoryContainer.Resolve<OcrAutomationTestDiscernResultRepo>();
            }
        }
        private OcrAutomationTestAmountResultRepo _OcrAutomationTestAmountResultRepo
        {
            get
            {
                return RepositoryContainer.Resolve<OcrAutomationTestAmountResultRepo>();
            }
        }
        private OcrAutomationTestAmountStatisticsRepo _OcrAutomationTestAmountStatisticsRepo
        {
            get
            {
                return RepositoryContainer.Resolve<OcrAutomationTestAmountStatisticsRepo>();
            }
        }
        private OcrAutomationTestDateResultRepo _OcrAutomationTestDateResultRepo
        {
            get
            {
                return RepositoryContainer.Resolve<OcrAutomationTestDateResultRepo>();
            }
        }
        private OcrAutomationTestDateStatisticsRepo _OcrAutomationTestDateStatisticsRepo
        {
            get
            {
                return RepositoryContainer.Resolve<OcrAutomationTestDateStatisticsRepo>();
            }
        }
        private OcrAutomationTestTimeResultRepo _OcrAutomationTestTimeResultRepo
        {
            get
            {
                return RepositoryContainer.Resolve<OcrAutomationTestTimeResultRepo>();
            }
        }
        private OcrAutomationTestTimeStatisticsRepo _OcrAutomationTestTimeStatisticsRepo
        {
            get
            {
                return RepositoryContainer.Resolve<OcrAutomationTestTimeStatisticsRepo>();
            }
        }
        #endregion
        #region 批量自动化运维测试
        public async Task<ActionResult> OCRAutomationTest(long id)
        {
            var mall = await mallRepo.GetAsync(x => x.ID == id);
            ViewBag.mallInfo = mall;
            return View();
        }
        public async Task<ActionResult> OCRAutomationTestList(long id)
        {
            var mall = await mallRepo.GetAsync(x => x.ID == id);
            ViewBag.mallInfo = mall;
            return View();
        }
        public async Task<ActionResult> OCRAutomationTestListView(long mallID, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var environmentType = WebConfig.EnvironmentType;
            var mall = await mallRepo.GetAsync(x => x.ID == mallID);
            ViewBag.mallInfo = mall;
            var list = await _OcrAutomationTestTaskRepo.GetListAsync(x => x.MallID == mallID && x.EnvironmentType == environmentType, null, sortExp: t => t.ID, sortType: SortType.Descending, pageSize, (pageIndex - 1) * pageSize);

            ViewBag.OCRAutomationTestList = list;
            var count = await _OcrAutomationTestTaskRepo.CountAsync(x => x.MallID == mallID && x.EnvironmentType == environmentType);
            ViewBag.pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            return View();
        }
        public async Task<JsonResult> GetAutomationTestDetail(long taskId)
        {
            var result = new BatchTestResultDetail();
            var automationTestTask = await _OcrAutomationTestTaskRepo.GetAsync(x => x.ID == taskId);
            var automationTestResultList = await _OcrAutomationTestDiscernResultRepo.GetListAsync(x => x.AutomationTestTaskID == taskId,
                includeFieldExp: t => new
                {
                    t.ID,
                    t.AutomationTestTaskID,
                    t.TaskStatus,
                    t.OcrShopResultType,
                    t.OcrAmountResultType,
                    t.OcrTradeDateResultType,
                    t.OcrTradeTimeResultType,
                    t.OcrSerialNoResultType
                });
            if (automationTestTask == null || !automationTestResultList.Any())
                return JsonResult(new { success = true, data = result });
            result.TemplateType = (int)automationTestTask.TemplateType;
            result.SampleRangeType = (int)automationTestTask.SampleRangeType;
            if (automationTestTask.SampleRangeType == SampleRangeType.Online)
                result.SampleRangeTypeStr = automationTestTask.SampleRangeType.GetDesc();
            else
            {
                result.SampleRangeTypeStr = automationTestTask.SampleRangeType.GetDesc();
                result.SampleFileName = automationTestTask.SampleFileName;
                result.SampleFilePath = automationTestTask.SampleFilePath;
            }
            if (automationTestTask.TemplateType == TemplateType.Online)
                result.TemplateTypeStr = automationTestTask.TemplateType.GetDesc();
            else
            {
                result.TemplateTypeStr = automationTestTask.TemplateType.GetDesc();
                result.TemplateFileName = automationTestTask.TemplateFileName;
                result.TemplateFilePath = automationTestTask.TemplateFilePath;
            }

            result.SampleCount = automationTestResultList.Count();
            result.ExecutionCount = automationTestResultList.Count(x => x.TaskStatus == QueueTaskStatus.Finished || x.TaskStatus == QueueTaskStatus.DequeueFailed);
            var fourRightCount = automationTestResultList.Count(x => x.OcrShopResultType == OcrResultType.Equal
                                                                && x.OcrAmountResultType == OcrResultType.Equal
                                                                && x.OcrTradeDateResultType == OcrResultType.Equal
                                                                && x.OcrTradeTimeResultType == OcrResultType.Equal);
            result.FourAccuracy = GetAccuracy(fourRightCount, result.SampleCount);

            var shopRightCount = automationTestResultList.Count(x => x.OcrShopResultType == OcrResultType.Equal);
            result.ShopAccuracy = GetAccuracy(shopRightCount, result.SampleCount);

            var amountRightCount = automationTestResultList.Count(x => x.OcrAmountResultType == OcrResultType.Equal);
            result.AmountAccuracy = GetAccuracy(amountRightCount, result.SampleCount);

            var datetimeRightCount = automationTestResultList.Count(x => x.OcrTradeDateResultType == OcrResultType.Equal
                                                                    && x.OcrTradeTimeResultType == OcrResultType.Equal);
            result.DatetimeAccuracy = GetAccuracy(datetimeRightCount, result.SampleCount);

            var serialNoRightCount = automationTestResultList.Count(x => x.OcrSerialNoResultType == OcrResultType.Equal);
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

        public async Task<JsonResult> OcrAutomationTestTaskSave(OcrAutomationTestTask task)
        {
            switch (task.SampleRangeType)
            {
                case SampleRangeType.Online:
                    task.TaskStatus = QueueTaskStatus.DequeueFailed;
                    task.EnvironmentType = WebConfig.EnvironmentType;
                    await _OcrAutomationTestTaskRepo.InsertAsync(task);
                    break;
                case SampleRangeType.ImportTraceID:
                    var (success, msg) = await OcrAutomationTestSampleSave(task);
                    if (!success)
                        return JsonResult(new { success = success, mess = msg });
                    break;
            }
            if (task.TemplateType == TemplateType.ImportTemplate)
                return await OcrAutomationTestTemplateSave(task);
            if (task.TemplateType == TemplateType.Online)
                return await OcrAutomationTestTemplateSaveOnline(task);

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
                }
            }
            return url;
        }
        /// <summary>
        /// 商户识别明细批量导入
        /// </summary>
        /// <returns></returns>
        private async Task<(bool success, string Msg)> OcrAutomationTestSampleSave(OcrAutomationTestTask task)
        {
            var sampleFilePath = task.SampleFilePath;
            var unFilePath = string.Empty;
            var curTime = DateTime.Now;
            var filePath = Request.GetServerMapPath(string.Format("~/Temp/{0}{1}{2}", DateTime.Now.ToString("yyyyMMddHHmmss"), new Random().Next(99), "OcrAutomationTestSample.zip"));
            try
            {
                await GetFileContentAsync(sampleFilePath, filePath);
                unFilePath = Path.GetDirectoryName(filePath) + string.Format("/{0}{1}{2}", DateTime.Now.ToString("yyyyMMddHHmmss"), new Random().Next(99), "OcrAutomationTestSample");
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
                await _OcrAutomationTestTaskRepo.InsertAsync(task);
                var specList = new List<OcrAutomationTestDiscernResult>();
                foreach (DataRow dr in dt.Rows)
                {
                    var spec = ConvertToAutomationTestDiscernResultSpec(task.SampleRangeType, dr);
                    spec.AutomationTestTaskID = task.ID;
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
                    await _OcrAutomationTestDiscernResultRepo.InsertBatchAsync(specList);
                }
                return (success: true, Msg: "");
            }
            catch (Exception e)
            {
                CleanUploadFileAndFolder(filePath, unFilePath);
                return (success: false, Msg: e.Message);
            }
        }
        private async Task<JsonResult> OcrAutomationTestTemplateSaveOnline(OcrAutomationTestTask task)
        {
            try
            {
                var list = await _OCRShopTemplateRepo.GetListAsync(x => x.MallID == task.MallID && x.Status == Status.Normal);
                var specList = new List<OcrAutomationTestTemplate>();
                foreach (var item in list)
                {
                    var spec = ModelConverter.ConvertObject<OcrShopTemplate, OcrAutomationTestTemplate>(item);
                    spec.AutomationTestTaskID = task.ID;
                    specList.Add(spec);
                }
                if (specList?.Count > 0)
                {
                    await _OcrAutomationTestTemplateRepo.InsertBatchAsync(specList);
                }
                await _OcrAutomationTestTaskRepo.UpdateOneAsync(x => x.ID == task.ID,
                 OcrAutomationTestTaskRepo.Update.Set(t => t.TaskStatus, QueueTaskStatus.Awaiting));
                return Json(new { success = true, err = "" });
            }
            catch (Exception e)
            {
                return Json(new { success = false, err = e.Message });
            }
        }
        private async Task<JsonResult> OcrAutomationTestTemplateSave(OcrAutomationTestTask task)
        {
            var templateFilePath = task.TemplateFilePath;
            var unFilePath = string.Empty;
            var curTime = DateTime.Now;
            var filePath = Request.GetServerMapPath(string.Format("~/Temp/{0}{1}{2}", DateTime.Now.ToString("yyyyMMddHHmmss"), new Random().Next(99), "OcrAutomationTestTemplate.zip"));
            try
            {
                await GetFileContentAsync(templateFilePath, filePath);
                unFilePath = Path.GetDirectoryName(filePath) + string.Format("/{0}{1}{2}", DateTime.Now.ToString("yyyyMMddHHmmss"), new Random().Next(99), "OcrAutomationTestTemplate");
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

                var specList = new List<OcrAutomationTestTemplate>();
                var addItems = new List<OcrAutomationTestTemplate>();
                foreach (DataRow dr in dt.Rows)
                {
                    var spec = ConvertToOcrAutomationTestTemplateSpec(dr);
                    spec.AutomationTestTaskID = task.ID;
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
                    await _OcrAutomationTestTemplateRepo.InsertBatchAsync(addItems);
                }

                await _OcrAutomationTestTaskRepo.UpdateOneAsync(x => x.ID == task.ID,
                  OcrAutomationTestTaskRepo.Update.Set(t => t.TaskStatus, QueueTaskStatus.Awaiting));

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
        private static OcrAutomationTestDiscernResult ConvertToAutomationTestDiscernResultSpec(SampleRangeType sampleType, DataRow dr)
        {
            var spec = new OcrAutomationTestDiscernResult();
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
        private static OcrAutomationTestTemplate ConvertToOcrAutomationTestTemplateSpec(DataRow dr)
        {
            var mallID = dr.GetInt64("market_code");
            var shopID = dr.GetInt64("out_merchant_code");
            var shopName = dr.GetString("out_merchant_name");
            var templateCode = dr.GetString("template_code");
            var spec = new OcrAutomationTestTemplate();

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
                var dpath = "OCRAutomationTest/TestFile" + dtime.ToString("yyyyMMddHHmmss") + ".zip";
                var (uploadErr, uploadFullPath, _) = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(WebConfig.Site_Upload, "OCRAutomationTest", filePath);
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
        public async Task<JsonResult> ExportOcrTemplateAutoMation(long mallId, long taskId, int exportType, int exportCount = 200000)
        {
            var exportExcelID = 0L;
            try
            {
                switch (exportType)
                {
                    case 2:
                        var amountResultCount = await _OcrAutomationTestAmountResultRepo.GetCount(taskId);
                        var amountStatisticsCount = await _OcrAutomationTestAmountStatisticsRepo.GetCount(taskId);
                        if (amountResultCount == 0 && amountStatisticsCount == 0)
                            return JsonResult(new { success = false, mess = "没有可以导出的数据" });
                        exportExcelID = await InsertExportExcel(mallId);
                        var amountResult = await _OcrAutomationTestAmountResultRepo.GetExportList(taskId, int.MaxValue, null);
                        var amountStatistics = await _OcrAutomationTestAmountStatisticsRepo.GetExportList(taskId, int.MaxValue, null);
                        return await ExportOcrTemplateAutoMationFile(amountResult, amountStatistics, exportType, exportExcelID);
                    case 3:
                        var dateResultCount = await _OcrAutomationTestDateResultRepo.GetCount(taskId);
                        var dateStatisticsCount = await _OcrAutomationTestDateStatisticsRepo.GetCount(taskId);
                        if (dateResultCount == 0 && dateStatisticsCount == 0)
                            return JsonResult(new { success = false, mess = "没有可以导出的数据" });
                        exportExcelID = await InsertExportExcel(mallId);
                        var dateResult = await _OcrAutomationTestDateResultRepo.GetExportList(taskId, int.MaxValue, null);
                        var dateStatistics = await _OcrAutomationTestDateStatisticsRepo.GetExportList(taskId, int.MaxValue, null);
                        return await ExportOcrTemplateAutoMationFile(dateResult, dateStatistics, exportType, exportExcelID);
                    case 4:
                        var timeResultCount = await _OcrAutomationTestTimeResultRepo.GetCount(taskId);
                        var timeStatisticsCount = await _OcrAutomationTestTimeStatisticsRepo.GetCount(taskId);
                        if (timeResultCount == 0 && timeStatisticsCount == 0)
                            return JsonResult(new { success = false, mess = "没有可以导出的数据" });
                        exportExcelID = await InsertExportExcel(mallId);
                        var timeResult = await _OcrAutomationTestTimeResultRepo.GetExportList(taskId, int.MaxValue, null);
                        var timeStatistics = await _OcrAutomationTestTimeStatisticsRepo.GetExportList(taskId, int.MaxValue, null);
                        return await ExportOcrTemplateAutoMationFile(timeResult, timeStatistics, exportType, exportExcelID);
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
                    var amountList1 = new List<OcrAutomationTestAmountResult>();
                    var amountList2 = new List<OcrAutomationTestAmountStatistics>();
                    foreach (var item in list1)
                    {
                        object temp = item;
                        amountList1.Add((OcrAutomationTestAmountResult)temp);
                    }
                    foreach (var item in list2)
                    {
                        object temp = item;
                        amountList2.Add((OcrAutomationTestAmountStatistics)temp);
                    }
                    var tempAmountResultList = ModelConverter.ConvertObject<List<OcrAutomationTestAmountResult>, List<OcrShopAutomationAmountResult>>(amountList1);
                    var tempAmountList = ModelConverter.ConvertObject<List<OcrAutomationTestAmountStatistics>, List<ExportOcrShopAutomationStatistics>>(amountList2);
                    var amountTable1 = DownExcelBLL.GetOCRShopAmountResultTable(tempAmountResultList);
                    var amountTable2 = DownExcelBLL.GetOcrAutomationStatisticsTable(tempAmountList);
                    dic_dt.Add("金额结果集", amountTable1);
                    dic_dt.Add("金额中间数据集", amountTable2);
                    break;
                case 3:
                    title = "自动化运维商户数据";
                    var dateList1 = new List<OcrAutomationTestDateResult>();
                    var dateList2 = new List<OcrAutomationTestDateStatistics>();
                    foreach (var item in list1)
                    {
                        object temp = item;
                        dateList1.Add((OcrAutomationTestDateResult)temp);
                    }
                    foreach (var item in list2)
                    {
                        object temp = item;
                        dateList2.Add((OcrAutomationTestDateStatistics)temp);
                    }
                    var tempDateResultList = ModelConverter.ConvertObject<List<OcrAutomationTestDateResult>, List<OcrShopAutomationDateResult>>(dateList1);
                    var tempDateList = ModelConverter.ConvertObject<List<OcrAutomationTestDateStatistics>, List<ExportOcrShopAutomationStatistics>>(dateList2);
                    var dateTable1 = DownExcelBLL.GetOCRShopDateResultTable(tempDateResultList);
                    var dateTable2 = DownExcelBLL.GetOcrAutomationStatisticsTable(tempDateList, exportType);
                    dic_dt.Add("日期结果集", dateTable1);
                    dic_dt.Add("日期中间数据集", dateTable2);
                    break;
                case 4:
                    title = "自动化运维商户数据";
                    var timeList1 = new List<OcrAutomationTestTimeResult>();
                    var timeList2 = new List<OcrAutomationTestTimeStatistics>();
                    foreach (var item in list1)
                    {
                        object temp = item;
                        timeList1.Add((OcrAutomationTestTimeResult)temp);
                    }
                    foreach (var item in list2)
                    {
                        object temp = item;
                        timeList2.Add((OcrAutomationTestTimeStatistics)temp);
                    }
                    var tempTimeResultList = ModelConverter.ConvertObject<List<OcrAutomationTestTimeResult>, List<OcrShopAutomationTimeResult>>(timeList1);
                    var tempTimeList = ModelConverter.ConvertObject<List<OcrAutomationTestTimeStatistics>, List<ExportOcrShopAutomationStatistics>>(timeList2);
                    var timeTable1 = DownExcelBLL.GetOCRShopTimeResultTable(tempTimeResultList);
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
                var filePath = Request.GetServerMapPath("~/Temp/AutomationTest/" + title + dt.ToString("yyyyMMddHHmmss") + "/");
                var fileName = dt.ToString("yyyyMMddHHmmss") + "-[1].xlsx";
                var tempPath = filePath.TrimEnd('\\') + "\\" + fileName;
                Mc.Web.Util.ExcelHelper.ExportExcel_SXSSFWB(dic_dt, tempPath);
                if (System.IO.Directory.Exists(filePath) && System.IO.Directory.GetFiles(filePath, "*.xlsx").Length > 0)
                {
                    string errStr = "";
                    bool issure = Mc.Web.Util.Zip.ZipFile(filePath, Request.GetServerMapPath("~/Temp/AutomationTest/") + title + dt.ToString("yyyyMMddHHmmss"), out errStr, title + dt.ToString("yyyyMMddHHmmss"));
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

                    var path = Request.GetServerMapPath("~/Temp/AutomationTest/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip");
                    //var dpath = "AutomationTest/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip";
                    //var isFlag = Mallcoo.Web.Upload.Lib.UpCompressBag.UploadCompressFiles(endpoint: WebConfig.SiteDomain_OSS, buketName: WebConfig.UploadFile_OSS, key: dpath, filePath: path);
                    var ossFileName = title + dt.ToString("yyyyMMddHHmmss") + ".zip";
                    var uploadUrl = WebConfig.Site_Upload;
                    //var ossUrl = WebConfig.Site_Oss;
                    var uploadResult = Mc.MultiMedia.Upload.Client.Core.PubUtil.UpLoadFile(uploadUrl, "AutomationTest", path);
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
        private async Task<long> InsertExportExcel(long mallId)
        {
            var exportExcel = new ExportExcel();
            var vm = Json(new
            {
                MallID = mallId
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
        #endregion
    }
}