using Mc.Content.MP.WebSite.Util;
using Mc.Mall.MP.Business;
using Mc.Web.Util;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Web;
using ZXing.QrCode.Internal;

namespace Mc.Content.MP.WebSite.Controllers
{
    /// <summary>
    /// 公共服务（不继承BaseController）
    /// </summary>
    public class ServiceController : Controller
    {
        #region 获取图片上传配置路径

        /// <summary>
        /// 获取图片上传配置路径
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public JsonResult GetPicUploadConfig()
        {
            //2015-04图片上传地址整合
            string UploadBasePath = CommonBLL.UploadBasePath;
            string DynamicImagePath = CommonBLL.DynamicImagePath;

            return Json(new { UploadBasePath = UploadBasePath, DynamicImagePath = DynamicImagePath });
        }
        #endregion

        #region 生成二维码
        /// <summary>
        /// 生成二维码
        /// </summary>
        /// <param name="queryString"></param>
        /// <param name="width"></param>
        /// <param name="height"></param>
        /// <returns></returns>
        public FileContentResult GeneralQrCode(string queryString, int width, int height)
        {
            var qrcode = Web.Util.QRCode.CreateQrCodeImg(queryString, width, height, errorCorrectionLevel: ErrorCorrectionLevel.H);
            return File(qrcode, "image/png");
        }
        #endregion

        #region 获取商户下拉列表
        [HttpPost]
        public JsonResult GetShopList(long? mallId, string name, int limit, bool isAllStatus = false)
        {
            var shopList = ShopBusiness.GeShopList(mallId.Value, name, limit: limit, isAllStatus: isAllStatus);

            if (shopList == null || !shopList.Any())
                return Json(new { total = 0, shops = new List<object>() });

            var dataList = new List<object>();
            foreach (var shop in shopList)
            {
                dataList.Add(new
                {
                    ID = shop.ID,
                    Name = shop.Name,
                });
            }

            return Json(new { total = dataList.Count, shops = dataList });
        }

        #endregion

        #region 获取商户下拉列表
        [HttpPost]
        public JsonResult GetShopListV2(long? mallId, string name, int limit)
        {
            var shopList = ShopBusiness.GeShopListV2(mallId.Value, name, limit: limit);

            if (shopList == null || !shopList.Any())
                return Json(new { total = 0, shops = new List<object>() });

            var dataList = new List<object>();
            foreach (var shop in shopList)
            {
                dataList.Add(new
                {
                    ID = shop.ID,
                    Name = shop.Name,
                });
            }

            return Json(new { total = dataList.Count, shops = dataList });
        }

        #endregion


        #region 刷数据


        #endregion

    }
}