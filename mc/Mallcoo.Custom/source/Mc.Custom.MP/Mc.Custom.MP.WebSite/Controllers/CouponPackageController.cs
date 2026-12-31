using Mc.Coupon.API.ClientCode;
using Mc.Custom.Entity.BFC;
using Mc.Custom.Entity.Coupons.Package;
using Mc.Custom.Enum.Coupons;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Models.Coupon;
using Mc.Custom.MP.WebSite.Util;
using Mc.Mall.Enum;
using Mc.OA.MP.WebSite.Filters;
using Mc.Util;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    /// <summary>
    /// 套餐大礼包
    /// </summary>
    [CheckServiceMarketPermission(ServiceMarketPermissionList.PackageSpree)]
    public class CouponPackageController : BaseController<CouponPackageBusiness>
    {
        /// <summary>
        /// 礼包配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.PackageSpreeRule)]
        public ActionResult List(long mallID = 10069)
        {
            return View();
        }
        /// <summary>
        /// 礼包列表视图
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="name"></param>
        /// <param name="status"></param>
        /// <param name="begin"></param>
        /// <param name="end"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<ActionResult> ListView(long mallid, string name, PackageStatus? status, DateTime? begin,DateTime? end, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var data = await baseBusiness.GetListAsync(mallid, name,status, begin, end, pageIndex, pageSize);
            ViewBag.pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)data.Item2, jsFunc + "({0})");
            return View(data.Item1);
        }
        /// <summary>
        /// 编辑礼包列表
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallid"></param>
        /// <param name="cid"></param>
        /// <returns></returns>
        public async Task<ActionResult> EditCPRule(long id = 0,long mallid=10069,long cid = 0)
        {
            ViewBag.Copy = false;
            if (id > 0)
            {
                var rule= await baseBusiness.GetCouponPackageRule(id, mallid);
                var IsEditCouponPackage = await baseBusiness.IsEditCouponPackage(id, mallid);
                if (IsEditCouponPackage)
                {
                    return View("Edit", rule);

                }
                return View(rule);
            }
            if(cid >0)
            {
                // 复制
                var rule = await baseBusiness.GetCouponPackageRule(cid, mallid);
                rule.ID = 0;
                ViewBag.Copy = true;
                if (rule.CouponPackages != null)
                {
                    foreach (var item in rule.CouponPackages)
                    {
                        item.PackageID = "";
                        item.PutInCoupons = new List<CPPutInCoupon>();
                    }

                }
                else {
                    rule.CouponPackages = new List<PutInCouponPackage>();
                }
                return View(rule);
            }
            return View(new CouponPackageRule() { MallID=mallid});
        }
        /// <summary>
        /// 查看礼包
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallid"></param>
        /// <returns></returns>
        public async Task<ActionResult> ViewCPRule(long id = 0, long mallid = 10069)
        {
            return View(await baseBusiness.GetCouponPackageRule(id, mallid));
        }

        /// <summary>
        /// 新增或者修改礼包
        /// </summary>
        /// <param name="postData"></param>
        /// <returns></returns>
        public async Task<JsonResult> AddOrUpdate(string postData)
        {
            var result =  new Tuple<bool, string>(true, "");
            if (string.IsNullOrWhiteSpace(postData))
                return Json(new { success = false, message = "提交的数据为空" });
            try
            {
                var package = JsonConvert.DeserializeObject<CouponPackageRule>(postData);

                if (package.ID > 0)
                {
                    package.UpdateTime = DateTime.Now;
                    // 更新链接地址
                    package.Url = WebConfig.SiteDomain_CustomM + package.MallID + "/giftpacks/index?id=" + package.ID;
                    result = await baseBusiness.UpdateCouponPackage(package);
                }
                else
                {
                    package.Status = PackageStatus.OffLine;
                    package.IsDel = false;
                    package.MallName = Identity.CMSUser.MallName;
                    result=await baseBusiness.CouponPackageRuleInsert(package);
                    // 更新链接地址
                    package.Url = WebConfig.SiteDomain_CustomM + package.MallID + "/giftpacks/index?id="+package.ID;
                    await baseBusiness.UpdateCouponPackageRuleUrl(package.ID,package);
                }

                return Json(new { success = result.Item1, aid = package.ID,err=result.Item2 });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }
        /// <summary>
        /// 上/下线 删除
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status">1：上线 0：下线  -1：删除</param>
        /// <returns></returns>
        public async Task<JsonResult> ChangeStatus(long id,int status)
        {
            var result = await baseBusiness.ChangeCouponPackageStatus(id, status);
            return Json(new { success = result.Item1, err = result.Item2 });
        }

        /// <summary>
        /// 礼包订单
        /// </summary>
        /// <param name="rid"></param>
        /// <param name="rname"></param>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.PackageSpreeOrder)]
        public ActionResult OrderList(long? rid,string rname = "", long mallID = 10069)
        {
            ViewBag.RuleID = rid;
            ViewBag.RuleName = rname;
            return View();
        }
        /// <summary>
        /// 订单视图
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="name"></param>
        /// <param name="mobile"></param>
        /// <param name="sendCouponStatus"></param>
        /// <param name="payOrderStatus"></param>
        /// <param name="uid"></param>
        /// <param name="ruleID"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<ActionResult> OrderListView(long mallid, string name, string mobile, SendCouponStatus? sendCouponStatus,
            PayOrderStatus? payOrderStatus, long? uid,long? ruleID, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var data = await baseBusiness.GetOrderListAsync(mallid, name, mobile, sendCouponStatus, payOrderStatus,uid, pageIndex, pageSize, ruleID);
            ViewBag.pager = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)data.Item2, jsFunc + "({0})");
            return View(data.Item1);
        }
        /// <summary>
        /// 导出订单
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="name"></param>
        /// <param name="mobile"></param>
        /// <param name="sendCouponStatus"></param>
        /// <param name="payOrderStatus"></param>
        /// <param name="uid"></param>
        /// <param name="ruleID"></param>
        /// <returns></returns>
        public async Task<ActionResult> ExportOrderList(long mallid, string name, string mobile, SendCouponStatus? sendCouponStatus,
           PayOrderStatus? payOrderStatus, long? uid,long? ruleID)
        {
            var datas = await baseBusiness.GetAllOrderListAsync(mallid, name, mobile, sendCouponStatus, payOrderStatus, uid, ruleID);

            var result_models = datas.Select(e => {
                var orderModel = new CouponPackageOrderExportModel {
                    UID = e.UserId,
                    UserName = e.UserName,
                    Amount = e.Amount,
                    CreateTime = e.CreateTime.ToString("yyyy-MM-dd HH:MM:ss"),
                    Mobile = e.Mobile,
                    OrderNo  =e.OrderNo,
                    PayTime = e.PayTime.HasValue ? e.PayTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "",
                    PayType = e.PayType.GetDesc(),
                    RuleName = e.RuleName,
                    SendCouponStatus = e.SendCouponStatus.GetDesc(),
                    PayOrderStatus = CommonBLL.GetOrderStatusExtTxt((int)e.PayOrderStatus),
                };
                return orderModel;
            }).ToList();
            //导出Excel
            try
            {
                using (var stream = ExportUtil.Export(result_models))
                {
                    var fileName = string.Format("购买礼包记录{0}.xlsx", DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"));
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                return Json(new { IsSuccess = false, err = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
        /// <summary>
        /// 重新发券
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallid"></param>
        /// <returns></returns>
        public async Task<JsonResult> ReSendCoupon(long id,long mallid)
        {
            var res = await Mc.Custom.Client.APIClient.GetInstance.ReSendCoupon(new ClientApp.Service.ContractModel.Coupons.CouponPackage.OrderDetailRequest {
                ID = id,
                Mallid = mallid
            });
            if(res.Code==1)
                return JsonResult(new { success = true });
            return JsonResult(new { success = false, message = res.Message });
        }
       /// <summary>
       /// 订单详情
       /// </summary>
       /// <param name="id"></param>
       /// <param name="mallid"></param>
       /// <returns></returns>
        public async Task<ActionResult> OrderView(long id, long mallid)
        {
            var order = await baseBusiness.GetOrderByID(mallid, id);
            return View(order);
        }


        public async Task<ActionResult> LogView(long id, long mallid)
        {
            return View(await baseBusiness.GetOrderLogByID(mallid, id));
        }
        //删除券
        public async Task<ActionResult> DeleteCoupon(long id,long mallid,string packageid,long putinid) 
        {
            var res =await baseBusiness.DeleteCoupon( id, mallid, packageid, putinid);
            return Json(new { success = res.Item1, err = res.Item2 });
        }
        //删除套餐
        public async Task<ActionResult> DeletePackage(long id, long mallid, string packageid)
        {
            var res = await baseBusiness.DeletePackage(id, mallid, packageid);
            return Json(new { success = res.Item1, err = res.Item2 });
        }
    }
}