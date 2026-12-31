using Gma.QrCodeNet.Encoding;
using Mallcoo.LiteApp.Code;
using Mallcoo.LiteApp.Service.ContractModel;
using Mallcoo.LiteApp.Service.ContractModel.DTO;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.MP.Repository;
using Mc.Mall.MP.WebSite.Controllers;
using Mc.Mall.MP.WebSite.Filters;
using Mc.Mall.MP.WebSite.Util;
using Mc.Mall.Service.ContractModel;
using Mc.OPService.ContractModel;
using Mc.Mall.MP.WebSite.Areas.PQR.Models;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Text;
using Mc.Mall.Enum.PQRCode;
using System.Threading;
using System.Management.Automation;

namespace Mc.Mall.MP.WebSite.Areas.PQR.Controllers
{
    public class PQRCodeController : BaseController
    {
        private PQRSceneRepo Respository
        {
            get
            {
                return RepositoryContainer.Resolve<PQRSceneRepo>();
            }
        }

        private PQRCodeRepo CodeRespository
        {

            get
            {
                return RepositoryContainer.Resolve<PQRCodeRepo>();
            }
        }

        private PQRLocationRepo locationRepository => RepositoryContainer.Resolve<PQRLocationRepo>();
        private PQRLocationLogRepo locationLogRepository => RepositoryContainer.Resolve<PQRLocationLogRepo>();
        private PQRScanRecordRepo scanRecordRepository => RepositoryContainer.Resolve<PQRScanRecordRepo>();
        private ExportExcelRepo exportExcelRepo = MongoDB.Repository.RepositoryContainer.Resolve<ExportExcelRepo>();

        /// <summary>
        /// 场景页面
        /// </summary>
        /// <param name="mallID">商场编号</param>
        /// <returns>场景首页</returns>
        [CheckPermission(PermissionList.PQRSceneList)]
        public ActionResult PQRSceneList(long? mallID, string its = "0")
        {
            try
            {
                ViewData["WeApp"] = false;
                //出参小程序名称Name，小程序AppID，小程序版本号Version
                APIResponse<List<WxMiniAppModel>> result = Mallcoo.LiteApp.API.Client.LiteAppServiceClient.GetInstance.AcquireWxMiniAppList(new GetWxMiniAppRequest
                {
                    MallID = mallID.Value
                });
                if (result.Code == ApiReponseCode.Success && result.Data != null && result.Data.Count > 0)
                {
                    ViewData["WeApp"] = true;
                }
            }
            catch { }

            ViewData["MallId"] = mallID;
            ViewData["its"] = its;
            return View();
        }

        /// <summary>
        /// 获取场景列表
        /// </summary>
        /// <param name="mallId">商场编号</param>
        /// <param name="pageIndex">页码</param>
        /// <param name="pageSize">每一页的行数</param>
        /// <param name="jsfunc">分页js</param>
        /// <param name="keyword">搜索关键字</param>
        /// <param name="businessType">业务类型</param>
        /// <returns>场景列表</returns>
        [CheckPermission(PermissionList.PQRSceneList)]
        public async Task<PartialViewResult> PQRSceneListView(long mallId, int pageIndex, int pageSize, string jsfunc, string keyword, PQRBusinessType? businessType)
        {
            var result = Respository.GetList(mallId, pageIndex, pageSize, keyword, businessType, Status.Normal);
            var count = Respository.GetCount(mallId, keyword, businessType, Status.Normal);
            await Task.WhenAll(result, count);
            var locList = await locationRepository.GetList(mallId, result.Result.Select(x => x.ID).ToList());

            ViewData["BusinessType"] = businessType;
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count.Result, jsfunc + "({0})");
            ViewBag.LocList = locList;
            var list = result.Result.ToList();
            list.ForEach(n =>
            {
                if (n.MessageContent == null)
                {
                    n.MessageContent = new PQRMessageContent();
                }
                if (n.TemplateMessage == null)
                {
                    n.TemplateMessage = new PQRTemplateMessage();
                }
            });
            return PartialView("~/Areas/PQR/Views/PQRCode/PQRSceneListView.cshtml", list);
        }


        /// <summary>
        /// 获取场景列表
        /// </summary>
        /// <param name="mallId">商场编号</param>
        /// <param name="pageIndex">页码</param>
        /// <param name="pageSize">每一页的行数</param>
        /// <param name="jsfunc">分页js</param>
        /// <param name="keyword">搜索关键字</param>
        /// <param name="businessType">业务类型</param>
        /// <returns>场景列表</returns>
        [CheckPermission(PermissionList.PQRSceneList)]
        public async Task<PartialViewResult> PQRLocationListView(long mallId, string sceneId, string location, int pageIndex, int pageSize, string jsfunc)
        {
            var result = locationRepository.GetList(mallId, sceneId, location, pageIndex, pageSize);
            var count = locationRepository.GetCount(mallId, sceneId, location);
            await Task.WhenAll(result, count);

            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count.Result, jsfunc + "({0})");

            return PartialView("~/Areas/PQR/Views/PQRCode/PQRLocationListView.cshtml", result.Result);
        }

        /// <summary>
        /// 编辑场景
        /// </summary>
        /// <param name="mallID">商场</param>
        /// <param name="_its">业务类型[从团购、活动跳转来的都为4]</param>
        /// <param name="sceneId">场景</param>
        /// <param name="activityId">活动</param>
        /// <param name="activityName">活动名称</param>
        /// <param name="activityEndTime">活动开始时间</param>
        /// <param name="activityStartTime">活动结束时间</param>
        /// <param name="activityType">活动类型</param>
        /// <returns>场景编辑页面</returns>
        [CheckPermission(PermissionList.PQRSceneEdit)]
        public async Task<ActionResult> PQRSceneEdit(long mallID, int _its, string sceneId, long? activityId,
            string activityName, DateTime? activityEndTime, DateTime? activityStartTime, ActivityType? activityType)
        {
            return await PQRSceneEditV3(mallID, _its, sceneId, activityId, activityName, activityEndTime, activityStartTime, activityType);

            //PQRScene result = null;
            //if (!string.IsNullOrWhiteSpace(sceneId))
            //{
            //    result = await Respository.GetAsync(sceneId);
            //}
            //if (string.IsNullOrWhiteSpace(sceneId) && activityId.HasValue)//增加业务
            //{
            //    result = new PQRScene { ActivityID = activityId, ActivityName = activityName, ActivityEndTime = activityEndTime, ActivityStartTime = activityStartTime, ActivityType = activityType };
            //}

            //ViewData["BussinessType"] = _its;
            //return View("~/Areas/PQR/Views/PQRCode/PQRSceneEdit.cshtml", result ?? new PQRScene());
        }

        /// <summary>
        /// 保存场景
        /// </summary>
        /// <param name="postData">要保存的数据</param>
        /// <returns>操作结果</returns>
        [CheckPermission(PermissionList.PQRSceneEdit)]
        public async Task<JsonResult> SavePQRScene(string postData)
        {
            try
            {
                var model = JsonConvert.DeserializeObject<PQRScene>(postData);

                var locationList = model.LocationList.Select(t => CommonBLL.RemoveSpecialCharacter(t)).Where(t => !string.IsNullOrWhiteSpace(t)).ToList();
                if (!locationList.Any())
                {
                    return Json(new { success = false, message = "没有输入投放点或者输入的投放点中只包含特殊字符" });
                }

                if (string.IsNullOrWhiteSpace(model.ID))
                {
                    var result = new PQRScene
                    {
                        Creator = Identity.CMSUser.Name,
                        CreatorID = Identity.CMSUser.ID,
                        Updator = Identity.CMSUser.Name,
                        UpdatorID = Identity.CMSUser.ID,
                        MallID = model.MallID,
                        MallName = model.MallName,
                        Scene = model.Scene,
                        BusinessType = model.BusinessType,
                        Desc = model.Desc,
                        ReplyContent = model.ReplyContent,
                        LocationList = locationList,
                        ReplyTitle = model.ReplyTitle,
                        ReplyPhoto = model.ReplyPhoto,
                        ReplyType = string.IsNullOrWhiteSpace(model.ReplyPhoto) ? ReplyType.Text : ReplyType.RichText,
                        ShopIDList = model.ShopIDList,
                        Status = Status.Normal,
                        URL = model.URL,
                        Remarks = model.Remarks,

                        ActivityID = model.ActivityID,
                        ActivityName = model.ActivityName,
                        ActivityStartTime = model.ActivityStartTime,
                        ActivityEndTime = model.ActivityEndTime,
                        ActivityType = model.ActivityType
                    };

                    await Respository.InsertAsync(result);
                }
                else
                {
                    var orginModel = await Respository.GetAsync(model.ID);
                    orginModel.ReplyTitle = model.ReplyTitle;
                    orginModel.ReplyContent = model.ReplyContent;
                    orginModel.ReplyPhoto = model.ReplyPhoto;
                    orginModel.LocationList = locationList;
                    orginModel.UpdateTime = DateTime.Now;
                    orginModel.UpdatorID = Identity.CMSUser.ID;
                    orginModel.Updator = Identity.CMSUser.Name;
                    orginModel.ReplyType = string.IsNullOrWhiteSpace(model.ReplyPhoto) ? ReplyType.Text : ReplyType.RichText;
                    orginModel.ShopIDList = model.ShopIDList;
                    orginModel.URL = model.URL;
                    orginModel.Remarks = model.Remarks;
                    orginModel.BusinessType = model.BusinessType;

                    orginModel.ActivityID = model.ActivityID;
                    orginModel.ActivityName = model.ActivityName;
                    orginModel.ActivityStartTime = model.ActivityStartTime;
                    orginModel.ActivityEndTime = model.ActivityEndTime;
                    orginModel.ActivityType = model.ActivityType;
                    await Respository.UpdateOneAsync(t => t.ID == orginModel.ID, orginModel);
                }

                return Json(new { success = true });
            }
            catch (Exception e)
            {
                return Json(new { success = false, message = e.Message });
            }
        }

        /// <summary>
        /// 删除场景
        /// </summary>
        /// <param name="mallId">商场</param>
        /// <param name="sceneId">场景</param>
        /// <returns>删除结果</returns>
        [CheckPermission(PermissionList.PQRSceneEdit)]
        public async Task<JsonResult> Remove(long mallId, string sceneId)
        {
            try
            {
                var scene = await Respository.GetAsync(sceneId);
                scene.Status = Status.Deleted;
                await Respository.UpdateOneAsync(t => t.ID == scene.ID, scene);

                return Json(new { success = true });
            }
            catch (Exception)
            {
                return Json(new { success = false });
            }
        }


        /// <summary>
        /// 为场景下载二维码
        /// </summary>
        /// <param name="sceneId">场景</param>
        /// <param name="width">二维码图片的宽度</param>
        /// <returns>生成结果，成功:true， 失败:false</returns>
        public async Task<ActionResult> DownLoadPQRCode(string sceneId, int width)
        {
            var scene = await Respository.GetAsync(sceneId);

            if (scene == null || scene.LocationList == null || !scene.LocationList.Any())
            {
                CommonBLL.GotoError(1, "场景不存在或者没有投放点");
                return null;
            }

            var mallId = Identity.MallID;
            try
            {
                var request = new WxQrRequest
                {
                    MallID = mallId,
                    isTemp = false,
                    num = scene.LocationList.Count,
                    qbt = OPService.Enum.QrBusinessType.QRPublish
                };

                var res = OPService.Client.APIClient.GetInstance.GetWxQrList(request, 10000);
                if (res == null || res.Code != OPService.Code.CodeEnum.Success || res.Data == null)
                {
                    CommonBLL.GotoError(1, "二维码生成失败:" + res.Message);
                    return null;
                }

                var directory = Server.MapPath(string.Format("~/pqrcode/{0}_{1}", Identity.CMSUser.ID, mallId));
                CreateDirectory(directory);

                var createTime = DateTime.Now;
                foreach (var item in res.Data)
                {
                    var code = new PQRCode
                    {
                        MallID = mallId,
                        MallName = Identity.MallName,
                        SceneID = sceneId,
                        PQRID = item.QrID,
                        Url = item.QrString,
                        Width = width,
                        Height = width,
                        BatchNumber = createTime.Ticks,
                        Location = scene.LocationList[res.Data.IndexOf(item)]
                    };
                    await CodeRespository.InsertAsync(code);

                    var codePhotoName = string.Format("{0}\\{1}_{2}.png", directory, scene.Scene, scene.LocationList[res.Data.IndexOf(item)]);
                    SaveFile(item.QrString, codePhotoName, new Point(width, width), ErrorCorrectionLevel.M);
                }

                var zipFileName = string.Format("{0}\\{1}.zip", directory, string.Format("{0}{1}", scene.Scene, width));
                string err = "";
                Web.Util.Zip.ZipFile(directory, zipFileName, out err);

                if (!string.IsNullOrWhiteSpace(err))
                {
                    CommonBLL.GotoError(1, string.Format("二维码压缩失败，{0}", err));
                    return null;
                }

                //删除生成的图片
                foreach (var file in Directory.GetFileSystemEntries(directory))
                {
                    var lastFix = file.Substring(file.LastIndexOf(".") + 1, 3);
                    if (!lastFix.Equals("zip"))
                    {
                        System.IO.File.Delete(file);
                    }
                }
                return File(zipFileName, "application/x-zip-compressed", string.Format("{0}{1}", scene.Scene, width) + ".zip");
            }
            catch (Exception e)
            {
                CommonBLL.GotoError(1, "二维码下载失败，" + e.Message + e.StackTrace);
                return null;
            }
        }

        /// <summary>
        /// 导出投放点/人员名单
        /// </summary>
        /// <param name="mallId">商场编号</param>
        /// <param name="sceneId">场景编号</param>
        /// <returns></returns>
        public async Task<FileResult> ExportLocationList(long mallId, string sceneId)
        {
            try
            {
                var scene = await Respository.GetAsync(sceneId);
                if (scene == null || scene.LocationList == null || !scene.LocationList.Any())
                {
                    CommonBLL.GotoError(1, "场景不存在或者没有投放点");
                    return null;
                }

                var workbook = new XSSFWorkbook();
                var sheet = workbook.CreateSheet("投放点-人员名单");
                var headerRow = sheet.CreateRow(0);
                headerRow.CreateCell(0).SetCellValue("投放点/人员名单");

                foreach (var item in scene.LocationList)
                {
                    var dataRow = sheet.CreateRow(scene.LocationList.IndexOf(item) + 1);
                    dataRow.CreateCell(0).SetCellValue(item);
                }

                using (var stream = new MemoryStream())
                {
                    workbook.Write(stream);
                    string fileName = scene.Scene + "_投放点(人员名单)" + "_" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + ".xlsx";
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                CommonBLL.GotoError(1, "投放点导出失败，" + ex.Message);
                return null;
            }
        }

        /// <summary>
        /// 编辑页面导出输入的投放点
        /// </summary>
        /// <returns></returns>
        public FileResult ExportInputedLocation()
        {
            try
            {
                if (HttpContext.Request.Cookies["sceneName"] == null || HttpContext.Request.Cookies["locationList"] == null)
                {
                    CommonBLL.GotoError(1, "场景不存在或者没有投放点");
                    return null;
                }

                var scenaName = HttpContext.Request.Cookies["sceneName"].Value;

                var list = Server.UrlDecode(HttpContext.Request.Cookies["locationList"].Value).Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries).ToList();

                var workbook = new XSSFWorkbook();
                var sheet = workbook.CreateSheet("投放点-人员名单");
                var headerRow = sheet.CreateRow(0);
                headerRow.CreateCell(0).SetCellValue("投放点/人员名单");

                foreach (var item in list)
                {
                    var dataRow = sheet.CreateRow(list.IndexOf(item) + 1);
                    dataRow.CreateCell(0).SetCellValue(item);
                }

                using (var stream = new MemoryStream())
                {
                    workbook.Write(stream);
                    string fileName = string.Format("{0}_投放点(人员名单)_{1}.xlsx", scenaName, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                CommonBLL.GotoError(1, "投放点导出失败，" + ex.Message);
                return null;
            }
        }

        /// <summary>
        /// 批量上传
        /// </summary>
        /// <returns></returns>
        public JsonResult Upload()
        {
            try
            {
                var result = new List<string>();
                var upLoadFile = Request.Files["Filedata"];
                if (upLoadFile == null)
                    return Json(new { IsSuccess = false, err = "未找到要导出的文件" }, JsonRequestBehavior.AllowGet);

                var file = Server.MapPath(string.Format("~/Temp/{0}{1}{2}", DateTime.Now.ToString("yyyy-MM-dd-HH-mm-"), new Random().Next(99), upLoadFile.FileName));
                upLoadFile.SaveAs(file);
                using (var fs = new FileStream(file, FileMode.Open, FileAccess.Read))
                {
                    var xssfworkbook = new XSSFWorkbook(fs);
                    var sheet = xssfworkbook.GetSheetAt(0);

                    if (sheet.LastRowNum == 0)
                    {
                        DeleteFile(file);
                        return Json(new { IsSuccess = false, err = "上传的excel中没有数据" }, JsonRequestBehavior.AllowGet);
                    }

                    for (int i = sheet.FirstRowNum + 1; i <= sheet.LastRowNum; i++)
                    {
                        if (sheet.GetRow(i) == null || string.IsNullOrWhiteSpace(sheet.GetRow(i).GetCell(0).ToString()))
                        {
                            DeleteFile(file);
                            return Json(new { IsSuccess = false, err = "上传的数据中有空行" }, JsonRequestBehavior.AllowGet);
                        }

                        if (result.Contains(sheet.GetRow(i).GetCell(0).ToString()))
                        {
                            DeleteFile(file);
                            return Json(new { IsSuccess = false, err = "上传的数据中有重复数据" }, JsonRequestBehavior.AllowGet);
                        }
                        result.Add(sheet.GetRow(i).GetCell(0).ToString());
                    }
                }

                DeleteFile(file);

                return Json(new { IsSuccess = true, data = JsonConvert.SerializeObject(result.ToArray()) }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { IsSuccess = false, err = "上传失败，请下载最新模板重试", message = string.Format("{0}-{1}", ex.Message, ex.StackTrace) }, JsonRequestBehavior.AllowGet);
            }
        }

        private void DeleteFile(string filePath)
        {
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }
        }

        /// <summary>
        /// 获取二维码的维度（长，宽）
        /// </summary>
        /// <returns>二维码的维度</returns>
        public static List<Tuple<string, double, string>> GetData()
        {
            return new List<Tuple<string, double, string>>
            {
                new Tuple<string, double, string>("8cm", 258, "0.5m"),
                 new Tuple<string, double, string>("12cm", 344, "0.8m"),
                 new Tuple<string, double, string>("15cm", 430, "1m"),
                 new Tuple<string, double, string>("30cm", 860, "1.5m"),
                 new Tuple<string, double, string>("50cm", 1280, "2.5m")
            };
        }

        /// <summary>
        /// 获取小程序二维码的维度（长，宽）
        /// </summary>
        /// <returns>二维码的维度</returns>
        public static List<Tuple<string, double, string>> GetWeAppData()
        {
            return new List<Tuple<string, double, string>>
            {
                 new Tuple<string, double, string>("9cm", 280, "0.5m"),
                 new Tuple<string, double, string>("12cm", 344, "0.8m"),
                 new Tuple<string, double, string>("15cm", 430, "1m"),
                 new Tuple<string, double, string>("30cm", 860, "1.5m"),
                 new Tuple<string, double, string>("50cm", 1280, "2.5m")
            };
        }

        private static void SaveFile(string qrContent, string fileName, Point? point = default(Point?), ErrorCorrectionLevel level = ErrorCorrectionLevel.H)
        {
            using (MemoryStream strem = Web.Util.QRCode.CreateQrStream(qrContent, point, level))
            {
                using (var fs = new FileStream(fileName, FileMode.OpenOrCreate))
                {
                    BinaryWriter w = new BinaryWriter(fs);
                    w.Write(strem.ToArray());
                }
            }
        }

        private static void CreateDirectory(string directory)
        {
            if (Directory.Exists(directory))
            {
                foreach (var item in Directory.GetFileSystemEntries(directory))
                {
                    System.IO.File.Delete(item);
                }
            }
            else
            {
                Directory.CreateDirectory(directory);
            }
        }

        #region V2版

        /// <summary>
        /// 获取投放点变更记录视图
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="sceneID"></param>
        /// <param name="keyword"></param>
        /// <param name="jsfunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<PartialViewResult> PQRLocationLogListView(long mallID, string sceneID, string keyword, string jsfunc, int pageIndex = 1, int pageSize = 10)
        {
            //var log = new PQRLocationLog { SceneID= "59004df5697ef7c614777d48",Scene= "test2",LocationID=1,LocationOld= "high歌", Location="high唱ktv",MallID=10008,UpdateTime=DateTime.Now,Updator="mc_zh" };
            //await locationLogRepository.InsertAsync(log);
            var result = locationLogRepository.GetList(mallID, sceneID, keyword, pageIndex, pageSize);
            var count = locationLogRepository.GetCount(mallID, sceneID, keyword);
            await Task.WhenAll(result, count);

            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count.Result, jsfunc + "({0})");
            return PartialView("~/Areas/PQR/Views/PQRCode/PQRLocationLogListView.cshtml", result.Result);
        }

        /// <summary>
        /// 编辑场景
        /// </summary>
        /// <param name="mallID">商场</param>
        /// <param name="_its">业务类型[从团购、活动跳转来的都为4]</param>
        /// <param name="sceneID">场景</param>
        /// <param name="activityId">活动</param>
        /// <param name="activityName">活动名称</param>
        /// <param name="activityEndTime">活动开始时间</param>
        /// <param name="activityStartTime">活动结束时间</param>
        /// <param name="activityType">活动类型</param>
        /// <returns>场景编辑页面</returns>
        //[CheckPermission(PermissionList.PQRSceneEdit)]
        public async Task<ActionResult> PQRSceneEditV2(long mallID, int _its, string sceneID, long? activityId,
            string activityName, DateTime? activityEndTime, DateTime? activityStartTime, ActivityType? activityType)
        {
            PQRScene result = null;
            if (!string.IsNullOrWhiteSpace(sceneID))
            {
                result = await Respository.GetAsync(sceneID);
                ViewData["Locations"] = await locationRepository.GetList(mallID, sceneID);
            }
            if (string.IsNullOrWhiteSpace(sceneID) && activityId.HasValue)//增加业务
            {
                result = new PQRScene { ActivityID = activityId, ActivityName = activityName, ActivityEndTime = activityEndTime, ActivityStartTime = activityStartTime, ActivityType = activityType };
            }

            ViewData["BussinessType"] = _its;
            return View("~/Areas/PQR/Views/PQRCode/PQRSceneEditV2.cshtml", result ?? new PQRScene());
        }

        public async Task<ActionResult> PQRSceneEditV3(long mallID, int _its, string sceneID, long? activityId,
        string activityName, DateTime? activityEndTime, DateTime? activityStartTime, ActivityType? activityType)
        {
            PQRScene result = null;
            if (!string.IsNullOrWhiteSpace(sceneID))
            {
                result = await Respository.GetAsync(sceneID);
                ViewData["Locations"] = await locationRepository.GetList(mallID, sceneID);
            }
            if (string.IsNullOrWhiteSpace(sceneID) && activityId.HasValue)//增加业务
            {
                result = new PQRScene { ActivityID = activityId, ActivityName = activityName, ActivityEndTime = activityEndTime, ActivityStartTime = activityStartTime, ActivityType = activityType };
            }

            ViewData["BussinessType"] = _its;
            try
            {
                //出参小程序名称Name，小程序AppID，小程序版本号Version
                APIResponse<List<WxMiniAppModel>> weAppResult = Mallcoo.LiteApp.API.Client.LiteAppServiceClient.GetInstance.AcquireWxMiniAppList(new GetWxMiniAppRequest
                {
                    MallID = mallID,
                    IsPublish = true,
                });
                if (weAppResult.Code == ApiReponseCode.Success)
                {
                    //WxMiniAppModel thirdWeApp = new WxMiniAppModel();
                    //thirdWeApp.AppID = "-100";
                    //thirdWeApp.Name = "第三方小程序";
                    //weAppResult.Data.Insert(weAppResult.Data.Count, thirdWeApp);

                    ViewData["weAppData"] = weAppResult.Data;
                }
            }
            catch { }
            return View("~/Areas/PQR/Views/PQRCode/PQRSceneEditV3.cshtml", result ?? new PQRScene());
        }


        public string Test1(string name)
        {
            return CommonBLL.CheckString(name) ? "t" : "f";
        }

        /// <summary>
        /// 保存场景
        /// </summary>
        /// <param name="postData">要保存的数据</param>
        /// <returns>操作结果</returns>
        [CheckPermission(PermissionList.PQRSceneEdit)]
        public async Task<JsonResult> SavePQRSceneV2(string postData, List<PQRLocation> locationData)
        {
            try
            {
                //List<PQRLocation> l = new List<PQRLocation>
                //{
                //    new PQRLocation { ID=7,Location="high歌22"},
                //    new PQRLocation { ID=8,Location="high歌33"},
                //    new PQRLocation { ID=0,Location="测试5"},
                //    new PQRLocation { ID=0,Location="测试6"},
                //};
                //var ld = JsonConvert.SerializeObject(l);
                //var locationModels = JsonConvert.DeserializeObject<List<PQRLocation>>(ld);

                var model = JsonConvert.DeserializeObject<PQRScene>(postData);

                //if (string.IsNullOrEmpty(locationData))
                //    return Json(new { success = false, message = "没有输入投放点或者输入的投放点中只包含特殊字符" });

                //var locationModels = JsonConvert.DeserializeObject<List<PQRLocation>>(locationData);

                //var locationList = model.LocationList.Select(t => CommonBLL.RemoveSpecialCharacter(t)).Where(t => !string.IsNullOrWhiteSpace(t)).ToList();
                //if (!locationList.Any())
                //{
                //    return Json(new { success = false, message = "没有输入投放点或者输入的投放点中只包含特殊字符" });
                //}

                if (string.IsNullOrWhiteSpace(model.ID))
                {
                    var sceneModel = new PQRScene
                    {
                        Creator = Identity.CMSUser.Name,
                        CreatorID = Identity.CMSUser.ID,
                        Updator = Identity.CMSUser.Name,
                        UpdatorID = Identity.CMSUser.ID,
                        MallID = model.MallID,
                        MallName = model.MallName,
                        Scene = model.Scene,
                        BusinessType = model.BusinessType,
                        Desc = model.Desc,
                        ReplyContent = model.ReplyContent,
                        //LocationList = locationList,
                        ReplyTitle = model.ReplyTitle,
                        ReplyPhoto = model.ReplyPhoto,
                        ReplyType = string.IsNullOrWhiteSpace(model.ReplyPhoto) ? ReplyType.Text : ReplyType.RichText,
                        //ShopIDList = model.ShopIDList,
                        Status = Status.Normal,
                        URL = model.URL,
                        Remarks = model.Remarks,

                        ActivityID = model.ActivityID,
                        ActivityName = model.ActivityName,
                        ActivityStartTime = model.ActivityStartTime,
                        ActivityEndTime = model.ActivityEndTime,
                        ActivityType = model.ActivityType
                    };
                    if (sceneModel.BusinessType == PQRBusinessType.Shop)
                        sceneModel.ShopIDList = locationData.Select(x => x.ID).ToList();

                    await Respository.InsertAsync(sceneModel);

                    foreach (var loc in locationData)
                    {
                        loc.SceneID = sceneModel.ID;
                        loc.Scene = sceneModel.Scene;
                        loc.BusinessType = sceneModel.BusinessType;
                        if (sceneModel.BusinessType == PQRBusinessType.Shop)
                            loc.ShopID = loc.ID;
                        loc.MallID = model.MallID;
                        loc.MallName = model.MallName;
                        loc.Creator = Identity.CMSUser.Name;
                        loc.CreatorID = Identity.CMSUser.ID;
                        loc.Updator = Identity.CMSUser.Name;
                        loc.UpdatorID = Identity.CMSUser.ID;
                        await locationRepository.InsertAsync(loc);
                        loc.TransferUrl = string.Format(WebConfig.PQRTransferUrl, model.MallID, model.MallID, loc.ID);
                        await locationRepository.UpdateUrl(loc);
                    }
                }
                else
                {
                    var entity = await Respository.GetAsync(model.ID);
                    entity.ReplyTitle = model.ReplyTitle;
                    entity.ReplyContent = model.ReplyContent;
                    entity.ReplyPhoto = model.ReplyPhoto;
                    //orginModel.LocationList = locationList;
                    entity.UpdateTime = DateTime.Now;
                    entity.UpdatorID = Identity.CMSUser.ID;
                    entity.Updator = Identity.CMSUser.Name;
                    entity.ReplyType = string.IsNullOrWhiteSpace(model.ReplyPhoto) ? ReplyType.Text : ReplyType.RichText;
                    //entity.ShopIDList = model.ShopIDList;
                    entity.URL = model.URL;
                    entity.Remarks = model.Remarks;
                    entity.BusinessType = model.BusinessType;
                    if (entity.BusinessType == PQRBusinessType.Shop)
                        entity.ShopIDList = locationData.Select(x => x.ID).ToList();

                    entity.ActivityID = model.ActivityID;
                    entity.ActivityName = model.ActivityName;
                    entity.ActivityStartTime = model.ActivityStartTime;
                    entity.ActivityEndTime = model.ActivityEndTime;
                    entity.ActivityType = model.ActivityType;
                    await Respository.UpdateOneAsync(t => t.ID == entity.ID, entity);

                    foreach (var loc in locationData)
                    {
                        if (loc.ID > 0)
                        {
                            if (entity.BusinessType == PQRBusinessType.Shop)
                            {
                                //var entityLoction = await locationRepository.GetAsync(x => x.Location == loc.Location && x.MallID == entity.MallID && x.SceneID == entity.ID);
                                var entityLoction = await locationRepository.GetAsync(x => x.ShopID == loc.ID && x.MallID == entity.MallID && x.SceneID == entity.ID);
                                if (entityLoction == null)
                                {
                                    loc.SceneID = entity.ID;
                                    loc.Scene = entity.Scene;
                                    loc.BusinessType = entity.BusinessType;
                                    loc.ShopID = loc.ID;
                                    loc.MallID = model.MallID;
                                    loc.MallName = model.MallName;
                                    loc.Creator = Identity.CMSUser.Name;
                                    loc.CreatorID = Identity.CMSUser.ID;
                                    loc.Updator = Identity.CMSUser.Name;
                                    loc.UpdatorID = Identity.CMSUser.ID;
                                    await locationRepository.InsertAsync(loc);
                                    loc.TransferUrl = string.Format(WebConfig.PQRTransferUrl, model.MallID, model.MallID, loc.ID); ;
                                    await locationRepository.UpdateUrl(loc);
                                }
                                else
                                {
                                    var locationLogModel = new PQRLocationLog();
                                    locationLogModel.Location = loc.Location;
                                    locationLogModel.LocationOld = entityLoction.Location;

                                    entityLoction.Location = loc.Location;
                                    entityLoction.Updator = Identity.CMSUser.Name;
                                    entityLoction.UpdatorID = Identity.CMSUser.ID;
                                    entityLoction.UpdateTime = DateTime.Now;
                                    await locationRepository.Update(entityLoction);

                                    if (!locationLogModel.Location.Equals(locationLogModel.LocationOld))
                                    {
                                        locationLogModel.LocationID = loc.ID;
                                        locationLogModel.SceneID = entity.ID;
                                        locationLogModel.Scene = entity.Scene;
                                        locationLogModel.MallID = entity.MallID;
                                        locationLogModel.UpdateTime = DateTime.Now;
                                        locationLogModel.UpdatorID = Identity.CMSUser.ID;
                                        locationLogModel.Updator = Identity.CMSUser.Name;
                                        await locationLogRepository.InsertAsync(locationLogModel);
                                    }
                                }
                            }
                            else
                            {
                                var entityLoction = await locationRepository.GetAsync(x => x.ID == loc.ID);
                                if (entityLoction != null)
                                {
                                    var locationLogModel = new PQRLocationLog();
                                    locationLogModel.Location = loc.Location;
                                    locationLogModel.LocationOld = entityLoction.Location;

                                    entityLoction.Location = loc.Location;
                                    entityLoction.Updator = Identity.CMSUser.Name;
                                    entityLoction.UpdatorID = Identity.CMSUser.ID;
                                    entityLoction.UpdateTime = DateTime.Now;
                                    await locationRepository.Update(entityLoction);

                                    if (!locationLogModel.Location.Equals(locationLogModel.LocationOld))
                                    {
                                        locationLogModel.LocationID = loc.ID;
                                        locationLogModel.SceneID = entity.ID;
                                        locationLogModel.Scene = entity.Scene;
                                        locationLogModel.MallID = entity.MallID;
                                        locationLogModel.UpdateTime = DateTime.Now;
                                        locationLogModel.UpdatorID = Identity.CMSUser.ID;
                                        locationLogModel.Updator = Identity.CMSUser.Name;
                                        await locationLogRepository.InsertAsync(locationLogModel);
                                    }
                                }
                            }
                        }
                        else
                        {
                            loc.SceneID = entity.ID;
                            loc.Scene = entity.Scene;
                            loc.BusinessType = entity.BusinessType;
                            loc.MallID = model.MallID;
                            loc.MallName = model.MallName;
                            loc.Creator = Identity.CMSUser.Name;
                            loc.CreatorID = Identity.CMSUser.ID;
                            loc.Updator = Identity.CMSUser.Name;
                            loc.UpdatorID = Identity.CMSUser.ID;
                            await locationRepository.InsertAsync(loc);
                            loc.TransferUrl = string.Format(WebConfig.PQRTransferUrl, model.MallID, model.MallID, loc.ID);
                            await locationRepository.UpdateUrl(loc);
                        }
                    }
                }

                return Json(new { success = true });
            }
            catch (Exception e)
            {
                return Json(new { success = false, message = e.Message });
            }
        }

        [CheckPermission(PermissionList.PQRSceneEdit)]
        public async Task<JsonResult> SavePQRSceneV3(string postData, List<PQRLocation> locationData, string sysfunctionData, string ThirdAppID)
        {
            try
            {

                var model = JsonConvert.DeserializeObject<PQRScene>(postData);
                long? sysfResID = null;
                var sysfuncModel = new SysfunctionResModel();
                if (!string.IsNullOrEmpty(sysfunctionData))
                {
                    UpdateSysfunctionResRequest sysRequest = new UpdateSysfunctionResRequest();
                    List<SysfunctionResModel> updateList = new List<SysfunctionResModel>();
                    sysfuncModel = JsonConvert.DeserializeObject<SysfunctionResModel>(sysfunctionData, settings);
                    updateList.Add(sysfuncModel);
                    sysRequest.UpdateList = updateList;
                    var sysRes = Client.APIClient.GetInstance.UpdateSysfunctionRes(sysRequest);
                    if (sysRes.Code != 1)
                        return Json(new { success = false, err = "跳转连接获取失败" });
                    sysfResID = sysRes.Data[0];
                    //var urlResult = Client.APIClient.GetInstance.GetSysfunctionUrl(new Service.ContractModel.GetSysfunctionUrlRequest()
                    //{
                    //    MallID = model.MallID,
                    //    SysfunctionResID = sysRes.Data[0]
                    //});
                    //if (urlResult.Code == (int)Code.CodeEnum.Success)
                    //{
                    //    sysfuncModel.Url = $"pages/index/index?q={HttpUtility.UrlEncode(urlResult.Data.Url)}";
                    //}
                }

                if (string.IsNullOrWhiteSpace(model.ID))
                {
                    var sceneModel = new PQRScene
                    {
                        Creator = Identity.CMSUser.Name,
                        CreatorID = Identity.CMSUser.ID,
                        Updator = Identity.CMSUser.Name,
                        UpdatorID = Identity.CMSUser.ID,
                        MallID = model.MallID,
                        MallName = model.MallName,
                        Scene = model.Scene,
                        BusinessType = model.BusinessType,
                        OpenModeType = model.OpenModeType,
                        Desc = model.Desc,
                        ReplyContent = model.ReplyContent,
                        ReplyTitle = model.ReplyTitle,
                        ReplyPhoto = model.ReplyPhoto,
                        ReplyType = model.ReplyType,
                        Status = Status.Normal,

                        Remarks = model.Remarks,
                        ArticleRefID = model.ArticleRefID,//新增了的
                        ActivityID = model.ActivityID,
                        ActivityName = model.ActivityName,
                        ActivityStartTime = model.ActivityStartTime,
                        ActivityEndTime = model.ActivityEndTime,
                        ActivityType = model.ActivityType,
                        WeAppType = model.WeAppID == "-100" ? 1 : 0,
                        SysfunctionResID = sysfResID,
                        URL = model.WeAppID == "-100" || model.OpenModeType == OpenModeType.Message ? model.URL : sysfuncModel.Url,
                        WeAppID = model.WeAppID == "-100" ? ThirdAppID : model.WeAppID,
                        WeAppName = model.WeAppName,
                    };
                    if (sceneModel.BusinessType == PQRBusinessType.Shop)
                        sceneModel.ShopIDList = locationData.Select(x => x.ID).ToList();

                    await Respository.InsertAsync(sceneModel);

                    foreach (var loc in locationData)
                    {
                        loc.SceneID = sceneModel.ID;
                        loc.Scene = sceneModel.Scene;
                        loc.BusinessType = sceneModel.BusinessType;
                        if (sceneModel.BusinessType == PQRBusinessType.Shop)
                            loc.ShopID = loc.ID;
                        loc.MallID = model.MallID;
                        loc.MallName = model.MallName;
                        loc.Creator = Identity.CMSUser.Name;
                        loc.CreatorID = Identity.CMSUser.ID;
                        loc.Updator = Identity.CMSUser.Name;
                        loc.UpdatorID = Identity.CMSUser.ID;
                        await locationRepository.InsertAsync(loc);
                        loc.TransferUrl = string.Format(WebConfig.PQRTransferUrl, model.MallID, model.MallID, loc.ID);
                        await locationRepository.UpdateUrl(loc);
                    }
                }
                else
                {
                    var entity = await Respository.GetAsync(model.ID);
                    entity.ReplyTitle = model.ReplyTitle;
                    entity.ReplyContent = model.ReplyContent;
                    entity.ReplyPhoto = model.ReplyPhoto;
                    entity.UpdateTime = DateTime.Now;
                    entity.UpdatorID = Identity.CMSUser.ID;
                    entity.Updator = Identity.CMSUser.Name;
                    entity.ReplyType = model.ReplyType;

                    entity.Remarks = model.Remarks;
                    entity.ArticleRefID = model.ArticleRefID;//新增了的
                    entity.BusinessType = model.BusinessType;
                    var isModifideOpenType = model.OpenModeType == OpenModeType.Message && entity.OpenModeType == OpenModeType.MiniProgram;
                    entity.OpenModeType = model.OpenModeType;
                    if (entity.BusinessType == PQRBusinessType.Shop)
                        entity.ShopIDList = locationData.Select(x => x.ID).ToList();
                    if (isModifideOpenType)
                    {
                        entity.QrCodeStatus = 0;
                    }
                    entity.ActivityID = model.ActivityID;
                    entity.ActivityName = model.ActivityName;
                    entity.ActivityStartTime = model.ActivityStartTime;
                    entity.ActivityEndTime = model.ActivityEndTime;
                    entity.ActivityType = model.ActivityType;

                    entity.WeAppType = model.WeAppID == "-100" ? 1 : 0;
                    entity.SysfunctionResID = sysfResID;
                    entity.URL = model.WeAppID == "-100" || model.OpenModeType == OpenModeType.Message ? model.URL : sysfuncModel.Url;
                    entity.WeAppID = model.WeAppID == "-100" ? ThirdAppID : model.WeAppID;
                    entity.WeAppName = model.WeAppName;
                    await Respository.UpdateOneAsync(t => t.ID == entity.ID, entity);
                    var locationIdList = new List<long>();
                    foreach (var loc in locationData)
                    {
                        if (loc.ID > 0)
                        {
                           
                            if (entity.BusinessType == PQRBusinessType.Shop)
                            {
                                var entityLoction = await locationRepository.GetAsync(x => x.ShopID == loc.ID && x.MallID == entity.MallID && x.SceneID == entity.ID);
                                if (entityLoction == null)
                                {
                                    loc.SceneID = entity.ID;
                                    loc.Scene = entity.Scene;
                                    loc.BusinessType = entity.BusinessType;
                                    loc.ShopID = loc.ID;
                                    loc.MallID = model.MallID;
                                    loc.MallName = model.MallName;
                                    loc.Creator = Identity.CMSUser.Name;
                                    loc.CreatorID = Identity.CMSUser.ID;
                                    loc.Updator = Identity.CMSUser.Name;
                                    loc.UpdatorID = Identity.CMSUser.ID;
                                    await locationRepository.InsertAsync(loc);
                                    loc.TransferUrl = string.Format(WebConfig.PQRTransferUrl, model.MallID, model.MallID, loc.ID);
                                    await locationRepository.UpdateUrl(loc);
                                    locationIdList.Add(loc.ID);
                                }
                                else
                                {
                                    var locationLogModel = new PQRLocationLog();
                                    locationLogModel.Location = loc.Location;
                                    locationLogModel.LocationOld = entityLoction.Location;

                                    entityLoction.Location = loc.Location;
                                    entityLoction.Updator = Identity.CMSUser.Name;
                                    entityLoction.UpdatorID = Identity.CMSUser.ID;
                                    entityLoction.UpdateTime = DateTime.Now;
                                    await locationRepository.Update(entityLoction);
                                    locationIdList.Add(entityLoction.ID);
                                    if (!locationLogModel.Location.Equals(locationLogModel.LocationOld))
                                    {
                                        locationLogModel.LocationID = loc.ID;
                                        locationLogModel.SceneID = entity.ID;
                                        locationLogModel.Scene = entity.Scene;
                                        locationLogModel.MallID = entity.MallID;
                                        locationLogModel.UpdateTime = DateTime.Now;
                                        locationLogModel.UpdatorID = Identity.CMSUser.ID;
                                        locationLogModel.Updator = Identity.CMSUser.Name;
                                        await locationLogRepository.InsertAsync(locationLogModel);
                                    }
                                }
                            }
                            else
                            {
                                locationIdList.Add(loc.ID);
                                var entityLoction = await locationRepository.GetAsync(x => x.ID == loc.ID);
                                if (entityLoction != null)
                                {
                                    var locationLogModel = new PQRLocationLog();
                                    locationLogModel.Location = loc.Location;
                                    locationLogModel.LocationOld = entityLoction.Location;

                                    entityLoction.Location = loc.Location;
                                    entityLoction.Updator = Identity.CMSUser.Name;
                                    entityLoction.UpdatorID = Identity.CMSUser.ID;
                                    entityLoction.UpdateTime = DateTime.Now;
                                    await locationRepository.Update(entityLoction);

                                    if (!locationLogModel.Location.Equals(locationLogModel.LocationOld))
                                    {
                                        locationLogModel.LocationID = loc.ID;
                                        locationLogModel.SceneID = entity.ID;
                                        locationLogModel.Scene = entity.Scene;
                                        locationLogModel.MallID = entity.MallID;
                                        locationLogModel.UpdateTime = DateTime.Now;
                                        locationLogModel.UpdatorID = Identity.CMSUser.ID;
                                        locationLogModel.Updator = Identity.CMSUser.Name;
                                        await locationLogRepository.InsertAsync(locationLogModel);
                                    }
                                }
                            }


                        }
                        else
                        {
                            loc.SceneID = entity.ID;
                            loc.Scene = entity.Scene;
                            loc.BusinessType = entity.BusinessType;
                            loc.MallID = model.MallID;
                            loc.MallName = model.MallName;
                            loc.Creator = Identity.CMSUser.Name;
                            loc.CreatorID = Identity.CMSUser.ID;
                            loc.Updator = Identity.CMSUser.Name;
                            loc.UpdatorID = Identity.CMSUser.ID;
                            await locationRepository.InsertAsync(loc);
                            loc.TransferUrl = string.Format(WebConfig.PQRTransferUrl, model.MallID, model.MallID, loc.ID);
                            await locationRepository.UpdateUrl(loc);
                        }
                    }
                    if (isModifideOpenType)
                    {
                        var pqrCodeList = await CodeRespository.GetListAsync(x => x.MallID == entity.MallID && locationIdList.Contains(x.LocationID));
                        foreach (var item in pqrCodeList)
                        {
                            OPServiceClient.GetInstance.QrCodeJumpDelete(entity.WeAppID, entity.MallID, item.Url);
                            await CodeRespository.UpdateOneAsync(n => n.ID == item.ID, t => t.Set(x => x.CodeStatus, 0));
                        }
                    }
                }

                return Json(new { success = true });
            }
            catch (Exception e)
            {
                return Json(new { success = false, message = e.Message });
            }
        }


        /// <summary>
        /// 获取投放点集合
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="sceneID"></param>
        /// <returns></returns>
        public async Task<ActionResult> GetLocationList(long mallID, string sceneID)
        {
            //var loc = new PQRLocation { SceneID = "59004df5697ef7c614777d48", Scene = "test2", Location = "high歌2", MallID = 10008, Version = 2, Creator = "mc_zh" };
            //await locationRepository.InsertAsync(loc);
            //var loc = new PQRLocation { SceneID = "59004df5697ef7c614777d48", Scene = "test2", Location = "奔跑吧", MallID = 10008, Version = 2, Creator = "mc_zh" };
            //await locationRepository.InsertAsync(loc);
            var list = await locationRepository.GetList(mallID, sceneID);
            return JsonResult(new { d = list });
        }

        /// <summary>
        /// 为场景下载二维码
        /// </summary>
        /// <param name="sceneID">场景</param>
        /// <param name="width">二维码图片的宽度</param>
        /// <param name="addLogo">添加logo</param>
        /// <param name="locationIds">投放点ids</param>
        /// <returns>生成结果，成功:true， 失败:false</returns>
        public async Task<ActionResult> DownLoadPQRCodeV2(string sceneID, int width, bool addLogo, string locationIds)
        {
            var mallID = Identity.MallID;

            var scene = await Respository.GetAsync(sceneID);
            var locations = await locationRepository.GetList(mallID, sceneID);
            if (string.IsNullOrEmpty(locationIds) || scene == null || locations == null || locations.Count == 0)
            {
                CommonBLL.GotoError(msg: "场景不存在或者没有投放点");
                return null;
            }

            var locationIdList = locationIds.Split(',').Select(x => long.Parse(x)).ToList();
            var allExists = locationIdList.Except(locations.Select(x => x.ID));
            if (allExists.Count() > 0)
            {
                CommonBLL.GotoError(msg: "投放点已变更，请刷新页面");
                return null;
            }

            try
            {
                var directory = Server.MapPath(string.Format("~/pqrcode/{0}_{1}", Identity.CMSUser.ID, mallID));
                CreateDirectory(directory);

                var mall = await Task.FromResult(new SharedRepository.MallRepo().Get(mallID));

                var pqrCodeList = await CodeRespository.GetListAsync(x => x.MallID == mallID && locationIdList.Contains(x.LocationID));
                if (pqrCodeList.Any())
                {
                    #region 已存在
                    var oList = pqrCodeList.Where(x => locationIdList.Contains(x.LocationID)).ToList();
                    if (oList.Any())
                    {
                        foreach (var item in oList)
                        {
                            var curloc = locations.Find(x => x.ID == item.LocationID);
                            curloc.Location = CommonBLL.RemoveSpecialCharacter(curloc.Location);
                            //var codePhotoName = string.Format("{0}\\{1}_{2}.png", directory, scene.Scene, item.Location);
                            //SaveFile(item.Url, codePhotoName, new Point(width, width), ErrorCorrectionLevel.M);
                            //locationIdList.Remove(item.LocationID);

                            var codePhotoPath = string.Format("{0}\\{1}_{2}.png", directory, scene.Scene, curloc.Location);
                            if (!addLogo || string.IsNullOrEmpty(mall.Logo))
                            {
                                SaveFile(item.Url, codePhotoPath, new Point(width, width), ErrorCorrectionLevel.M);
                            }
                            else
                            {
                                SaveFileV2(item.Url, codePhotoPath, Mc.Web.Util.ImageUtility.GetPhotoByUrl(mall.Logo), codePhotoPath, new Point(width, width), ErrorCorrectionLevel.M);
                            }
                            locationIdList.Remove(item.LocationID);
                        }
                    }
                    #endregion
                }
                if (locationIdList.Count > 0)
                {
                    var request = new WxQrRequest
                    {
                        MallID = mallID,
                        isTemp = false,
                        num = locationIdList.Count,
                        qbt = OPService.Enum.QrBusinessType.QRPublish
                    };
                    var res = OPService.Client.APIClient.GetInstance.GetWxQrList(request, 10000);
                    if (res == null || res.Code != OPService.Code.CodeEnum.Success || res.Data == null)
                    {
                        CommonBLL.GotoError(1, "二维码生成失败:" + res.Message);
                        return null;
                    }

                    var createTime = DateTime.Now;
                    int i = 0;
                    foreach (var item in res.Data)
                    {
                        var code = new PQRCode
                        {
                            MallID = mallID,
                            MallName = Identity.MallName,
                            SceneID = sceneID,
                            PQRID = item.QrID,
                            Url = item.QrString,
                            Width = width,
                            Height = width,
                            BatchNumber = createTime.Ticks,
                            Location = locations.Find(x => x.ID == locationIdList[i]).Location,
                            LocationID = locationIdList[i],
                            Version = locations.Find(x => x.ID == locationIdList[i]).Version,
                        };
                        await CodeRespository.InsertAsync(code);

                        code.Location = CommonBLL.RemoveSpecialCharacter(code.Location);
                        var codePhotoPath = string.Format("{0}\\{1}_{2}.png", directory, scene.Scene, code.Location);
                        if (!addLogo || string.IsNullOrEmpty(mall.Logo))
                        {
                            SaveFile(item.QrString, codePhotoPath, new Point(width, width), ErrorCorrectionLevel.M);
                        }
                        else
                        {
                            SaveFileV2(item.QrString, codePhotoPath, Mc.Web.Util.ImageUtility.GetPhotoByUrl(mall.Logo), codePhotoPath, new Point(width, width), ErrorCorrectionLevel.M);
                        }
                        i++;
                    }
                }

                var zipFileName = string.Format("{0}\\{1}.zip", directory, string.Format("{0}{1}", scene.Scene, width));
                string err = "";
                Web.Util.Zip.ZipFile(directory, zipFileName, out err);

                if (!string.IsNullOrWhiteSpace(err))
                {
                    CommonBLL.GotoError(1, string.Format("二维码压缩失败，{0}", err));
                    return null;
                }

                //删除生成的图片
                foreach (var file in Directory.GetFileSystemEntries(directory))
                {
                    var lastFix = file.Substring(file.LastIndexOf(".") + 1, 3);
                    if (!lastFix.Equals("zip"))
                    {
                        System.IO.File.Delete(file);
                    }
                }
                return File(zipFileName, "application/x-zip-compressed", string.Format("{0}{1}", scene.Scene, width) + ".zip");
            }
            catch (Exception e)
            {
                CommonBLL.GotoError(1, "二维码下载失败，" + e.Message + e.StackTrace);
                return null;
            }
        }

        /// <summary>
        /// 为场景下载二维码（分批次请求微信）
        /// </summary>
        /// <param name="sceneID">场景</param>
        /// <param name="width">二维码图片的宽度</param>
        /// <param name="addLogo">添加logo</param>
        /// <param name="locationIds">投放点ids</param>
        /// <returns>生成结果，成功:true， 失败:false</returns>
        public async Task<ActionResult> DownLoadPQRCodeV3(string sceneID, int width, bool addLogo, string locationIds)
        {
            var mallID = Identity.MallID;

            var scene = await Respository.GetAsync(sceneID);
            var locations = await locationRepository.GetList(mallID, sceneID);
            if (string.IsNullOrEmpty(locationIds) || scene == null || locations == null || locations.Count == 0)
            {
                CommonBLL.GotoError(msg: "场景不存在或者没有投放点");
                return null;
            }

            var locationIdList = locationIds.Split(',').Select(x => long.Parse(x)).ToList();
            var allExists = locationIdList.Except(locations.Select(x => x.ID));
            if (allExists.Count() > 0)
            {
                CommonBLL.GotoError(msg: "投放点已变更，请刷新页面");
                return null;
            }
            var filter = new { mallID = mallID, sceneID = sceneID, width = width, addLogo = addLogo, locationIds = locationIds };

            ExportExcel exportexcel = new ExportExcel();
            exportexcel.UID = Identity.CMSUser.ID;
            exportexcel.MallID = mallID;
            exportexcel.ExportType = 905;
            exportexcel.FilterExp = JsonConvert.SerializeObject(filter);
            exportexcel.ExportExcelStatus = ExportExcelStatus.ExportIn;
            exportexcel.ExportInTime = DateTime.Now;
            await exportExcelRepo.InsertAsync(exportexcel);
            var task = Task.Run(async () =>
              {
                  try
                  {
                      var directory = Server.MapPath(string.Format("~/pqrcode/{0}_{1}", Identity.CMSUser.ID, mallID));
                      CreateDirectory(directory);

                      var mall = await Task.FromResult(new SharedRepository.MallRepo().Get(mallID));

                      var pqrCodeList = await CodeRespository.GetListAsync(x => x.MallID == mallID && locationIdList.Contains(x.LocationID));
                      if (pqrCodeList.Any())
                      {
                          #region 已存在
                          var oList = pqrCodeList.Where(x => locationIdList.Contains(x.LocationID)).ToList();
                          if (oList.Any())
                          {
                              foreach (var item in oList)
                              {
                                  var curloc = locations.Find(x => x.ID == item.LocationID);
                                  curloc.Location = CommonBLL.RemoveSpecialCharacter(curloc.Location);
                                  //var codePhotoName = string.Format("{0}\\{1}_{2}.png", directory, scene.Scene, item.Location);
                                  //SaveFile(item.Url, codePhotoName, new Point(width, width), ErrorCorrectionLevel.M);
                                  //locationIdList.Remove(item.LocationID);

                                  var codePhotoPath = string.Format("{0}\\{1}_{2}.png", directory, scene.Scene, curloc.Location);
                                  if (!addLogo || string.IsNullOrEmpty(mall.Logo))
                                  {
                                      SaveFile(item.Url, codePhotoPath, new Point(width, width), ErrorCorrectionLevel.M);
                                  }
                                  else
                                  {
                                      SaveFileV2(item.Url, codePhotoPath, Mc.Web.Util.ImageUtility.GetPhotoByUrl(mall.Logo), codePhotoPath, new Point(width, width), ErrorCorrectionLevel.M);
                                  }
                                  locationIdList.Remove(item.LocationID);
                              }
                          }
                          foreach (var n in oList)
                          {
                              if (n.Width == 0 || n.Height == 0)
                              {
                                  n.Width = width;
                                  n.Height = width;
                                  await CodeRespository.UpdateOneAsync(m => n.ID == m.ID, n);
                              }
                          }
                          #endregion
                      }
                      if (locationIdList.Count > 0 && scene.OpenModeType == Enum.PQRCode.OpenModeType.Message)
                      {
                          int pageSize = WebConfig.WxQrRequestCount;
                          int totalPageNum = (locationIdList.Count - 1) / pageSize + 1;
                          //请求三次失败跳出,500ms间隔；
                          int tryNum = 0;
                          for (int j = 0; j < totalPageNum; j++)
                          {
                              int tryInterval = 500;
                              int num = pageSize;
                              if (j == totalPageNum - 1)
                              {
                                  num = locationIdList.Count - pageSize * (totalPageNum - 1);
                              }
                              var request = new WxQrRequest
                              {
                                  MallID = mallID,
                                  isTemp = false,
                                  num = num,
                                  qbt = OPService.Enum.QrBusinessType.QRPublish
                              };

                              var res = OPService.Client.APIClient.GetInstance.GetWxQrList(request, 10000);
                              if (res == null || res.Code != OPService.Code.CodeEnum.Success || res.Data == null)
                              {
                                  if (tryNum == 3)
                                  {
                                      var itemDesc = "二维码生成失败："+res?.Message;
                                      await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));
                                      return;
                                  }
                                  tryNum++;
                                  j--;
                                  System.Threading.Thread.Sleep(tryInterval);
                                  continue;
                              }

                              var createTime = DateTime.Now;
                              int i = 0;
                              var subLocationIdList = locationIdList.Skip(pageSize * j).Take(num).ToList();
                              foreach (var item in res.Data)
                              {
                                  var code = new PQRCode
                                  {
                                      MallID = mallID,
                                      MallName = Identity.MallName,
                                      SceneID = sceneID,
                                      PQRID = item.QrID,
                                      Url = item.QrString,
                                      Width = width,
                                      Height = width,
                                      BatchNumber = createTime.Ticks,
                                      Location = locations.Find(x => x.ID == subLocationIdList[i]).Location,
                                      LocationID = subLocationIdList[i],
                                      Version = locations.Find(x => x.ID == subLocationIdList[i]).Version,
                                  };
                                  await CodeRespository.InsertAsync(code);

                                  code.Location = CommonBLL.RemoveSpecialCharacter(code.Location);
                                  var codePhotoPath = string.Format("{0}\\{1}_{2}.png", directory, scene.Scene, code.Location);
                                  if (!addLogo || string.IsNullOrEmpty(mall.Logo))
                                  {
                                      SaveFile(item.QrString, codePhotoPath, new Point(width, width), ErrorCorrectionLevel.M);
                                  }
                                  else
                                  {
                                      SaveFileV2(item.QrString, codePhotoPath, Mc.Web.Util.ImageUtility.GetPhotoByUrl(mall.Logo), codePhotoPath, new Point(width, width), ErrorCorrectionLevel.M);
                                  }
                                  i++;
                              }
                          }


                      }

                      var zipFileName = string.Format("{0}\\{1}.zip", directory, string.Format("{0}{1}", scene.Scene, width));
                      string err = "";
                      Web.Util.Zip.ZipFile(directory, zipFileName, out err);

                      if (!string.IsNullOrWhiteSpace(err))
                      {
                          var itemDesc = string.Format("二维码压缩失败，{0}", err);
                          await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));

                          return;
                      }

                      //删除生成的图片
                      foreach (var file in Directory.GetFileSystemEntries(directory))
                      {
                          var lastFix = file.Substring(file.LastIndexOf(".") + 1, 3);
                          if (!lastFix.Equals("zip"))
                          {
                              System.IO.File.Delete(file);
                          }
                      }
                      var dt = DateTime.Now;
                      var path = zipFileName;
                      var ossFileName = string.Format("{0}{1}", scene.Scene, width) + dt.ToString("yyyyMMddHHmmss") + ".zip";
                      var uploadUrl = WebConfig.Site_Upload;
                      var uploadResult = Mc.MultiMedia.Upload.Client.FW.PubUtil.UpLoadFile(uploadUrl, "PQRCode", path);
                      if (System.IO.File.Exists(path))
                      {
                          System.IO.File.Delete(path);
                      }
                      if (string.IsNullOrEmpty(uploadResult.Item1))
                      {
                          //修改下载地址以及状态
                          await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.ExportSuccess).Set(x => x.DownloadUrl, uploadResult.Item2 + "?alias=" + HttpUtility.UrlEncode(ossFileName)));
                      }
                      else
                      {
                          //修改下载地址以及状态
                          await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, "文件上传OSS失败"));
                      }
                  }
                  catch (Exception e)
                  {
                      var itemDesc = "二维码下载失败，" + e.Message;
                      await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));
                      //return null;
                  }
              });
            return JsonResult(new { success = true, mess = "稍后查看下载结果" });
        }


        public async Task<ActionResult> PublicPQRCode(string sceneID)
        {
            var sence = await Respository.GetAsync(n => n.ID == sceneID);
            if (sence == null)
            {
                return JsonResult(new { success = false, mess = "场景不存在" });
            }
            var mallID = sence.MallID;
            var locations = await locationRepository.GetList(mallID, sceneID);
            var locationIdList = locations.Select(n => n.ID).ToList();
            var pqrCodeList = await CodeRespository.GetListAsync(x => x.MallID == mallID && locationIdList.Contains(x.LocationID));
            var notDownloadCodeIDList = locationIdList.Where(m => !pqrCodeList.Select(n => n.LocationID).ToList().Contains(m)).ToList();
            string downloadErrMsg = "";
            StringBuilder errMsg = new StringBuilder();
            if (notDownloadCodeIDList.Count > 0)
            {
                int pageSize = WebConfig.WxQrRequestCount;
                int totalPageNum = (notDownloadCodeIDList.Count - 1) / pageSize + 1;
                for (int j = 0; j < totalPageNum; j++)
                {
                    int num = pageSize;
                    if (j == totalPageNum - 1)
                    {
                        num = notDownloadCodeIDList.Count - pageSize * (totalPageNum - 1);
                    }
                    var request = new WxQrRequest
                    {
                        MallID = mallID,
                        isTemp = false,
                        num = num,
                        qbt = OPService.Enum.QrBusinessType.QRPublish
                    };

                    var res = OPService.Client.APIClient.GetInstance.GetWxQrList(request, 10000);
                    if (res == null || res.Code != OPService.Code.CodeEnum.Success || res.Data == null)
                    {
                        downloadErrMsg = "生成二维码失败:" + res?.Message ?? "";
                        Thread.Sleep(500);
                        continue;
                    }
                    var createTime = DateTime.Now;
                    int i = 0;
                    var subLocationIdList = notDownloadCodeIDList.Skip(pageSize * j).Take(num).ToList();
                    List<PQRCode> codeList = new List<PQRCode>();
                    foreach (var item in res.Data)
                    {
                        var code = new PQRCode
                        {
                            MallID = mallID,
                            MallName = Identity.MallName,
                            SceneID = sceneID,
                            PQRID = item.QrID,
                            Url = item.QrString,
                            BatchNumber = createTime.Ticks,
                            Location = locations.Find(x => x.ID == subLocationIdList[i]).Location,
                            LocationID = subLocationIdList[i],
                            Version = locations.Find(x => x.ID == subLocationIdList[i]).Version,
                        };
                        codeList.Add(code);
                        i++;
                    }
                    await CodeRespository.InsertBatchAsync(codeList);
                    var str = await QrCodeHandle(codeList, sence);
                    errMsg.Append(str);
                }
            }
            var errstr = await QrCodeHandle(pqrCodeList.Where(n => n.CodeStatus < 2).ToList(), sence);
            errMsg.Append(errstr);
            if (string.IsNullOrWhiteSpace(errMsg.ToString()) && string.IsNullOrEmpty(downloadErrMsg))
            {
                sence.QrCodeStatus = 2;
                await Respository.UpdateOneAsync(x => x.ID == sceneID, sence);
                return JsonResult(new { success = true, message = "启动成功" });
            }
            else
            {
                //部分成功
                if (pqrCodeList.Exists(n => n.CodeStatus == 2))
                {
                    sence.QrCodeStatus = 1;
                    await Respository.UpdateOneAsync(x => x.ID == sceneID, sence);
                }
                var message = !string.IsNullOrEmpty(downloadErrMsg) ? downloadErrMsg : "发布失败：错误原因投放点:(" + errMsg.ToString().Remove(errMsg.Length - 1, 1) + ")发布二维码失败";
                return JsonResult(new { success = false, message = message });
            }
        }
        private async Task<string> QrCodeHandle(List<PQRCode> pqrCodeList, PQRScene sence)
        {
            StringBuilder errMsg = new StringBuilder();
            foreach (var qRCode in pqrCodeList)
            {
                var request = new WeixinQrCodeJumpAddRequest
                {
                    MallID = sence.MallID,
                    Path = sence.WeAppType == 0 ? "pages/index/index" : sence.URL,
                    AppId = sence.WeAppID,
                    Prefix = qRCode.Url,
                    Is_edit = qRCode.CodeStatus
                };
                var res = await OPService.Client.APIClient.GetInstance.QrCodeJumpAddAsync(request);
                if (res != null && res.Code == OPService.Code.CodeEnum.Success)
                {
                    qRCode.CodeStatus = 1;
                    var publishRequest = new WeixinQrCodeJumpPublishRequest
                    {
                        MallID = sence.MallID,
                        Prefix = qRCode.Url
                    };
                    var result = await OPService.Client.APIClient.GetInstance.QrCodeJumpPublishAsync(publishRequest);
                    if (result != null && result.Code == OPService.Code.CodeEnum.Success)
                    {

                        qRCode.CodeStatus = 2;
                    }
                    else
                    {
                        errMsg.Append(qRCode.Location + ",");
                        qRCode.CodeMessage = result?.Message ?? "系统错误";
                    }
                }
                else
                {
                    if (res?.Message.Contains("错误代码：85071") ?? false)
                    {
                        qRCode.CodeStatus = 1;
                    }
                    errMsg.Append(qRCode.Location + ",");
                    qRCode.CodeMessage = res?.Message ?? "系统错误";
                }
                await CodeRespository.UpdateOneAsync(x => x.ID == qRCode.ID, qRCode);
            }
            return errMsg.ToString();
        }

        private static void SaveFileV2(string qrContent, string filePath, string logoUrl, string saveFileUrl, Point? point = default(Point?), ErrorCorrectionLevel level = ErrorCorrectionLevel.H)
        {
            Bitmap bitmap = Web.Util.QRCodeHelper.Create(qrContent, point.Value.X);
            bitmap.Save(filePath, System.Drawing.Imaging.ImageFormat.Png);

            //string filename = DateTime.Now.ToFileTime().ToString();
            //string saveFileUrl = string.Format(@"{0}\{1}.png", directory, filename);

            Image image = Web.Util.ImageUtility.GetImage(logoUrl);
            Bitmap headerBitmap = new Bitmap(image);
            Bitmap mergeQrImg = Web.Util.QRCodeHelper.MergeQrImg(bitmap, headerBitmap);
            mergeQrImg.Save(saveFileUrl, System.Drawing.Imaging.ImageFormat.Png);
            mergeQrImg.Dispose(); //释放资源  
            bitmap.Dispose();
            headerBitmap.Dispose();

        }

        /// <summary>
        /// 批量上传
        /// </summary>
        /// <returns></returns>
        public JsonResult UploadV2()
        {
            try
            {
                var result = new List<string>();
                var upLoadFile = Request.Files["Filedata"];
                if (upLoadFile == null)
                    return Json(new { IsSuccess = false, err = "未找到要导出的文件" }, JsonRequestBehavior.AllowGet);

                var file = Server.MapPath(string.Format("~/Temp/{0}{1}{2}", DateTime.Now.ToString("yyyy-MM-dd-HH-mm-"), new Random().Next(99), upLoadFile.FileName));
                upLoadFile.SaveAs(file);
                using (var fs = new FileStream(file, FileMode.Open, FileAccess.Read))
                {
                    var xssfworkbook = new XSSFWorkbook(fs);
                    var sheet = xssfworkbook.GetSheetAt(0);

                    if (sheet.LastRowNum == 0)
                    {
                        DeleteFile(file);
                        return Json(new { IsSuccess = false, err = "上传的excel中没有数据" }, JsonRequestBehavior.AllowGet);
                    }

                    for (int i = sheet.FirstRowNum + 1; i <= sheet.LastRowNum; i++)
                    {
                        var text = sheet.GetRow(i).GetCell(0).ToString();
                        if (sheet.GetRow(i) == null || string.IsNullOrWhiteSpace(text))
                        {
                            DeleteFile(file);
                            return Json(new { IsSuccess = false, err = "上传的数据中有空行" }, JsonRequestBehavior.AllowGet);
                        }
                        if (result.Contains(text))
                        {
                            DeleteFile(file);
                            return Json(new { IsSuccess = false, err = "上传的数据中有重复数据" }, JsonRequestBehavior.AllowGet);
                        }
                        if (!CommonBLL.CheckString(text))
                        {
                            DeleteFile(file);
                            return Json(new { IsSuccess = false, err = "上传的数据中有特殊字符" }, JsonRequestBehavior.AllowGet);
                        }
                        result.Add(sheet.GetRow(i).GetCell(0).ToString());
                    }
                }

                DeleteFile(file);
                List<object> list = new List<object>();
                foreach (var r in result)
                {
                    list.Add(new { ID = 0, Location = r });
                }
                return Json(new { IsSuccess = true, data = list }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { IsSuccess = false, err = "上传失败，请下载最新模板重试", message = string.Format("{0}-{1}", ex.Message, ex.StackTrace) }, JsonRequestBehavior.AllowGet);
            }
        }

        /// <summary>
        /// 导出投放点/人员名单
        /// </summary>
        /// <param name="mallId">商场编号</param>
        /// <param name="sceneId">场景编号</param>
        /// <returns></returns>
        public async Task<FileResult> ExportLocationListV2(long mallId, string sceneId)
        {
            try
            {
                var scene = await Respository.GetAsync(sceneId);
                var locations = await locationRepository.GetList(mallId, sceneId);
                if (scene == null || locations == null || !locations.Any())
                {
                    CommonBLL.GotoError(1, "场景不存在或者没有投放点");
                    return null;
                }

                var workbook = new XSSFWorkbook();
                var sheet = workbook.CreateSheet("投放点-人员名单");
                var headerRow = sheet.CreateRow(0);
                headerRow.CreateCell(0).SetCellValue("投放点/人员名单");
                headerRow.CreateCell(1).SetCellValue("投放点链接");

                for (int i = 0; i < locations.Count; i++)
                {
                    var dataRow = sheet.CreateRow(i + 1);
                    dataRow.CreateCell(0).SetCellValue(locations[i].Location);
                    dataRow.CreateCell(1).SetCellValue(locations[i].TransferUrl);
                }

                using (var stream = new MemoryStream())
                {
                    workbook.Write(stream);
                    string fileName = scene.Scene + "_投放点(人员名单)" + "_" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + ".xlsx";
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                CommonBLL.GotoError(1, "投放点导出失败，" + ex.Message);
                return null;
            }
        }

        /// <summary>
        /// 扫码记录
        /// </summary>
        /// <param name="mallID">商场编号</param>
        /// <returns>场景首页</returns>
        [CheckPermission(PermissionList.PQRScanRecordList)]
        public ActionResult PQRScanRecordList()
        {
            return View();
        }

        /// <summary>
        /// 扫码记录列表
        /// </summary>
        /// <param name="mallId">商场编号</param>
        /// <param name="pageIndex">页码</param>
        /// <param name="pageSize">每一页的行数</param>
        /// <param name="jsfunc">分页js</param>
        /// <param name="keyword">搜索关键字</param>
        /// <param name="businessType">业务类型</param>
        /// <returns>场景列表</returns>
        [CheckPermission(PermissionList.PQRScanRecordList)]
        public async Task<PartialViewResult> PQRScanRecordListView(long mallID, DateTime? startTime, DateTime? endTime, string scene, string location,int? qrCodeType, PQRBusinessType? businessType, int? statisticType, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var result = scanRecordRepository.GetList(mallID, startTime, endTime, scene, location, qrCodeType, businessType, statisticType, pageIndex, pageSize);
            var count = scanRecordRepository.GetCount(mallID, startTime, endTime, scene, location, qrCodeType, businessType, statisticType);
            await Task.WhenAll(result, count);

            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count.Result, jsFunc + "({0})");

            return PartialView("~/Areas/PQR/Views/PQRCode/PQRScanRecordListView.cshtml", result.Result);
        }

        /// <summary>
        /// 下载扫码记录
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.PQRScanRecordList)]
        public async Task<JsonResult> ExportPQRScanRecordData(long mallID, DateTime? startTime, DateTime? endTime, string scene, string location,int? qrcodeType,PQRBusinessType? businessType, int? statisticType)
        {
            var count = await scanRecordRepository.GetCount(mallID, startTime, endTime, scene, location, qrcodeType,businessType, statisticType);

            if (count > 0)
            {
                var filter = new { MallID = mallID, StartTime = startTime, EndTime = endTime, Scene = scene, Location = location, BusinessType = businessType, StatisticType = statisticType };

                ExportExcel exportexcel = new ExportExcel();
                exportexcel.UID = Identity.CMSUser.ID;
                exportexcel.MallID = mallID;
                exportexcel.ExportExcelType = ExportExcelType.PQRScanRecord;
                exportexcel.FilterExp = JsonConvert.SerializeObject(filter);
                exportexcel.ExportExcelStatus = ExportExcelStatus.ExportIn;
                exportexcel.ExportInTime = DateTime.Now;
                await exportExcelRepo.InsertAsync(exportexcel);

                try
                {
                    string folder = "/Temp/PQRScanRecord/";
                    int pageSize = 10000;
                    int pagecount = Convert.ToInt32(Math.Ceiling(Convert.ToDouble(count) / pageSize));
                    var list = await scanRecordRepository.GetList(mallID, startTime, endTime, scene, location,qrcodeType, businessType, statisticType, 1, pageSize);
                    if (list != null && list.Any())
                    {
                        //导出Excel文件
                        var title = "统计记录";
                        DateTime dt = DateTime.Now;
                        string filePath = Server.MapPath("~" + folder + title + dt.ToString("yyyyMMddHHmmss") + "/");

                        string fileName = dt.ToString("yyyyMMddHHmmss") + "-[1].xls";
                        Mc.Web.Util.ExcelHelper.ExportExcel(ExcelUtil.GetPQRScanRecordDataTable(list), filePath, fileName);

                        var tempid = list[list.Count - 1].ID;

                        for (int i = 1; i < pagecount; i++)
                        {
                            var _list = await scanRecordRepository.GetList(mallID, startTime, endTime, scene, location,qrcodeType, businessType, statisticType, 1, pageSize, tempid);
                            if (_list != null && _list.Count() > 0)
                            {
                                int index = i + 1;
                                string _fileName = dt.ToString("yyyyMMddHHmmss") + "-[" + index + "].xls";
                                Mc.Web.Util.ExcelHelper.ExportExcel(ExcelUtil.GetPQRScanRecordDataTable(_list), filePath, _fileName);

                                tempid = _list[_list.Count() - 1].ID;
                            }
                            else
                            {
                                break;
                            }
                        }

                        if (System.IO.Directory.Exists(filePath) && System.IO.Directory.GetFiles(filePath, "*.xls").Length > 0)
                        {
                            string errStr = "";
                            bool issure = Mc.Web.Util.Zip.ZipFile(filePath, Server.MapPath(folder) + title + dt.ToString("yyyyMMddHHmmss"), out errStr, title + dt.ToString("yyyyMMddHHmmss"));
                            if (!issure)
                            {
                                var itemDesc = "压缩文件出错";
                                await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));
                                return JsonResult(new { success = false, mess = "导出失败，请重试" });
                            }
                            //删除临时导出目录
                            if (System.IO.Directory.Exists(filePath)) //如果存在这个文件夹删除之 
                            {
                                System.IO.Directory.Delete(filePath, true); //删除已空文件夹                 
                            }

                            var path = Server.MapPath("~/Temp/PQRScanRecord/" + title + dt.ToString("yyyyMMddHHmmss") + ".zip");
                            var ossFileName = title + dt.ToString("yyyyMMddHHmmss") + ".zip";
                            var uploadUrl = WebConfig.Site_Upload;
                            var uploadResult = Mc.MultiMedia.Upload.Client.FW.PubUtil.UpLoadFile(uploadUrl, "PQRCode", path);
                            if (System.IO.File.Exists(path))
                            {
                                System.IO.File.Delete(path);
                            }
                            if (string.IsNullOrEmpty(uploadResult.Item1))
                            {
                                //修改下载地址以及状态
                                await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t
                                .Set(x => x.ExportExcelStatus, ExportExcelStatus.ExportSuccess)
                                .Set(x => x.DownloadUrl, uploadResult.Item2 + "?alias=" + HttpUtility.UrlEncode(ossFileName)));
                                return JsonResult(new { success = true, mess = "请等待一段时间后去下载中心下载" });
                            }
                            else
                            {
                                //修改下载地址以及状态
                                await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t
                                .Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure)
                                .Set(x => x.Desc, "文件上传OSS失败"));
                                return JsonResult(new { success = false, mess = "导出失败，请重试" });
                            }

                            //var downloadurl = WebConfig.SiteDomain_Current + folder + title + dt.ToString("yyyyMMddHHmmss") + ".zip";
                            //await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.ExportSuccess).Set(x => x.DownloadUrl, downloadurl));
                            //return JsonResult(new { success = true, mess = "请等待一段时间后去下载中心下载" });
                        }
                        else
                        {
                            var itemDesc = "生成失败，异常原因：【服务器异常】";
                            await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, itemDesc));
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
                    await exportExcelRepo.FindOneAndUpdateAsync(x => x.ID == exportexcel.ID, t => t.Set(x => x.ExportExcelStatus, ExportExcelStatus.Failure).Set(x => x.Desc, ex.ToString()));
                    return JsonResult(new { success = false, mess = "导出失败，请重试" });
                }
            }
            else
            {
                return JsonResult(new { success = false, mess = "没有可以导出的数据" });
            }

        }

        #endregion

        #region We 微信小程序版
        /// <summary>
        /// 编辑场景
        /// </summary>
        /// <param name="mallID">商场</param>
        /// <param name="_its">业务类型[从团购、活动跳转来的都为4]</param>
        /// <param name="sceneId">场景</param>
        /// <param name="activityId">活动</param>
        /// <param name="activityName">活动名称</param>
        /// <param name="activityEndTime">活动开始时间</param>
        /// <param name="activityStartTime">活动结束时间</param>
        /// <param name="activityType">活动类型</param>
        /// <returns>场景编辑页面</returns>
        [CheckPermission(PermissionList.PQRSceneEditWe)]
        public async Task<ActionResult> PQRSceneEditWe(long mallID, int _its, string sceneId, long? activityId,
            string activityName, DateTime? activityEndTime, DateTime? activityStartTime, ActivityType? activityType)
        {
            PQRScene result = null;
            if (!string.IsNullOrWhiteSpace(sceneId))
            {
                result = await Respository.GetAsync(sceneId);
                ViewData["Locations"] = await locationRepository.GetList(mallID, sceneId);
            }
            if (string.IsNullOrWhiteSpace(sceneId) && activityId.HasValue)//增加业务
            {
                result = new PQRScene { ActivityID = activityId, ActivityName = activityName, ActivityEndTime = activityEndTime, ActivityStartTime = activityStartTime, ActivityType = activityType };
            }
            ViewData["BussinessType"] = _its;
            try
            {
                //出参小程序名称Name，小程序AppID，小程序版本号Version
                APIResponse<List<WxMiniAppModel>> weAppResult = Mallcoo.LiteApp.API.Client.LiteAppServiceClient.GetInstance.AcquireWxMiniAppList(new GetWxMiniAppRequest
                {
                    MallID = mallID,
                    IsPublish = true,
                });
                if (weAppResult.Code == ApiReponseCode.Success)
                {
                    //WxMiniAppModel thirdWeApp = new WxMiniAppModel();
                    //thirdWeApp.AppID = "-100";
                    //thirdWeApp.Name = "第三方小程序";
                    //weAppResult.Data.Insert(weAppResult.Data.Count, thirdWeApp);

                    ViewData["weAppData"] = weAppResult.Data;
                }
            }
            catch { }

            if (result != null)
            {
                ViewData["weAppID"] = result.WeAppID;
            }

            return View("~/Areas/PQR/Views/PQRCode/PQRSceneEditWe.cshtml", result ?? new PQRScene());
        }


        /// <summary>
        /// 获取模板信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="appId"></param>
        /// <returns></returns>
        Regex _wechatParameterRegex = new Regex(@"{{([a-zA-Z_\d]+).DATA}}");
        char[] _wechatSplitChars = new char[] { '。', '：', '，', '；', '！', '？', '、' };
        public JsonResult WechatTemplateInfo(long mallId, string appId)
        {
            GetTemplateRequest request = new GetTemplateRequest();
            request.MallID = mallId;
            request.templateID = appId;
            Mc.OPService.ContractModel.ResponseModel<TemplateItem> response = Mc.OPService.Client.APIClient.GetInstance.GetTemplate(request);
            if (response.Code == Mc.OPService.Code.CodeEnum.Success)
            {
                PQRScene model = new PQRScene();
                string content = response.Data.content;
                string[] contentRows = null;
                List<PQRTemplateParam> templateParam = new List<PQRTemplateParam>();
                if (content.Contains("\n"))
                {
                    contentRows = content.Split(new string[] { "\n" }, StringSplitOptions.RemoveEmptyEntries);
                }
                else
                {
                    contentRows = content.Split(new string[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);
                }
                foreach (string contentRow in contentRows)
                {
                    MatchCollection matches = _wechatParameterRegex.Matches(contentRow);
                    if (matches == null || matches.Count == 0)
                        continue;
                    Match previousMatch = null;
                    foreach (Match match in matches)
                    {
                        string parName = null;
                        if (match.Groups != null && match.Groups.Count > 1)
                        {
                            parName = match.Groups[1].Value;
                        }
                        if (string.IsNullOrEmpty(parName))
                        {
                            continue;
                        }
                        if (parName.ToLower() == "first")
                        {
                            PQRTemplateParam temp = new PQRTemplateParam();
                            temp.Key = parName.ToLower();
                            temp.Name = "消息头部";
                            temp.Value = match.Value;
                            temp.Color = "#000000";
                            templateParam.Add(temp);
                            continue;
                        }
                        if (parName.ToLower() == "remark")
                        {
                            PQRTemplateParam temp = new PQRTemplateParam();
                            temp.Key = parName.ToLower();
                            temp.Name = "消息尾部";
                            temp.Value = match.Value;
                            temp.Color = "#000000";
                            templateParam.Add(temp);
                            continue;
                        }
                        int displayNameIndex = 0;
                        if (previousMatch != null)
                        {
                            displayNameIndex = previousMatch.Index + previousMatch.Length;
                        }
                        int displayNameLength = match.Index - displayNameIndex;
                        string displayName = null;
                        if (displayNameLength > 0)
                        {
                            displayName = contentRow.Substring(displayNameIndex, displayNameLength);
                            displayName = displayName.Trim(_wechatSplitChars);
                            for (int i = displayName.Length; i > 0; i--)
                            {
                                if (_wechatSplitChars.Contains(displayName[i - 1]))
                                {
                                    displayName = displayName.Substring(i);
                                    break;
                                }
                            }
                        }
                        if (string.IsNullOrEmpty(displayName))
                        {
                            displayName = parName;
                        }
                        previousMatch = match;

                        PQRTemplateParam temp1 = new PQRTemplateParam();
                        temp1.Key = parName.ToLower();
                        temp1.Name = displayName;
                        temp1.Value = match.Value;
                        temp1.Color = "#000000";
                        templateParam.Add(temp1);
                    }
                }
                PQRScene pqrScene = new PQRScene();
                PQRTemplateMessage templateMessage = new PQRTemplateMessage();
                templateMessage.Title = response.Data.title;
                templateMessage.Demo = response.Data.example;
                templateMessage.PQRTemplateParamList = templateParam;
                pqrScene.TemplateMessage = templateMessage;

                return JsonResult(new { success = true, result = pqrScene });
            }
            else
            {
                return JsonResult(new { success = false, mes = response.Message });
            }

        }


        /// <summary>
        /// 保存
        /// </summary>
        /// <param name="postData">保存数据</param>
        /// <param name="locationData">投放点数据</param>
        /// <param name="templateMessage">模板消息</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.PQRSceneEditWe)]
        public async Task<JsonResult> SavePQRSceneWe(string postData, List<PQRLocation> locationData, PQRTemplateMessage templateMessage, string sysfunctionData, string ThirdAppID)
        {
            try
            {

                var model = JsonConvert.DeserializeObject<PQRScene>(postData);
                long? sysfResID = null;
                var sysfuncModel = new SysfunctionResModel();
                if (!string.IsNullOrEmpty(sysfunctionData))
                {
                    Mall.Service.ContractModel.UpdateSysfunctionResRequest sysRequest = new Mall.Service.ContractModel.UpdateSysfunctionResRequest();
                    List<Mall.Service.ContractModel.SysfunctionResModel> updateList = new List<Mall.Service.ContractModel.SysfunctionResModel>();
                    sysfuncModel = JsonConvert.DeserializeObject<Mall.Service.ContractModel.SysfunctionResModel>(sysfunctionData, settings);
                    updateList.Add(sysfuncModel);
                    sysRequest.UpdateList = updateList;
                    var sysRes = Mc.Mall.Client.APIClient.GetInstance.UpdateSysfunctionRes(sysRequest);
                    if (sysRes.Code != 1)
                        return Json(new { success = false, err = "跳转连接获取失败" });
                    sysfResID = sysRes.Data[0];
                }
                if (string.IsNullOrWhiteSpace(model.ID))
                {
                    var sceneModel = new PQRScene
                    {
                        Creator = Identity.CMSUser.Name,
                        CreatorID = Identity.CMSUser.ID,
                        Updator = Identity.CMSUser.Name,
                        UpdatorID = Identity.CMSUser.ID,
                        MallID = model.MallID,
                        MallName = model.MallName,
                        Scene = model.Scene,
                        BusinessType = model.BusinessType,
                        Desc = model.Desc,
                        ReplyContent = model.ReplyContent,
                        ReplyTitle = model.ReplyTitle,
                        ReplyPhoto = model.ReplyPhoto,
                        ReplyType = model.ReplyType,
                        Status = Status.Normal,
                        Remarks = model.Remarks,
                        ArticleRefID = model.ArticleRefID,
                        ActivityID = model.ActivityID,
                        ActivityName = model.ActivityName,
                        ActivityStartTime = model.ActivityStartTime,
                        ActivityEndTime = model.ActivityEndTime,
                        ActivityType = model.ActivityType,
                        // 类型【1、模板消息；2、文本消息；3、小程序卡片】
                        AppletMsgType = model.AppletMsgType,
                        // 文本消息、小程序卡片内容
                        MessageContent = model.MessageContent,
                        OpenModeType = model.OpenModeType,
                        WeAppType = model.WeAppID == "-100" ? 1 : 0,
                        SysfunctionResID = sysfResID,
                        URL = model.WeAppID == "-100" ? model.URL : sysfuncModel.Url,

                        WeAppID = model.WeAppID == "-100" ? ThirdAppID : model.WeAppID,
                        WeAppName = model.WeAppName,
                        PQRType = 2,
                        TemplateMessage = templateMessage,
                    };
                    if (sceneModel.BusinessType == PQRBusinessType.Shop)
                        sceneModel.ShopIDList = locationData.Select(x => x.ID).ToList();

                    await Respository.InsertAsync(sceneModel);

                    foreach (var loc in locationData)
                    {
                        loc.SceneID = sceneModel.ID;
                        loc.Scene = sceneModel.Scene;
                        loc.BusinessType = sceneModel.BusinessType;
                        if (sceneModel.BusinessType == PQRBusinessType.Shop)
                            loc.ShopID = loc.ID;
                        loc.MallID = model.MallID;
                        loc.MallName = model.MallName;
                        loc.Creator = Identity.CMSUser.Name;
                        loc.CreatorID = Identity.CMSUser.ID;
                        loc.Updator = Identity.CMSUser.Name;
                        loc.UpdatorID = Identity.CMSUser.ID;
                        await locationRepository.InsertAsync(loc);
                        loc.TransferUrl = string.Format(WebConfig.PQRTransferUrl, model.MallID, model.MallID, loc.ID);
                        await locationRepository.UpdateUrl(loc);
                    }
                }
                else
                {
                    var entity = await Respository.GetAsync(model.ID);
                    entity.ReplyTitle = model.ReplyTitle;
                    entity.ReplyContent = model.ReplyContent;
                    entity.ReplyPhoto = model.ReplyPhoto;
                    entity.UpdateTime = DateTime.Now;
                    entity.UpdatorID = Identity.CMSUser.ID;
                    entity.Updator = Identity.CMSUser.Name;
                    entity.ReplyType = model.ReplyType;
                    //entity.URL = model.URL;
                    entity.Remarks = model.Remarks;
                    entity.ArticleRefID = model.ArticleRefID;
                    entity.BusinessType = model.BusinessType;
                    if (entity.BusinessType == PQRBusinessType.Shop)
                        entity.ShopIDList = locationData.Select(x => x.ID).ToList();
                    entity.ActivityID = model.ActivityID;
                    entity.ActivityName = model.ActivityName;
                    entity.ActivityStartTime = model.ActivityStartTime;
                    entity.ActivityEndTime = model.ActivityEndTime;
                    entity.ActivityType = model.ActivityType;

                    entity.AppletMsgType = model.AppletMsgType;
                    entity.MessageContent = model.MessageContent;
                    var isModifideOpenType = model.OpenModeType == OpenModeType.Message && entity.OpenModeType == OpenModeType.MiniProgram;
                    if (isModifideOpenType)
                    {
                        entity.QrCodeStatus = 0;
                    }
                    entity.OpenModeType = model.OpenModeType;
                    entity.WeAppType = model.WeAppID == "-100" ? 1 : 0;
                    entity.SysfunctionResID = sysfResID;
                    entity.URL = model.WeAppID == "-100" ? model.URL : sysfuncModel.Url;
                    
                    entity.WeAppID = model.WeAppID == "-100" ? ThirdAppID : model.WeAppID;
                    entity.WeAppName = model.WeAppName;
                    entity.PQRType = 2;
                    entity.TemplateMessage = templateMessage;

                    await Respository.UpdateOneAsync(t => t.ID == entity.ID, entity);
                    var locationIdList = new List<long>();
                    foreach (var loc in locationData)
                    {
                        if (loc.ID > 0)
                        {
                            if (entity.BusinessType == PQRBusinessType.Shop)
                            {
                                var entityLoction = await locationRepository.GetAsync(x => x.ShopID == loc.ID && x.MallID == entity.MallID && x.SceneID == entity.ID);
                                if (entityLoction == null)
                                {
                                    loc.SceneID = entity.ID;
                                    loc.Scene = entity.Scene;
                                    loc.BusinessType = entity.BusinessType;
                                    loc.ShopID = loc.ID;
                                    loc.MallID = model.MallID;
                                    loc.MallName = model.MallName;
                                    loc.Creator = Identity.CMSUser.Name;
                                    loc.CreatorID = Identity.CMSUser.ID;
                                    loc.Updator = Identity.CMSUser.Name;
                                    loc.UpdatorID = Identity.CMSUser.ID;
                                    await locationRepository.InsertAsync(loc);
                                    loc.TransferUrl = string.Format(WebConfig.PQRTransferUrl, model.MallID, model.MallID, loc.ID);
                                    await locationRepository.UpdateUrl(loc);
                                    locationIdList.Add(loc.ID);
                                }
                                else
                                {
                                    var locationLogModel = new PQRLocationLog();
                                    locationLogModel.Location = loc.Location;
                                    locationLogModel.LocationOld = entityLoction.Location;

                                    entityLoction.Location = loc.Location;
                                    entityLoction.Updator = Identity.CMSUser.Name;
                                    entityLoction.UpdatorID = Identity.CMSUser.ID;
                                    entityLoction.UpdateTime = DateTime.Now;
                                    await locationRepository.Update(entityLoction);
                                    locationIdList.Add(entityLoction.ID);
                                    if (!locationLogModel.Location.Equals(locationLogModel.LocationOld))
                                    {
                                        locationLogModel.LocationID = loc.ID;
                                        locationLogModel.SceneID = entity.ID;
                                        locationLogModel.Scene = entity.Scene;
                                        locationLogModel.MallID = entity.MallID;
                                        locationLogModel.UpdateTime = DateTime.Now;
                                        locationLogModel.UpdatorID = Identity.CMSUser.ID;
                                        locationLogModel.Updator = Identity.CMSUser.Name;
                                        await locationLogRepository.InsertAsync(locationLogModel);
                                    }
                                }
                            }
                            else
                            {
                                locationIdList.Add(loc.ID);
                                var entityLoction = await locationRepository.GetAsync(x => x.ID == loc.ID);
                                if (entityLoction != null)
                                {
                                    var locationLogModel = new PQRLocationLog();
                                    locationLogModel.Location = loc.Location;
                                    locationLogModel.LocationOld = entityLoction.Location;

                                    entityLoction.Location = loc.Location;
                                    entityLoction.Updator = Identity.CMSUser.Name;
                                    entityLoction.UpdatorID = Identity.CMSUser.ID;
                                    entityLoction.UpdateTime = DateTime.Now;
                                    await locationRepository.Update(entityLoction);

                                    if (!locationLogModel.Location.Equals(locationLogModel.LocationOld))
                                    {
                                        locationLogModel.LocationID = loc.ID;
                                        locationLogModel.SceneID = entity.ID;
                                        locationLogModel.Scene = entity.Scene;
                                        locationLogModel.MallID = entity.MallID;
                                        locationLogModel.UpdateTime = DateTime.Now;
                                        locationLogModel.UpdatorID = Identity.CMSUser.ID;
                                        locationLogModel.Updator = Identity.CMSUser.Name;
                                        await locationLogRepository.InsertAsync(locationLogModel);
                                    }
                                }
                            }
                        }
                        else
                        {
                            loc.SceneID = entity.ID;
                            loc.Scene = entity.Scene;
                            loc.BusinessType = entity.BusinessType;
                            loc.MallID = model.MallID;
                            loc.MallName = model.MallName;
                            loc.Creator = Identity.CMSUser.Name;
                            loc.CreatorID = Identity.CMSUser.ID;
                            loc.Updator = Identity.CMSUser.Name;
                            loc.UpdatorID = Identity.CMSUser.ID;
                            await locationRepository.InsertAsync(loc);
                            loc.TransferUrl = string.Format(WebConfig.PQRTransferUrl, model.MallID, model.MallID, loc.ID);
                            await locationRepository.UpdateUrl(loc);
                        }
                    }

                    if (isModifideOpenType)
                    {
                        var pqrCodeList = await CodeRespository.GetListAsync(x => x.MallID == entity.MallID && locationIdList.Contains(x.LocationID));
                        foreach (var item in pqrCodeList)
                        {
                            OPServiceClient.GetInstance.QrCodeJumpDelete(entity.WeAppID, entity.MallID, item.Url);
                           await CodeRespository.UpdateOneAsync(n => n.ID == item.ID, t => t.Set(x => x.CodeStatus, 0));
                        }
                    }
                }

                return Json(new { success = true });
            }
            catch (Exception e)
            {
                return Json(new { success = false, message = e.Message });
            }
        }

        /// <summary>
        /// 编辑时获取模板信息
        /// </summary>
        /// <param name="sceneId"></param>
        /// <returns></returns>
        public async Task<JsonResult> getTemplateMessage(string sceneId)
        {
            PQRScene result = null;
            if (!string.IsNullOrWhiteSpace(sceneId))
            {
                result = await Respository.GetAsync(sceneId);
            }

            return Json(new { success = true, result = result });
        }
        #endregion

        /// <summary>
        /// 编辑时获取模板信息
        /// </summary>
        /// <param name="sceneId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.PQRBuild)]
        public ActionResult PQRBuildWeApp(long mallID)
        {
            try
            {
                //出参小程序名称Name，小程序AppID，小程序版本号Version
                APIResponse<List<WxMiniAppModel>> weAppResult = Mallcoo.LiteApp.API.Client.LiteAppServiceClient.GetInstance.AcquireWxMiniAppList(new GetWxMiniAppRequest
                {
                    MallID = mallID
                });
                if (weAppResult.Code == ApiReponseCode.Success && weAppResult.Data != null && weAppResult.Data.Count > 0)
                {
                    ViewData["weAppData"] = weAppResult.Data;
                }
            }
            catch
            { }

            ViewBag.mallID = mallID;
            return View();
        }

        [CheckPermission(PermissionList.PQRBuild)]
        public JsonResult GetWePQRCode(WePQRCodeData wePQRCodeData)
        {
            long mallID = wePQRCodeData.MallID;
            string appId = wePQRCodeData.AppID;
            string sysfunctionData = wePQRCodeData.SysfunctionData;
            long width = wePQRCodeData.Width;

            if (string.IsNullOrWhiteSpace(appId))
            {
                return Json(new { success = false, err = "请选择小程序" });
            }
            if (string.IsNullOrEmpty(sysfunctionData))
            {
                return Json(new { success = false, err = "请设置详情连接" });
            }

            var path = string.Empty;

            var sysfuncModel = JsonConvert.DeserializeObject<Mall.Service.ContractModel.SysfunctionResModel>(sysfunctionData, settings);
            if (sysfuncModel.CmsType == CmsType.CustomUrl)
            {
                path = sysfuncModel.Url;
            }
            else
            {
                //保存系统功能值
                Mall.Service.ContractModel.UpdateSysfunctionResRequest sysRequest = new Mall.Service.ContractModel.UpdateSysfunctionResRequest();
                List<Mall.Service.ContractModel.SysfunctionResModel> updateList = new List<Mall.Service.ContractModel.SysfunctionResModel>();
                updateList.Add(sysfuncModel);
                sysRequest.UpdateList = updateList;
                var sysRes = Mc.Mall.Client.APIClient.GetInstance.UpdateSysfunctionRes(sysRequest);
                if (sysRes.Code != 1 || sysRes.Data == null || sysRes.Data.Count <= 0)
                    return Json(new { success = false, err = "跳转连接获取失败" });
                var sysfResID = sysRes.Data[0];
                //解析详情链接
                var res = Mc.Mall.Client.APIClient.GetInstance.GetSysfunctionUrl(new GetSysfunctionUrlRequest()
                {
                    MallID = mallID,
                    SysfunctionResID = sysfResID
                });

                if (res.Code != 1 && res.Data == null)
                {
                    return Json(new { success = false, err = "解析跳转链接失败" });
                }
                path = res.Data.Url;
            }
            string base64Data = string.Empty;
            try
            {
                var codeResult = Mallcoo.LiteApp.API.Client.LiteAppServiceClient.GetInstance.GetPathWxaCode(new GetWxMiniAppWxaCodePathRequest
                {
                    MiniAppId = appId,
                    CodeWidth = width,
                    Path = path,
                    MallId = mallID
                });
                if (codeResult == null || codeResult.Code != ApiReponseCode.Success || codeResult.Data == null)
                {
                    return Json(new { success = false, err = "获取二维码失败:" + codeResult.Code.Description() });
                }
                base64Data = codeResult.Data.ImageBASE64Data;
            }
            catch
            { }
            return Json(new { success = true, base64String = "data:image//png;base64," + base64Data, fileName = appId + ".png" });
        }
    }
}