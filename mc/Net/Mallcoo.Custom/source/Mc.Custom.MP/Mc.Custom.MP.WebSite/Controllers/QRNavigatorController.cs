using Mc.Custom.MP.Business;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Mc.Custom.Entity.QRNavigator;
using Newtonsoft.Json;
using System.IO;
using System.Data;
using System.Text;
using Gma.QrCodeNet.Encoding;
using System.Drawing;
using System.Drawing.Imaging;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class QRNavigatorController : BaseController
    {
        [CheckPermission(PermissionList.QRNavigatorList)]
        public async Task<ActionResult> List(long mallID)
        {
            ViewBag.MallID = mallID;
            return View();
        }

        public async Task<ActionResult> ListView(long mallID, string bizID, string floorID, string jsFunc = "List.getList", int pageSize = 10, int pageIndex = 1)
        {
            var tuple = await QRNavigatorBusiness.GetList(mallID, pageIndex, pageSize, bizID, floorID);

            ViewBag.Pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");
            return View(tuple.Item1);
        }

        public async Task<JsonResult> UpdateQRNavStatus(long id, int status)
        {
            var point = await QRNavigatorBusiness.GetQRNavigatorInfoById(id);
            if (point == null)
            {
                return JsonResult(new { success = false, message = "修改的信息已不存在!" });
            }
            point.UpdatorID = Identity.CMSUser.ID;
            point.Updator = Identity.CMSUser.Name;
            point.UpdateTime = DateTime.Now;
            if (status == 1)
            {
                point.Status = Mall.Enum.Status.Normal;
            }
            else if (status == 0)
            {
                point.Status = Mall.Enum.Status.Freezed;
            }
            else if (status == -1)
            {
                point.IsDel = true;
            }
            await QRNavigatorBusiness.Update(point);
            return JsonResult(new { success = true });
        }


        [CheckPermission(PermissionList.QRNavigatorList)]
        public async Task<ActionResult> EditConfig(long mallID)
        {
            var tuple = await QRNavigatorBusiness.GetConfig(mallID);
            ViewBag.MallID = mallID;
            return View(tuple);
        }

        #region 保存 配置
        [ValidateInput(false)]
        [HttpPost]
        public async Task<JsonResult> SaveConfig(string postData)
        {
            try
            {
                var model = JsonConvert.DeserializeObject<QRNavigatorConfig>(postData);
                if (!CheckMallPermission(model.MallID))
                {
                    return Json(new { success = false, message = "您无权限操作该商场" });
                }
                if (model.ID > 0)// 编辑
                {
                    var clockPoint = await QRNavigatorBusiness.GetConfig(model.MallID);
                    clockPoint.IsShowPark = model.IsShowPark;
                    clockPoint.IsShowShop = model.IsShowShop;
                    clockPoint.IsShowNav = model.IsShowNav;
                    clockPoint.IsShowParkPay = model.IsShowParkPay;
                    clockPoint.ParkPayURL = model.ParkPayURL;
                    clockPoint.CacheDay = model.CacheDay;
                    clockPoint.Describe = Server.UrlDecode(model.Describe);
                    clockPoint.UpdatorID = Identity.CMSUser.ID;
                    clockPoint.Updator = Identity.CMSUser.Name;
                    clockPoint.UpdateTime = DateTime.Now;

                    await QRNavigatorBusiness.Update(clockPoint);
                }
                else
                {
                    model.Describe = Server.UrlDecode(model.Describe);
                    model.Creator = Identity.CMSUser.Name;
                    model.CreatorID = Identity.CMSUser.ID;
                    model.CreateTime = DateTime.Now;
                    await QRNavigatorBusiness.Insert(model);
                }
                return Json(new { success = true, aid = model.ID });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }


        #endregion

        #region 导入Excel 文件
        [HttpPost]
        public async Task<ActionResult> Import(long mallID, string infolist)
        {
            if (Request.Files.Count == 1)
            {
                var upLoadFile = Request.Files[0];
                string fileName = upLoadFile.FileName.ToLower();
                if (fileName.EndsWith(".xls") || fileName.EndsWith(".xlsx"))
                {
                    if (!Directory.Exists(Server.MapPath("~/Temp")))
                    {
                        Directory.CreateDirectory(Server.MapPath("~/Temp"));
                    }
                    string file = Server.MapPath(string.Format("~/Temp/{0}{1}{2}", DateTime.Now.ToString("yyyy-MM-dd-HH-mm-"), new Random().Next(99), upLoadFile.FileName));
                    upLoadFile.SaveAs(file);
                    var qrInfos = new List<Entity.QRNavigator.QRNavigatorInfo>();

                    StringBuilder sb = null;
                    StringBuilder sbError = new StringBuilder();
                    int nI = 2;
                    QRNavigatorInfo qrinfo = null;

                    List<FloorInfo> fInfos = JsonConvert.DeserializeObject<List<FloorInfo>>(infolist);

                    var dt = Mc.Web.Util.ExcelHelper.ExcelToDataTable(file, "sheet1", true);
                    if (dt != null)
                    {
                        foreach (DataRow row in dt.Rows)
                        {

                            sb = new StringBuilder();

                            if (string.IsNullOrEmpty(row[0].ToString()) || string.IsNullOrEmpty(row[1].ToString()) || string.IsNullOrEmpty(row[2].ToString()))
                            {

                                if (string.IsNullOrEmpty(row[0].ToString()))
                                {
                                    sb.AppendFormat("第{0}行的商户ID/车位号没填</br>", nI);
                                }
                                if (string.IsNullOrEmpty(row[1].ToString()))
                                {
                                    sb.AppendFormat("第{0}行的商户类型没填</br>", nI);
                                }
                                if (string.IsNullOrEmpty(row[2].ToString()))
                                {
                                    sb.AppendFormat("第{0}行的楼层信息没填</br>", nI);
                                }

                                sbError.Append(sb);
                                continue;
                            }

                            qrinfo = new QRNavigatorInfo();

                            qrinfo.MallID = mallID;
                            qrinfo.BizID = row[0].ToString();
                            qrinfo.BizType = int.Parse(row[1].ToString());
                            foreach (FloorInfo fInfo in fInfos)
                            {
                                if (fInfo.Name == row[2].ToString())
                                {
                                    qrinfo.FloorID = fInfo.ID;
                                    qrinfo.FloorName = fInfo.Name;
                                }
                            }
                            if (string.IsNullOrEmpty(qrinfo.FloorName))
                            {
                                sb.AppendFormat("第{0}行的楼层信息填写错误</br>", nI);
                                sbError.Append(sb);
                                continue;
                            }
                            if (!string.IsNullOrEmpty(row[3].ToString()))
                            {
                            }
                            qrinfo.DoorNo = row[3].ToString();

                            qrinfo.Creator = Identity.CMSUser.Name;
                            qrinfo.CreatorID = Identity.CMSUser.ID;
                            qrinfo.CreateTime = DateTime.Now;
                            qrInfos.Add(qrinfo);

                            nI++;

                        }

                        if (qrInfos.Count > 0 )
                        {
                            var errList = await QRNavigatorBusiness.Adds(qrInfos);
                            if (errList != null && errList.Count > 0)
                            {
                                string errmsg = "已存在的商户/车位号信息更新</br>";
                                sb.AppendFormat(errmsg);
                                sbError.Append(sb);

                                if (System.IO.File.Exists(file))
                                {
                                    System.IO.File.Delete(file);
                                }
                                return Json(new { IsSuccess = true, err = sbError.ToString(), data = errList.Select(o => o.BizID) });
                            }

                            sbError.Append(sb);

                            if (System.IO.File.Exists(file))
                            {
                                System.IO.File.Delete(file);
                            }
                            return Json(new { IsSuccess = true, err = sbError.ToString() });

                        }

                    }

                    if (System.IO.File.Exists(file))
                    {
                        System.IO.File.Delete(file);
                    }
                    return Json(new { IsSuccess = false, err = "请选择正确的文件" });

                }
                else
                {
                    return Json(new { IsSuccess = false, err = "请选择正确的文件" });
                }
            }
            return Json(new { IsSuccess = false, err = "未选择文件" });
        }
        #endregion

        #region 二维码 导出
        public FileContentResult QrCode(string qr, int w = 270, int h = 270, ErrorCorrectionLevel l = ErrorCorrectionLevel.M)
        {
            qr = HttpUtility.UrlDecode(qr);
            Point? point = new Point(w, h);

            int qrCodeWidth = point.HasValue ? point.Value.X : 110;
            QrEncoder qrEncoder = new QrEncoder(l);
            QrCode qrCode = new QrCode();
            qrEncoder.TryEncode(qr, out qrCode);

            Gma.QrCodeNet.Encoding.Windows.Render.GraphicsRenderer renderer = new Gma.QrCodeNet.Encoding.Windows.Render.GraphicsRenderer(
                new Gma.QrCodeNet.Encoding.Windows.Render.FixedCodeSize(qrCodeWidth, Gma.QrCodeNet.Encoding.Windows.Render.QuietZoneModules.Two), new SolidBrush(Color.Black), new SolidBrush(Color.White));

            MemoryStream strem = new MemoryStream();

            if (point.HasValue)
            {
                renderer.WriteToStream(qrCode.Matrix, ImageFormat.Png, strem, point.Value);
            }
            else
            {
                renderer.WriteToStream(qrCode.Matrix, ImageFormat.Png, strem);
            }

            return File(strem.ToArray(), "image/png");
        }
        public async Task<ActionResult> ExportZip(long mallID, string bizid="", string floorid="")
        {



            #region 直接下载
            try
            {
                //var recordList = await ApplyBusiness.GetApplyMessage(mallId, startTime, endTime, userid, activityid, mobile);
                //获取二维码数据
                var recordList = (await QRNavigatorBusiness.GetList(mallID, 1, 10000, bizid, floorid)).Item1;

                using (var stream = new ExportUtil().Export(GetRecordListTable(recordList)))
                {
                    var fileName = string.Format("二维码导航数据列表{0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { IsSuccess = false, err = ex.Message }, JsonRequestBehavior.AllowGet);
            }
            #endregion



            ////获取二维码数据
            //var allCards = (await QRNavigatorBusiness.GetList(mallID, 1, 10000, bizid, floorid)).Item1;
            //if (allCards != null)
            //{
            //    var mhost = "https://m.mallcoo.cn/";
            //    if (WebConfig.IsPublished == false)
            //    {
            //        mhost = "https://m-t.mallcoo.cn/";
            //    }
            //    Dictionary<string,string> allCardDic = allCards.ToDictionary(o => $"{o.FloorName}_{o.BizID.ToString()}", o => $"{mhost}a/custom/{ mallID}/WY/QRNavigator?biztype={o.BizType}&bizid={o.BizID}&floorid={o.FloorID}&floorname={o.FloorName}");
            //    string tempDir = Server.MapPath("~/Temp/QRNavigator/");
            //    var zipResult = ZipQRCodes(mallID, allCardDic, "二维码导航.zip", tempDir);
            //    if (zipResult.Key == true)
            //    {
            //        return File(zipResult.Value, "application/x-zip-compressed", "二维码导航.zip");
            //    }
            //    else
            //    {
            //        return File(Encoding.UTF8.GetBytes(zipResult.Value), "text/plan", "导出失败.txt");
            //    }
            //}

            //return File(new byte[0] { }, "text/plan", "导出失败.txt");
        }


        public DataTable GetRecordListTable(List<QRNavigatorInfo> records)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("商铺ID/车位号", typeof(string));
            dt.Columns.Add("楼层名", typeof(string));
            dt.Columns.Add("铺位号", typeof(string));
            dt.Columns.Add("类型", typeof(string));
            dt.Columns.Add("二维码地址", typeof(string));
            dt.Columns.Add("二维码找车地址", typeof(string));

            if (records != null)
            {
                var mhost = "https://m.mallcoo.cn/";
                if (WebConfig.IsPublished == false)
                {
                    mhost = "https://m-t.mallcoo.cn/";
                }
                foreach (var record in records)
                {
                    DataRow dr = dt.NewRow();
                    dr["商铺ID/车位号"] = record.BizID;
                    dr["楼层名"] = record.FloorName;
                    dr["铺位号"] = record.DoorNo;
                    dr["类型"] = record.BizType == 1 ? "商铺" : "停车位";
                    dr["二维码地址"] = $"{mhost}a/custom/{record.MallID}/WY/QRNavigator?biztype={record.BizType}&bizid={record.BizID}&floorid={record.FloorID}&floorname={record.FloorName}&doorno={record.DoorNo}";
                    dr["二维码找车地址"] = $"{mhost}a/custom/{record.MallID}/WY/QRNavigator?biztype={record.BizType}&bizid={record.BizID}&floorid={record.FloorID}&floorname={record.FloorName}&doorno={record.DoorNo}&isfindcar=2";

                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }


        #endregion

        #region 生成二维码图片 
        private KeyValuePair<bool, string> ZipQRCodes(long mallId, Dictionary<string, string> qrs, string zipFileName, string tempDir, int w = 270, int h = 270, ErrorCorrectionLevel l = ErrorCorrectionLevel.M)
        {
            var qrCodeDirectory = Server.MapPath("~/QRNavigator");
            qrCodeDirectory = System.IO.Path.Combine(qrCodeDirectory, mallId + "");
            var resultFile = System.IO.Path.Combine(qrCodeDirectory, zipFileName);
            var _tempDirectory = System.IO.Path.Combine(tempDir + mallId);
            if (!System.IO.Directory.Exists(qrCodeDirectory))
            {
                System.IO.Directory.CreateDirectory(qrCodeDirectory);
            }
            if (!System.IO.Directory.Exists(_tempDirectory))
            {
                System.IO.Directory.CreateDirectory(_tempDirectory);
            }
            foreach (var qr in qrs)
            {
                var _qr = HttpUtility.UrlDecode(qr.Value);
                var fileName = System.IO.Path.Combine(_tempDirectory, qr.Key + ".png");
                Point? point = new Point(w, h);

                int qrCodeWidth = point.HasValue ? point.Value.X : 110;
                QrEncoder qrEncoder = new QrEncoder(l);
                QrCode qrCode = new QrCode();
                qrEncoder.TryEncode(_qr, out qrCode);

                Gma.QrCodeNet.Encoding.Windows.Render.GraphicsRenderer renderer = new Gma.QrCodeNet.Encoding.Windows.Render.GraphicsRenderer(
                    new Gma.QrCodeNet.Encoding.Windows.Render.FixedCodeSize(qrCodeWidth, Gma.QrCodeNet.Encoding.Windows.Render.QuietZoneModules.Two), new SolidBrush(Color.Black), new SolidBrush(Color.White));

                FileStream strem = new FileStream(fileName, FileMode.Create);
                if (point.HasValue)
                {
                    renderer.WriteToStream(qrCode.Matrix, ImageFormat.Png, strem, point.Value);
                }
                else
                {
                    renderer.WriteToStream(qrCode.Matrix, ImageFormat.Png, strem);
                }
                strem.Close();
            }
            string err = "";
            Mc.Web.Util.Zip.ZipFile(_tempDirectory, resultFile, out err);
            if (string.IsNullOrEmpty(err))
            {
                //var _tempFiles = System.IO.Directory.GetFiles(_tempDirectory);
                //foreach (var _tf in _tempFiles)
                //{
                //    System.IO.File.Delete(_tf);
                //}
                System.IO.Directory.Delete(_tempDirectory, true);
                return new KeyValuePair<bool, string>(true, resultFile);
            }
            return new KeyValuePair<bool, string>(false, err);
        }

        #endregion
    }
}