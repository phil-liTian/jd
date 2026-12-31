using Mc.Custom.Entity.THGC;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class THGCController :  BaseController<THGCBusiness>
    {
        // GET: THGC
        [CheckPermission(Util.PermissionList.OnTrial)]
        public ActionResult OnTrialProductIndex()
        {
            return View();
        }

        [CheckPermission(Util.PermissionList.OnTrial)]
        public async Task<ActionResult> OnTrialProductList(long? mallId,string Name,int? Status,  string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            if (mallId == null)
            {
                mallId = Identity.MallID;
            }
            var data = await baseBusiness.SearchOnTrialProduct(mallId.Value, Name, Status, pageIndex, pageSize);
            var list = data.Item1;
            var count = (int)data.Item2;
            var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            ViewBag.list = list;
            ViewBag.pager = pager;
            return View();
        }
        /// <summary>
        /// 试用商品导出
        /// </summary> 
        /// <returns></returns>
        [CheckPermission(Util.PermissionList.OnTrial)]
        public async Task<ActionResult> OnTrialProductListDownLoad(long? mallId, string Name, int? Status)
        {
            if (mallId == null)
            {
                mallId = Identity.MallID;
            }
            var tab = await baseBusiness.SearchOnTrialProduct(mallId.Value, Name, Status);

            #region 直接下载
            try
            {
                using (var stream = ExportUtil.Export(tab.Item1))
                {
                    var fileName = string.Format("试用礼品列表{0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { IsSuccess = false, err = ex.Message }, JsonRequestBehavior.AllowGet);
            }
            #endregion
        }


        [CheckPermission(Util.PermissionList.OnTrial)]
        public async Task<ActionResult> EditOnTrialProduct(long mallid,long? id,bool Copy=false)
        {
            OnTrialProduct entity = null;
            if (id.HasValue)
            {
                entity =await baseBusiness.GetById(mallid, id.Value);
            }
            if (entity == null)
            {
                entity = new OnTrialProduct();
            }
            ViewBag.entity = entity;


            var MemberCardConfig = await Mc.ClientUser.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest()
            {
                MallID = mallid
            });
            if(MemberCardConfig.Code==1&& MemberCardConfig.Data != null)
            {
                ViewBag.MemberCardConfig = MemberCardConfig.Data;
            }

            return View();
        }


        [CheckPermission(Util.PermissionList.OnTrial)]
        public async Task<JsonResult> SaveOnTrialProduct(OnTrialProduct entity)
        {
            var result = await baseBusiness.SaveOnTrialProduct(entity);
            return Json(new { success = result.Item1, message = result.Item2 });
        }

        [CheckPermission(Util.PermissionList.OnTrial)]
        public async Task<JsonResult> OnTrialProductChangeStatus(long mallid, long id,int status)
        {
            var result = await baseBusiness.OnTrialProductChangeStatus(mallid,id, status);
            return Json(new { success = result.Item1, message = result.Item2 });
        }

        [CheckPermission(Util.PermissionList.OnTrial)]
        public async Task<JsonResult> DelOnTrialProduct(long mallid, long id)
        {
            var result = await baseBusiness.DeleteOnTrialProduct(mallid, id);
            return Json(new { success = result.Item1, message = result.Item2 });
        }

        [CheckPermission(Util.PermissionList.OnTrial)]
        public async Task<JsonResult> ChangeWeight(long mallid,long id,int weight)
        {
            var result = await baseBusiness.ChangeWeight(mallid, id, weight);
            return Json(new { success = result.Item1, message = result.Item2 });
        }


        [CheckPermission(Util.PermissionList.OnTrial)]
        public ActionResult OnTrialOrderIndex(long mallid, long? OnTrialProductId)
        {
            ViewBag.OnTrialProductId = OnTrialProductId;
            return View();
        }

        [CheckPermission(Util.PermissionList.OnTrial)]
        public async Task<ActionResult> OnTrialOrderListView(long mallid,int? orderStatus, long? OnTrialProductId,string mobile,string CardNo, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var data = await baseBusiness.SearchOnTrialOrder(mallid, orderStatus, OnTrialProductId, mobile, CardNo, pageIndex, pageSize);
            var list = data.Item1;
            var count = (int)data.Item2;
            var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            ViewBag.list = list;
            ViewBag.pager = pager;
            return View();
        }

        /// <summary>
        /// 试用订单导出
        /// </summary> 
        /// <returns></returns>
        [CheckPermission(Util.PermissionList.OnTrial)]
        public async Task<ActionResult> OnTrialOrderListDownLoad(long mallid, int? orderStatus, long? OnTrialProductId, string mobile, string CardNo)
        {
            var tab = await baseBusiness.SearchOnTrialOrder(mallid, orderStatus, OnTrialProductId, mobile, CardNo);

            #region 直接下载
            try
            {
                using (var stream = ExportUtil.Export(tab.Item1))
                {
                    var fileName = string.Format("试用订单列表{0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { IsSuccess = false, err = ex.Message }, JsonRequestBehavior.AllowGet);
            }
            #endregion
        }


        [CheckPermission(Util.PermissionList.OnTrial)]
        public async Task<JsonResult> ReturnProduct(long mallid,long OrderId,bool UseStatus)
        {
            var data = await baseBusiness.ReturnProduct(mallid, OrderId,  UseStatus);
            return Json(data);
        }

        [CheckPermission(Util.PermissionList.OnTrial)]
        public async Task<JsonResult> checkOrderCoupon(long mallid, long OrderId)
        {
            try
            {
                var data = await baseBusiness.checkOrderCoupon(mallid, OrderId);
                return Json(new { UseStatus = data.Item1,success=true });
            }
            catch (Exception ex)
            {
                return Json(new { UseStatus = false, success = false, msg = ex.Message });
            }
        }


        [CheckPermission(Util.PermissionList.OnTrial)]
        public ActionResult TrialReportDetailIndex(long mallid, long? OnTrialProductId)
        {
            ViewBag.OnTrialProductId = OnTrialProductId;
            return View();
        }

        [CheckPermission(Util.PermissionList.OnTrial)]
        public async Task<ActionResult> TrialReportListView(long mallid, long? OnTrialProductId,string mobile,string CardNo,string OrderNo, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var data = await baseBusiness.TrialReportList(mallid, OnTrialProductId, mobile, CardNo, OrderNo, pageIndex, pageSize);
            var list = data.Item1;
            var count = (int)data.Item2;
            var pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
            ViewBag.list = list;
            ViewBag.pager = pager;
            return View();
        }
        /// <summary>
        /// 试用报告导出
        /// </summary> 
        /// <returns></returns>
        [CheckPermission(Util.PermissionList.OnTrial)]
        public async Task<ActionResult> TrialReportListDownLoad(long mallid, long? OnTrialProductId, string mobile, string CardNo, string OrderNo)
        {
            var tab = await baseBusiness.TrialReportList(mallid, OnTrialProductId, mobile, CardNo, OrderNo);

            #region 直接下载
            try
            {
                tab.Item1.ForEach(x => x.txtPhotos = string.Join(",", x.Photos.Select(k => Mc.Web.Util.ImageUtility.GetPhotoByUrl(k, 0, 0, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase))));
                using (var stream = ExportUtil.Export(tab.Item1))
                {
                    var fileName = string.Format("试用报告列表{0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { IsSuccess = false, err = ex.Message }, JsonRequestBehavior.AllowGet);
            }
            #endregion
        }



        [CheckPermission(Util.PermissionList.OnTrial)]
        public async Task<JsonResult> TrialReportDetail(long mallid,long id)
        {
            var data = await baseBusiness.TrialReportDetail(mallid, id);
            if (data.Item2)
            {
                data.Item1.Image = data.Item1.Photos.Select(x => new ImageAndOriginImg()
                {
                    originImg = Mc.Web.Util.ImageUtility.GetPhotoByUrl(x, 0, 0, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase),
                    Image = Mc.Web.Util.ImageUtility.GetPhotoByUrl(x, 50, 50, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase)
                }).ToList();
            }
            return Json(new { success = data.Item2, data = data.Item1, msg = data.Item2 ? "" : "未找到报告信息" });
        }

        [CheckPermission(Util.PermissionList.OnTrial)]
        public async Task<JsonResult> ToExamine(long mallid,long id,bool Ishow,double Weight)
        {
            var data = await baseBusiness.ToExamine(mallid, id, Ishow, Weight);

            return Json(new { success = data.Item1, message = data.Item2 });
        }
    }
}