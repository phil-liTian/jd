using Gma.QrCodeNet.Encoding;
using Mc.Custom.Entity.QROpenMallCard;
using Mc.Custom.Enum;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Util;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class QROpenMallCardController : BaseController
    {
        private string desKey = "D~p_(&%K";
        private string desKey16 = "#45fv*1iYMX}~g@)";
        private string QROpenMallCard_CardTypeConfigKey = "QROpenMallCard_CardType";

        #region 标准开卡模式 - 使用指定会员卡号
        // GET: QROpenMallCard
        //[CheckPermission(PermissionList.QROpenMallCardList)]
        public async Task<ActionResult> List(long mallID)
        {
            var mallcardTypes = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest()
            {
                MallID = mallID
            });
            if (mallcardTypes.Code == 1)
            {
                ViewBag.MallCardTypes = mallcardTypes.Data.ToDictionary(o => o.ID, p => p.Title);
            }
            ViewBag.MallID = mallID;
            return View();
        }

        //[CheckPermission(PermissionList.QROpenMallCardList)]
        public async Task<PartialViewResult> ListView(long mallID, bool? isUse, string cardNo, string mobile, string jsFunc = "List.getList", int pageSize = 10, int pageIndex = 1)
        {
            if (!CheckMallPermission(mallID))
            {
                CommonBLL.GotoError();
            }
            var tuple = await QROpenMallCardBusiness.GetList(mallID, pageSize, pageIndex, isUse, cardNo, mobile);
            ViewBag.Pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");
            return PartialView(tuple.Item1);
        }

        //[HttpGet]
        //public async Task<ActionResult> Import()
        //{
        //    return PartialView();
        //}

        [HttpPost]
        //[CheckPermission(PermissionList.QROpenMallCardEdit)]
        public async Task<ActionResult> Import(long mallID)
        {
            //获取卡级配置
            var configResult = await MallExtentionConfigBusiness.GetMallExtentionConfig(mallID, QROpenMallCard_CardTypeConfigKey);
            if (configResult == null)
            {
                return Json(new { IsSuccess = false, err = "未配置扫码开卡" });
            }
            string[] configValues = configResult.ConfigValue.Split(',');
            if (configValues.Length != 2)
            {
                return Json(new { IsSuccess = false, err = "扫码开卡配置错误" });
            }
            long cardTypeID = 0;
            long.TryParse(configValues[0], out cardTypeID);
            if (cardTypeID == 0)
            {
                return Json(new { IsSuccess = false, err = "扫码开卡配置错误" });
            }
            string cardNoPrefix = configValues[1];

            if (Request.Files.Count == 1)
            {
                string membercardTitle = "";
                var membercardTypes = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest()
                {
                    MallID = mallID
                });
                if (membercardTypes.Code == 1)
                {
                    var membercardType = membercardTypes.Data.FirstOrDefault(o => o.ID == cardTypeID);
                    if (membercardType == null)
                    {
                        return Json(new { IsSuccess = false, err = "会员卡类型不正确" });
                    }
                    membercardTitle = membercardType.Title;
                }
                var upLoadFile = Request.Files[0];
                //return Content(file.FileName);
                string fileName = upLoadFile.FileName.ToLower();
                if (fileName.EndsWith(".xls") || fileName.EndsWith(".xlsx"))
                {
                    if (!Directory.Exists(Server.MapPath("~/Temp")))
                    {
                        Directory.CreateDirectory(Server.MapPath("~/Temp"));
                    }
                    string file = Server.MapPath(string.Format("~/Temp/{0}{1}{2}", DateTime.Now.ToString("yyyy-MM-dd-HH-mm-"), new Random().Next(99), upLoadFile.FileName));
                    upLoadFile.SaveAs(file);
                    //var idList = new List<string>();
                    var cards = new List<Entity.QROpenMallCard.QROpenMallCardInfo>();
                    try
                    {
                        var dt = Mc.Web.Util.ExcelHelper.ExcelToDataTable(file, null, false);
                        var salt1s = GetSalts(dt.Rows.Count, 8);
                        //var salt2s = GetSalts(dt.Rows.Count, 8);
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            string rowData = dt.Rows[i][0] + "";
                            if (!string.IsNullOrEmpty(rowData))
                            {
                                //idList.Add(row[0] + "");
                                var cardNo = cardNoPrefix + rowData;
                                var qrData = Mc.Web.Util.Common.DesEncrypt(cardNo + salt1s[i], desKey);
                                //var qrMac = Mc.Web.Util.Common.StrToMd5(qrData + salt2s[i]);
                                cards.Add(new Entity.QROpenMallCard.QROpenMallCardInfo()
                                {
                                    MallID = mallID,
                                    CardTypeID = cardTypeID,
                                    CardTypeName = membercardTitle,
                                    CardNo = cardNo,
                                    IsUse = false,
                                    QRData = $"q={qrData}",
                                    salt1 = salt1s[i],
                                    //salt2 = salt2s[i],
                                });
                            }
                        }
                        var errList = await QROpenMallCardBusiness.Adds(cards);
                        //var errList = cards;
                        if (errList != null && errList.Count > 0)
                        {
                            string errmsg = "部分卡号已存在";
                            if (errList.Count == cards.Count)
                            {
                                errmsg = "卡号已存在";
                            }
                            if (System.IO.File.Exists(file))
                            {
                                System.IO.File.Delete(file);
                            }
                            return Json(new { IsSuccess = true, err = errmsg, data = errList.Select(o => o.CardNo) });
                        }
                    }
                    catch (Exception ex)
                    {
                        if (System.IO.File.Exists(file))
                        {
                            System.IO.File.Delete(file);
                        }
                        return Json(new { IsSuccess = false, err = ex.Message });
                    }

                    if (System.IO.File.Exists(file))
                    {
                        System.IO.File.Delete(file);
                    }
                    return Json(new { IsSuccess = true });
                }
                else
                {
                    return Json(new { IsSuccess = false, err = "请选择正确的文件" });
                }
            }
            return Json(new { IsSuccess = false, err = "未选择文件" });
        }
        //[HttpPost]
        //[CheckPermission(PermissionList.QROpenMallCardList)]
        public async Task<ActionResult> ExportZip(long mallID, bool? isUse, string cardNo, string mobile)
        {
            //获取二维码数据
            var allCards = (await QROpenMallCardBusiness.GetList(mallID, 10000, 1, isUse, cardNo, mobile)).Item1;
            if (allCards != null)
            {
                var mhost = "https://m.mallcoo.cn/";
                if (WebConfig.IsPublished == false)
                {
                    mhost = "https://m-t.mallcoo.cn/";
                }
                var allCardDic = allCards.ToDictionary(o => o.CardNo, o => $"{mhost}a/custom/{ mallID}/membercard/qropenbycard?{o.QRData}");
                string tempDir = Server.MapPath("~/Temp/QROpenMallCard/");
                var zipResult = ZipQRCodes(mallID, allCardDic, "会员卡二维码.zip", tempDir);
                if (zipResult.Key == true)
                {
                    return File(zipResult.Value, "application/x-zip-compressed", "会员卡二维码.zip");
                }
                else
                {
                    return File(Encoding.UTF8.GetBytes(zipResult.Value), "text/plan", "导出失败.txt");
                }
            }

            return File(new byte[0] { }, "text/plan", "导出失败.txt");
        }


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

        public MemoryStream QrCodeStream(string qr, int w = 270, int h = 270, ErrorCorrectionLevel l = ErrorCorrectionLevel.M)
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

            return strem;
        }

        private KeyValuePair<bool, string> ZipQRCodes(long mallId, Dictionary<string, string> qrs, string zipFileName, string tempDir, int w = 270, int h = 270, ErrorCorrectionLevel l = ErrorCorrectionLevel.M)
        {
            var qrCodeDirectory = Server.MapPath("~/Temp/QrCodes");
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

        #region 扫码开卡送礼
        /// <summary>
        /// 扫码开卡送礼 - 配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<ActionResult> SendGiftConfigEdit(long? mallId, long? id)
        {
            if (!CheckMallPermission(mallId))
            {
                CommonBLL.GotoError();
            }
            if (id.HasValue)
            {
                return View(await QROpenMallCardBusiness.GetSendGiftConfigAsync(mallId.Value, id.Value) ?? new QROpenMallCardSendGiftConfig());
            }
            return View(new QROpenMallCardSendGiftConfig());
        }
        [HttpPost]
        [ValidateInput(false)]
        public async Task<ActionResult> SendGiftConfigEdit(QROpenMallCardSendGiftConfig entity)
        {
            if (entity == null)
            {
                return Json(new WebSite.Models.ResponseModel { Success = false, Message = "参数错误" });
            }
            if (!CheckMallPermission(entity.MallID))
            {
                return Json(new WebSite.Models.ResponseModel { Success = false, Message = "没有权限" });
            }
            entity.Creator = Identity.CMSUser.Name;
            entity.CreatorID = Identity.CMSUser.ID;

            if (entity.ID == 0)
            {

                if (entity.IsRewardCoupon == true)
                {
                    entity.ConfigNo = $"QR_{Guid.NewGuid().ToString()}";
                    var cindex = 1;
                    var putInCoupons = entity.CouponRuleList.Select(e =>
                    {
                        return new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity
                        {
                            CardVoucherRuleID = e.RuleID,
                            EDMaxGet = e.PutInCount,
                            EPMaxGet = e.RewardCount,
                            IsEPMaxGetInfinite = true,
                            IsEDMaxGetInfinite = true,
                            PutInChannelID = 18,
                            StoreCount = e.PutInCount,
                            ThirdPartyID = entity.ConfigNo,
                            ThirdPartyItemID = (cindex++),
                            ThirdPartyName = entity.Name,
                            Type = CouponCenter.Enum.CardVoucherType.Coupon,
                        };
                    }).ToList();
                    // 券投放操作
                    var putInRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam
                    {
                        AddPutInCoupon = putInCoupons,
                        MallID = entity.MallID,
                        UserID = Identity.CMSUser.ID,
                        UserName = Identity.CMSUser.Name,
                    });
                    if (putInRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                    {
                        if (!string.IsNullOrEmpty(putInRes.Data.FailKey))
                        {
                            return Json(new WebSite.Models.ResponseModel { Success = false, Message = $"券投放失败{putInRes.Message}" });
                        }
                        foreach (var putInData in putInRes.Data.ItemResult.Values)
                        {
                            var putInCoupon = entity.CouponRuleList.FirstOrDefault(e => e.RuleID == putInData.CardVoucherRuleID);
                            putInCoupon.PutID = putInData.PutInID;
                        }
                    }
                    else
                    {
                        return Json(new WebSite.Models.ResponseModel { Success = false, Message = $"券投放失败{putInRes.Message}" });
                    }
                }

                await QROpenMallCardBusiness.SaveSendGiftConfigAsync(entity);
                if (entity.IsSingelQR == true)
                {
                    //生成单码
                    string salt = GetSalts(1, 16).First();
                    string vCodeData = $"{entity.ID}_{salt}";
                    entity.QRData = vCodeData.DES64Encrypt(desKey);
                    await QROpenMallCardBusiness.SaveSendGiftConfigAsync(entity, true);
                }
                else
                {
                    //创建对应名额的空领取记录
                    var vCodeDic = await BuildSendGiftRecordByConfig(entity);
                    //保存到数据库
                    await QROpenMallCardBusiness.SaveSendGiftRecordListAsync(vCodeDic.Values);
                }
            }
            else
            {
                await QROpenMallCardBusiness.SaveSendGiftConfigAsync(entity);
            }

            return Json(new WebSite.Models.ResponseModel { Success = true });
        }

        /// <summary>
        /// 生成空领取记录
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        private async Task<Dictionary<string, QROpenMallCardSendGiftRecord>> BuildSendGiftRecordByConfig(QROpenMallCardSendGiftConfig config)
        {
            Dictionary<string, QROpenMallCardSendGiftRecord> vCodeDic = new Dictionary<string, QROpenMallCardSendGiftRecord>();
            if (config.Num > 0)
            {
                var salts = GetSalts(config.Num, 8);
                var vcodes = GetSalts(config.Num, 8);
                for (int i = 0; i < config.Num; i++)
                {
                    var salt = salts[i];
                    var vcode = vcodes[i];

                    var vCodeData = $"{config.ID}_{vcode}_{salt}";

                    var qrVCodeData = vCodeData.DES64Encrypt(desKey);
                    if (vCodeDic.ContainsKey(vcode))
                    {
                        //如果存在重复值则重试
                        i--;
                        continue;
                    }
                    vCodeDic.Add(vcode, new QROpenMallCardSendGiftRecord()
                    {
                        ConfigID = config.ID,
                        MallID = config.MallID,
                        VCode = vcode,
                        Salt1 = salt,
                        QRData = qrVCodeData,
                    });
                }
            }
            return vCodeDic;
        }


        /// <summary>
        /// 扫码开卡送礼 - 配置列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<ActionResult> SendGiftConfigList(long? mallId)
        {
            if (!CheckMallPermission(mallId))
            {
                CommonBLL.GotoError();
            }
            return View();
        }
        /// <summary>
        /// 扫码开卡送礼 - 配置列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="status"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        public async Task<ActionResult> SendGiftConfigListView(long? mallId, bool? isSingelQR, BasicStatus? status, string jsFunc = "List.getList", int pageSize = 10, int pageIndex = 1)
        {
            if (!CheckMallPermission(mallId))
            {
                CommonBLL.GotoError();
            }
            var tuple = await QROpenMallCardBusiness.GetSendGiftConfigListAsync(mallId.Value, isSingelQR, status, pageIndex, pageSize);
            ViewBag.Pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");
            return PartialView(tuple.Item1);
        }

        /// <summary>
        /// 导出二维码
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="configId"></param>
        /// <returns></returns>
        public async Task<ActionResult> SendGiftConfigQRExport(long mallID, long? configId)
        {
            if (mallID < 1 || configId.HasValue == false || configId.Value < 1)
            {
                return File(new byte[0] { }, "text/plan", "导出失败.txt");
            }
            var config = await QROpenMallCardBusiness.GetSendGiftConfigAsync(mallID, configId.Value);
            if (config == null)
            {
                return File(new byte[0] { }, "text/plan", "导出失败.txt");
            }
            var mhost = WebConfig.SiteDomain_CustomM;
            //二维码链接拼接
            using (var stream = QrCodeStream($"{mhost}{mallID}/HL/QRActivity?Type=1&QRData={config.QRData}", 1000, 1000, ErrorCorrectionLevel.M))
            {
                return File(stream.ToArray(), "file/image", $"{config.Name}.png");
            }
        }

        /// <summary>
        /// 扫码开卡送礼 - 配置
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> SendGiftConfigChangeStatus(QROpenMallCardSendGiftConfig entity)
        {
            if (!CheckMallPermission(entity.MallID))
            {
                throw new Models.Exceptions.MallPermissionException();
            }
            entity.Updator = Identity.CMSUser.Name;
            entity.UpdatorID = Identity.CMSUser.ID;
            var flag = await QROpenMallCardBusiness.SendGiftConfigChangeStatus(entity);
            return JsonResult(new { success = flag });
        }



        /// <summary>
        /// 扫码开卡送礼 - 记录列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<ActionResult> SendGiftRecordList(long? mallId, long? configId)
        {
            if (!CheckMallPermission(mallId))
            {
                CommonBLL.GotoError();
            }
            ViewBag.ConfigID = configId;
            ViewBag.IsSingelQR = true;
            if (mallId.HasValue && configId.HasValue && configId.Value > 0)
            {
                var config = await QROpenMallCardBusiness.GetSendGiftConfigAsync(mallId.Value, configId.Value);
                if (config != null)
                {
                    ViewBag.IsSingelQR = config.IsSingelQR;
                }
            }
            return View();
        }
        /// <summary>
        /// 扫码开卡送礼 - 记录列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="isRun"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        public async Task<ActionResult> SendGiftRecordListView(long? mallId, long? configId, bool? isUse, string jsFunc = "List.getList", int pageSize = 10, int pageIndex = 1)
        {
            if (!CheckMallPermission(mallId))
            {
                CommonBLL.GotoError();
            }
            ViewBag.IsSingelQR = true;
            if (mallId.HasValue && configId.HasValue && configId.Value > 0)
            {
                var config = await QROpenMallCardBusiness.GetSendGiftConfigAsync(mallId.Value, configId.Value);
                if (config != null)
                {
                    ViewBag.IsSingelQR = config.IsSingelQR;
                }
            }
            var tuple = await QROpenMallCardBusiness.GetSendGiftRecordListAsync(mallId.Value, configId, isUse, pageIndex, pageSize);
            ViewBag.Pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)tuple.Item2, jsFunc + "({0})");
            return PartialView(tuple.Item1);
        }

        /// <summary>
        /// 导出二维码
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="configId"></param>
        /// <param name="isUse"></param>
        /// <returns></returns>
        public async Task<ActionResult> SendGiftRecordExportZip(long mallID, long? configId, bool? isUse)
        {
            if (mallID < 1 || configId.HasValue == false || configId.Value < 1)
            {
                return File(new byte[0] { }, "text/plan", "导出失败.txt");
            }
            var config = await QROpenMallCardBusiness.GetSendGiftConfigAsync(mallID, configId.Value);
            if (config == null)
            {
                return File(new byte[0] { }, "text/plan", "导出失败.txt");
            }
            //获取二维码数据
            var allRecords = await QROpenMallCardBusiness.GetSendGiftRecordListAsync(mallID, configId, isUse);
            if (allRecords != null)
            {
                var mhost = WebConfig.SiteDomain_CustomM;
                //二维码链接拼接
                var allRecordDic = allRecords.ToDictionary(o => $"{config.Name}_{o.ID.ToString()}", o => $"{mhost}{mallID}/HL/QRActivity?Type=0&QRData={o.QRData}");

                string tempDir = Server.MapPath("~/Temp/QROpenMallCardSendGift/");
                string fileName = $"{config.Name}{(isUse.HasValue ? (isUse.Value == true ? "-已使用" : "-未使用") : "")}_{DateTime.Now.ToString("yyyy_MM-_dd_HH_mm_ss")}.zip";
                var zipResult = ZipQRCodes(mallID, allRecordDic, fileName, tempDir);
                if (zipResult.Key == true)
                {
                    return File(zipResult.Value, "application/x-zip-compressed", fileName);
                }
                else
                {
                    return File(Encoding.UTF8.GetBytes(zipResult.Value), "text/plan", "导出失败.txt");
                }
            }

            return File(new byte[0] { }, "text/plan", "导出失败.txt");
        }

        /// <summary>
        /// 导出参与记录
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="configId"></param>
        /// <param name="isUse"></param>
        /// <returns></returns>
        public async Task<ActionResult> SendGiftRecordExport(long mallID, long? configId, bool? isUse)
        {

            try
            {

                if (mallID < 1 || configId.HasValue == false || configId.Value < 1)
                {
                    return File(new byte[0] { }, "text/plan", "导出失败.txt");
                }
                var config = await QROpenMallCardBusiness.GetSendGiftConfigAsync(mallID, configId.Value);
                if (config == null)
                {
                    return File(new byte[0] { }, "text/plan", "导出失败.txt");
                }
                //获取二维码数据
                var datas = await QROpenMallCardBusiness.GetSendGiftRecordListAsync(mallID, configId, isUse);

                using (var memoryStream = ExportUtil.Export3(datas))
                {
                    var fileName = $"{config.Name}_{DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss")}.xlsx";
                    var base64Str = Convert.ToBase64String(memoryStream.ToArray());
                    return Json(new { code = "success", data = base64Str, name = fileName }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    code = "error",
                    message = "无数据",
                    ex = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }

        #endregion

        private List<string> GetSalts(int num, int length)
        {
            var results = new List<string>();
            char[] dic = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray();
            RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider();
            StringBuilder sb = new StringBuilder();

            for (int _i = 0; _i < num; _i++)
            {
                byte[] data = new byte[8];
                int max = dic.Length - 1;
                for (int i = 0; i < length; i++)
                {
                    rng.GetBytes(data);
                    int rnd = (int)Math.Round(Math.Abs(BitConverter.ToInt64(data, 0)) / (decimal)long.MaxValue * max, 0);
                    sb.Append(dic[rnd]);
                }
                results.Add(sb.ToString());
                sb.Clear();
            }

            return results;
        }
        /// <summary>
        /// 获取盐 无大写字母
        /// </summary>
        /// <param name="num"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        private List<string> GetSaltsNoUpper(int num, int length)
        {
            var results = new List<string>();
            char[] dic = "0123456789abcdefghijklmnopqrstuvwxyz".ToCharArray();
            RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider();
            StringBuilder sb = new StringBuilder();

            for (int _i = 0; _i < num; _i++)
            {
                byte[] data = new byte[8];
                int max = dic.Length - 1;
                for (int i = 0; i < length; i++)
                {
                    rng.GetBytes(data);
                    int rnd = (int)Math.Round(Math.Abs(BitConverter.ToInt64(data, 0)) / (decimal)long.MaxValue * max, 0);
                    sb.Append(dic[rnd]);
                }
                results.Add(sb.ToString());
                sb.Clear();
            }

            return results;
        }
    }
}