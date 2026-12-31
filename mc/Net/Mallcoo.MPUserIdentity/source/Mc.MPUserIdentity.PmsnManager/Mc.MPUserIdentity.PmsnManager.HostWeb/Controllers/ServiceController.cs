using Gma.QrCodeNet.Encoding;
using Mc.MPUserIdentity.Business;
using Mc.MPUserIdentity.PmsnManager.HostWeb.Filters;
using Mc.Web.Util;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Mc.MPUserIdentity.PmsnManager.HostWeb.Controllers
{
    [TracingLog]
    public class ServiceController : Controller
    {
        /// <summary>
        /// 查询SPMall库
        /// </summary>
        SPMallBiz spMallBiz = new SPMallBiz();

        /// <summary>
        /// 站点列表
        /// </summary>
        SiteBiz siteBiz = new SiteBiz();


        /// <summary>
        /// 查找商场
        /// </summary>
        /// <param name="name"></param>
        /// <param name="city"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public JsonResult GetMallList(string name, string city = null, int limit = 10)
        {
            List<object> dataList = new List<object>();

            var mallList = spMallBiz.GetMallList(city, name, 1, limit);
            if (mallList != null)
            {
                foreach (var mall in mallList)
                {
                    dataList.Add(new
                    {
                        ID = mall.ID,
                        Name = mall.Name,
                        FullName = !string.IsNullOrWhiteSpace(city) ? string.Format("{0}|[{1}]|{2}", mall.City, mall.ID, mall.Name) : string.Format("[{0}]|{1}", mall.ID, mall.Name),
                        Logo = mall.Logo ?? "",
                    });
                }
            }

            return Json(new { total = mallList.Count(), malls = dataList });
        }
        /// <summary>
        /// 获取商家列表数据（Suggest Metronic）
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult GetShopList(long? mallId, string name, int limit, bool isMustMalID = false)
        {
            List<object> dataList = new List<object>();
            if (isMustMalID & (!mallId.HasValue || mallId.Value < 1))
            {
                return Json(new { total = 0, shops = dataList });
            }
            long mid = 0;
            if (mallId.HasValue && mallId.Value > 0)
            {
                mid = mallId.Value;
            }
            var shopList = spMallBiz.GetShopList(mid, name, limit);

            if (shopList != null)
            {
                foreach (var shop in shopList)
                {
                    dataList.Add(new
                    {
                        shop.ID,
                        shop.Name,
                        FullName = string.Format("[{0}]{1}", shop.ID, shop.Name),
                        Logo = shop.Logo ?? "",
                    });
                }
            }

            return Json(new { total = shopList.Count(), shops = dataList });
        }

        /// <summary>
        /// 获取站点列表
        /// </summary>
        /// <param name="name"></param>
        /// <param name="limit"></param>
        /// <param name="listSiteID"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult GetSiteList(string name, int limit, List<long> listSiteID)
        {
            List<object> dataList = new List<object>();
            long count = 0;
            var siteList = siteBiz.GetSiteList(out count, name, null, false, 1, limit);
            if (listSiteID != null && listSiteID.Count > 0)
            {
                siteList = siteList.FindAll(x => listSiteID.Contains(x.ID));
            }
            if (siteList != null)
            {
                foreach (var siteModel in siteList)
                {
                    dataList.Add(new
                    {
                        ID = siteModel.ID,
                        Name = siteModel.Name,
                        FullName = siteModel.Name,
                    });
                }
            }

            return Json(new { total = siteList.Count(), malls = dataList });
        }


        /// <summary>
        /// 生成二维码图片
        /// </summary>
        /// <param name="qr"></param>
        /// <param name="w"></param>
        /// <param name="h"></param>
        /// <param name="l"></param>
        /// <returns></returns>
        public FileContentResult QrCode(string qr, int w, int h, ErrorCorrectionLevel l = ErrorCorrectionLevel.M, int isPreview = 0)
        {
            MemoryStream strem = QRCode.CreateQrStream(qr, new System.Drawing.Point(w, h), l);

            return File(strem.ToArray(), "image/png");
        }

        /// <summary>
        /// 查找子集团
        /// </summary>
        /// <param name="groupIds">集团ID</param>
        /// <param name="subGroupIds">子集团ID</param>
        /// <returns></returns>
        public JsonResult GetSubGroupList(string subGroupIds = null, string groupIds = null)
        {
            List<object> dataList = new List<object>();
            var subGroupIdList = new List<long>();
            var groupIDList = new List<long>();
            if (!string.IsNullOrWhiteSpace(subGroupIds))
            {
                subGroupIdList = subGroupIds.Split(',').Select(x => long.Parse(x)).ToList();
            }
            if (!string.IsNullOrWhiteSpace(groupIds))
            {
                groupIDList = groupIds.Split(',').Select(x => long.Parse(x)).ToList();
            }
            var subGroupList = spMallBiz.GetSubGroup(subGroupIdList, groupIDList);
            if (subGroupList != null && subGroupList.Count > 0)
            {
                foreach (var subGroup in subGroupList)
                {
                    dataList.Add(new
                    {
                        subGroup.ID,
                        subGroup.Name
                    });
                }
            }
            return Json(new { total = subGroupList.Count(), subGroups = dataList });
        }

        /// <summary>
        /// 查找商场
        /// </summary>
        /// <param name="groupIds">集团ID</param>
        /// <param name="subGroupIds">子集团ID</param>
        /// <returns></returns>
        public JsonResult GetMallListWithSubGroup(string mallIds = null, List<long?> subGroupIds = null)
        {
            List<object> dataList = new List<object>();
            var mallIdList = new List<long>();
            //var subGroupIDList = new List<long?>();
            var groupIDList = new List<long?>();
            if (!string.IsNullOrWhiteSpace(mallIds))
            {
                mallIdList = mallIds.Split(',').Select(x => long.Parse(x)).ToList();
            }
            var mallList = spMallBiz.GetMall(mallIdList, subGroupIds);
            if (mallList != null && mallList.Count > 0)
            {
                foreach (var mall in mallList)
                {
                    dataList.Add(new
                    {
                        mall.ID,
                        mall.Name,
                        FullName = string.Format("[{0}]|{1}", mall.ID, mall.Name),
                        Logo = mall.Logo ?? "",
                    });
                }
            }
            return Json(new { total = mallList.Count(), malls = dataList });
        }

        /// <summary>
        /// 查询集团商场列表（选择器使用）
        /// </summary>
        /// <param name="name"></param>
        /// <param name="city"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public JsonResult GetMallGroupList(string name, int limit = 10)
        {
            List<object> dataList = new List<object>();

            var mallGroupList = spMallBiz.GetMallGroupList(name, 1, limit);
            if (mallGroupList != null)
            {
                foreach (var mallGroup in mallGroupList)
                {
                    dataList.Add(new
                    {
                        ID = mallGroup.ID,
                        Name = mallGroup.Name,
                        FullName = string.Format("[{0}]|{1}", mallGroup.ID, mallGroup.Name),
                        Logo = mallGroup.Logo ?? "",
                    });
                }
            }

            return Json(new { total = mallGroupList.Count(), mallGroups = dataList });
        }
    }

}