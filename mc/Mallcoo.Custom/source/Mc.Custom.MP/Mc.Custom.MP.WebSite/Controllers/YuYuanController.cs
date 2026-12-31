using Gma.QrCodeNet.Encoding;
using Gma.QrCodeNet.Encoding.Windows.Render;
using Mc.Custom.Entity.YuYuan;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Models.YuYuan;
using Mc.Custom.MP.WebSite.Util;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class YuYuanController : BaseController<YuYuanBusiness>
    {
        // 设备列表
        [CheckPermission(PermissionList.YYXiaoDianDevice)]
        public ActionResult DeviceList()
        {
            return View();
        }
        //设备列表视图
        [CheckPermission(PermissionList.YYXiaoDianDevice)]
        public async Task<ActionResult> DeviceListView(long mallid, long? searchShopid, string shopname, string deviceid, string jsFunc, int pageIndex, int pageSize)
        {
            var tuple = await baseBusiness.GetDeviceList(mallid, searchShopid, shopname, deviceid, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(tuple.Item1);

        }
        //导入设备
        public async Task<ActionResult> ImportDevice(HttpPostedFileBase file, long mallid)
        {
            var errData = new List<ErrorOrgModel>();
            var sumCount = 0;
            var failCount = 0;
            var successCount = 0;
            var insertList = new List<XiaoDianDevice>();
            if (file != null)
            {
                XSSFWorkbook wookbook = new XSSFWorkbook(file.InputStream);
                ISheet sheet = wookbook.GetSheetAt(0);
                for (int i = 1; i < sheet.PhysicalNumberOfRows; i++)
                {
                    sumCount++;//累加总数
                    var row = sheet.GetRow(i);
                    var shopIdStr = isNullVal(row.GetCell(0));
                    var shopName = isNullVal(row.GetCell(1));
                    var deviceId = isNullVal(row.GetCell(2));
                    try
                    {
                        long shopid = 0;
                        if (string.IsNullOrEmpty(shopIdStr))
                        {
                            errData.Add(new ErrorOrgModel()
                            {
                                LineNum = i + 1,
                                ShopID = shopIdStr,
                                DeviceId = deviceId,
                                ErrMsg = "门店ID必须填写"
                            });
                            failCount++;//累计错误数量
                            continue;
                        }
                        try
                        {
                            shopid = Int64.Parse(shopIdStr);
                        }
                        catch (Exception ex)
                        {
                            errData.Add(new ErrorOrgModel()
                            {
                                LineNum = i + 1,
                                ShopID = shopIdStr,
                                DeviceId = deviceId,
                                ErrMsg = "请输入正确的门店ID"
                            });
                            failCount++;//累计错误数量
                            continue;
                        }
                        if (string.IsNullOrEmpty(deviceId))
                        {
                            errData.Add(new ErrorOrgModel()
                            {
                                LineNum = i + 1,
                                ShopID = shopIdStr,
                                DeviceId = deviceId,
                                ErrMsg = "设备ID必须填写"
                            });
                            failCount++;//累计错误数量
                            continue;
                        }
                        var entity = new XiaoDianDevice()
                        {
                            ShopId = shopid,
                            DeviceId = deviceId,
                            ShopName = shopName,
                            MallID = mallid,
                        };
                        var result = await baseBusiness.UpdateDevice(entity);
                        if (result.Item1)//更新成功
                        {
                            successCount++;
                        }
                        else //新增
                        {
                            if (insertList.Exists(x => x.DeviceId == entity.DeviceId))
                            {
                                errData.Add(new ErrorOrgModel()
                                {
                                    LineNum = i + 1,
                                    ShopID = shopIdStr,
                                    DeviceId = deviceId,
                                    ErrMsg = "该设备已经存在"
                                });
                                failCount++;//累计错误数量
                            }
                            else
                            {
                                entity.IsDel = false;
                                entity.CreateTime = entity.UpdateTime = DateTime.Now;
                                entity.UpdatorID = entity.UpdatorID = Identity.CMSUser.ID;
                                entity.Updator = entity.Updator = Identity.CMSUser.Name;
                                insertList.Add(entity);
                            }

                        }
                    }
                    catch (Exception ex)
                    {
                        errData.Add(new ErrorOrgModel()
                        {
                            LineNum = i + 1,
                            ShopID = shopIdStr,
                            DeviceId = deviceId,
                            ErrMsg = ex.Message
                        });
                        failCount++;//累计错误数量
                    }
                }
                if (insertList.Count > 0)
                { //大于0执行新增
                    await baseBusiness.BatchDevice(insertList);
                }
                if (errData.Count > 0)
                {
                    using (var stream = ExportUtil.Export(errData))
                    {
                        var fileName = string.Format("小电设备导入错误{0}.xlsx", DateTime.Now.ToString("yyyyMMddHHmmss"));
                        var base64Str = Convert.ToBase64String(stream.ToArray());
                        return JsonResult(new { success = false, errData = base64Str, sumCount, failCount, successCount, fileName });
                    }
                }
                return Json(new { success = true });
            }
            return JsonResult(new { success = false, message = "上传的文件不正确" });
        }
        /// <summary>
        /// 格式化表单单元格数据
        /// </summary>
        private string isNullVal(ICell cell)
        {
            if (cell == null)
                return "";
            return cell.ToString().Trim();
        }
        /// <summary>
        /// 删除设备
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> DeleteDevice(long mallid, long id)
        {
            var res = await baseBusiness.DeleteDevice(mallid, id);
            return Json(new { success = res.Item1, err = res.Item2 });
        }
        /// <summary>
        /// 导出设备二维码
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="isUse"></param>
        /// <param name="cardNo"></param>
        /// <param name="mobile"></param>
        /// <param name="type">1:二维码包，2：表格</param>
        /// <returns></returns>
        public async Task<ActionResult> ExportDeviceQR(long mallid, long? searchShopid, string shopname, string deviceid, int type = 1)
        {
            //获取二维码数据
            var alldevices = await baseBusiness.GetList(mallid, searchShopid, shopname, deviceid);
            if (alldevices != null)
            {
                var allCardDic = alldevices.Select(item => new XiaoDianOrModel()
                {
                    ShopName = item.ShopName,
                    ShopID = item.ShopId,
                    DeviceId = item.DeviceId,
                    OrCodeUrl = $"{WebConfig.SiteDomain_CustomM}{mallid}/yuyuan/xiaodian?shopid={item.ShopId}&deviceid={item.DeviceId}"

                }).ToList();
                if (type == 1)
                {
                    string tempDir = Server.MapPath("~/Temp/yuyuanXiaoDianQr/");
                    var zipResult = ZipQRCodes(mallid, allCardDic, $"小电设备二维码{DateTime.Now.ToString("yyyyMMddHHmmss")}.zip", tempDir,280,280);
                    if (zipResult.Key == true)
                    {
                        return File(zipResult.Value, "application/x-zip-compressed", $"小电设备二维码{DateTime.Now.ToString("yyyyMMddHHmmss")}.zip");
                    }
                    else
                    {
                        return File(Encoding.UTF8.GetBytes(zipResult.Value), "text/plan", "导出失败.txt");
                    }
                }
                else if (type == 2)
                {
                    using (var stream = ExportUtil.Export(allCardDic))
                    {
                        var fileName = string.Format("小电设备二维码{0}.xlsx", DateTime.Now.ToString("yyyyMMddHHmmss"));
                        return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                    }

                }
            }
            return File(new byte[0] { }, "text/plan", "导出失败.txt");
        }
        private KeyValuePair<bool, string> ZipQRCodes(long mallId, List<XiaoDianOrModel> qrs, string zipFileName, string tempDir, int w = 270, int h = 270, ErrorCorrectionLevel l = ErrorCorrectionLevel.M)
        {
            var qrCodeDirectory = Server.MapPath("~/Temp/yuyuanXiaoDianQrCodes/");
            qrCodeDirectory = System.IO.Path.Combine(qrCodeDirectory+ mallId + "");
            var resultFile = System.IO.Path.Combine(qrCodeDirectory, zipFileName);
            var _tempDirectory = System.IO.Path.Combine(tempDir + mallId);
            if (System.IO.Directory.Exists(qrCodeDirectory))
            {
                System.IO.Directory.Delete(qrCodeDirectory, true);
            }
            System.IO.Directory.CreateDirectory(qrCodeDirectory);
            if (!System.IO.Directory.Exists(_tempDirectory))
            {
                System.IO.Directory.CreateDirectory(_tempDirectory);
            }
            foreach (var qr in qrs)
            {
               
                getImage(_tempDirectory, qr, w,h);
            }
            string err = "";
            Mc.Web.Util.Zip.ZipFile(_tempDirectory, resultFile, out err);
            if (string.IsNullOrEmpty(err))
            {
                System.IO.Directory.Delete(_tempDirectory, true);
                return new KeyValuePair<bool, string>(true, resultFile);
            }
            return new KeyValuePair<bool, string>(false, err);
        }
        private void getImage(string _tempDirectory, XiaoDianOrModel item, int w,int h)
        {
            string invalid = new string(Path.GetInvalidFileNameChars());
            var name = $"{item.ShopID}+{item.ShopName}+{item.DeviceId}";
            foreach (char c in invalid)
            {
                name = name.Replace(c.ToString(), "");
            }
            var fileName = System.IO.Path.Combine(_tempDirectory, name + ".png");
            using (FileStream strem = new FileStream(fileName, FileMode.Create))
            {
                var height = 454;
                if (GetStrLength($"门店名称:{item.ShopName}") > 20)
                { //需要计算画布大小

                    height = GetBitmapHeight(item, w);
                }
                Point? point = new Point(w, h);
                int qrCodeWidth = point.HasValue ? point.Value.X : 110;
                #region 创建画布
                Bitmap bitmap = new Bitmap(w+80, height);
                Graphics g = Graphics.FromImage(bitmap);
                SolidBrush solidBrush = new SolidBrush(Color.Black);
                g.FillRectangle(new SolidBrush(Color.White), 0, 0, 500, 600);
                #endregion
                #region 生成二维码
                var encoder = new QrEncoder(ErrorCorrectionLevel.M);
                QrCode qrCode = encoder.Encode(item.OrCodeUrl);
                GraphicsRenderer render = new GraphicsRenderer(new FixedCodeSize(qrCodeWidth, QuietZoneModules.Two), Brushes.Black, Brushes.White);
                #endregion
                #region 画图
                var heightY = 20 + w + 30;
                render.Draw(g, qrCode.Matrix, new Point(40, 20));
                Brush fontBrush = SystemBrushes.ControlText;

                var size = g.MeasureString($"设备号:{item.DeviceId}", new Font("宋体", 18), w);

                g.DrawString($"设备号:{item.DeviceId}", new Font("宋体", 18), fontBrush, new RectangleF() { Size = size, X = 40, Y = heightY });

                heightY = heightY + 12 + (int)size.Height;

                size = g.MeasureString($"门店ID:{item.ShopID}", new Font("宋体", 18), w);
                g.DrawString($"门店ID:{item.ShopID}", new Font("宋体", 18), fontBrush, new RectangleF() { Size = size, X = 40, Y = heightY });

                heightY = heightY + 12 + (int)size.Height;

                size = g.MeasureString($"门店名称:{item.ShopName}", new Font("宋体", 18), w);
                g.DrawString($"门店名称:{item.ShopName}", new Font("宋体", 18), fontBrush, new RectangleF() { Size = size, X = 40, Y = heightY });
                #endregion
                #region 图片保存在流里面
                bitmap.Save(strem, ImageFormat.Png);
                #endregion
            }
        }
        /// <summary>
        /// 获取画布的高度
        /// </summary>
        /// <returns></returns>
        private int GetBitmapHeight(XiaoDianOrModel item,int w)
        {
            Bitmap bitmap = new Bitmap(100, 100);
            Graphics g = Graphics.FromImage(bitmap);
            var height = 20 + w + 30;
            var size = g.MeasureString($"设备号:{item.DeviceId}", new Font("宋体", 18), w);
            height = (int)size.Height + 12 + height;
            size = g.MeasureString($"门店ID:{item.ShopID}", new Font("宋体", 18), w);
            height = (int)size.Height + 12 + height;
            size = g.MeasureString($"门店名称:{item.ShopName}", new Font("宋体", 18), w);
            height = (int)size.Height + 20 + height;
            return height;
        }
        /// <summary>
        /// 获取英文的长度
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        private int GetStrLength(string str)
        {
            if (string.IsNullOrEmpty(str)) return 0;
            ASCIIEncoding ascii = new ASCIIEncoding();
            int tempLen = 0;
            byte[] s = ascii.GetBytes(str);
            for (int i = 0; i < s.Length; i++)
            {
                if ((int)s[i] == 63)
                {
                    tempLen += 2;
                }
                else
                {
                    tempLen += 1;
                }
            }
            return tempLen;
        }
        //测试
        public ActionResult getqrcode(string url)
        {
            Point? point = new Point(270, 270);
            int qrCodeWidth = point.HasValue ? point.Value.X : 110;
            MemoryStream ms = new MemoryStream();
            //Bitmap bitmap = new Bitmap(500, 600);
            //Graphics g = Graphics.FromImage(bitmap);
            //SolidBrush solidBrush = new SolidBrush(Color.Black);
            //g.FillRectangle(new SolidBrush(Color.White), 0, 0, 500, 600);
            //// g.DrawImage(getqrcode(url, qrCodeWidth),115, 100);
            //g.DrawString("394732487",new Font("宋体",14) ,solidBrush,115,100);
            //bitmap.Save(ms, ImageFormat.Jpeg);
            byte[] newBete = ms.ToArray();
            return File(newBete, @"image/jpeg");
        }

        // 设备用户列表
        [CheckPermission(PermissionList.YYXiaoDianMemer)]
        public ActionResult XiaoDianMemerList()
        {
            return View();
        }

        //设备用户列表视图
        [CheckPermission(PermissionList.YYXiaoDianMemer)]
        public async Task<ActionResult> XiaoDianMemerListView(long mallid, long? searchShopid, string shopname, string deviceid, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var tuple = await baseBusiness.GetXiaoDianMemberList(mallid, searchShopid, shopname, deviceid, pageIndex, pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");
            ViewBag.pager = pager;
            return View(tuple.Item1);

        }
        /// <summary>
        /// 批量删除设备
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> BatchDeleteDevice(long mallid, List<long> ids)
        {
            var res = await baseBusiness.BatchDeleteDevice(mallid, ids);
            return Json(new { success = res.Item1, err = res.Item2 });
        }
    }
}