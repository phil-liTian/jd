using Mallcoo.PMS.Client;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.CMS.WebSite.Util;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    /// <summary>
    /// 补差活动
    /// </summary>

    public class SCActivityController : BaseController
    {
        [CheckMaint(ProdCode)]
        [CheckPermission(PermissionType.SCActivityList)]
        public ActionResult Index()
        {
            ViewBag.mallID = this.MallID;
            return View();
        }

        /// <summary>
        /// 补差列表
        /// </summary>
        [CheckMaint(ProdCode)]
        [CheckPermission(PermissionType.SCActivityList)]
        public ActionResult ListView(SCActivityRequest request)
        {
            var result = CMSAPIClient._client.Post<SCActivityRequest, PageResult<List<SCActivityModel>>>(CMSAPIUrlConfig.SCGetList, request);
            if (result.Code == CodeEnum.Error)
            {
                return Json(new { success = false, err = "查询失败" });
            }
            else
            {
                var pager = new Pager().GetJumperForAjax(request.PageIndex, request.PageSize, result.Count, "getList({0})");

                ViewBag.RefType = request.RefType;
                ViewBag.pager = pager;
                ViewBag.Models = result.Data;

                if (request.RefType == Enum.SCActivity.RefType.DiscountCoupon)
                {
                    return View("DiscountCouponListView", result.Data);
                }
                else if (request.RefType == Enum.SCActivity.RefType.SecKill)
                {
                    return View("SecKillListView", result.Data);
                }
                else if (request.RefType == Enum.SCActivity.RefType.Group)
                {
                    return View("GroupListView", result.Data);
                }
                else if (request.RefType == Enum.SCActivity.RefType.MoneyOff)
                {
                    return View("MoneyOffListView", result.Data);
                }
                else if (request.RefType == Enum.SCActivity.RefType.Medal) {
                    return View("MedalListView", result.Data);
                }
                else if (request.RefType == Enum.SCActivity.RefType.PointsCash) {
                    return View("PointsCashListView", result.Data);
                }
                else if (request.RefType == Enum.SCActivity.RefType.Member) {
                    return View("MemberListView", result.Data);
                }
                else
                {
                    //TODO: 更多补差内容
                    return View("DiscountCouponListView", result.Data);
                }
            }
        }

        /// <summary>
        /// 查看
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.SCActivityList)]
        [CheckMaint(ProdCode)]
        public ActionResult Detail(long mallID, long id)
        {
            return Edit(mallID, id, true);
        }

        /// <summary>
        /// 按商户比例配置时的商户列表展示
        /// </summary>
        [CheckPermission(PermissionType.ProductList)]
        public ActionResult SCRateItems(SCRefShopRequest request)
        {
            var response = new SCRefShopResponse();

            if (request.RefType == Enum.SCActivity.RefType.DiscountCoupon || request.RefType == Enum.SCActivity.RefType.MoneyOff || request.RefType == Enum.SCActivity.RefType.PointsCash)
            {
                request.DefaultRate = -1;//标记默认的比例为-1，页面展示时为空，输入框必须为空，不要预设，以免产生纠纷
            }
            else
            {
                request.DefaultRate = 100;//按sku配置时的默认补差比例为100
            }

            var result = CMSAPIClient._client.Post<SCRefShopRequest, Result<SCRefShopResponse>>(CMSAPIUrlConfig.SCGetRefShopList, request);
            if (result.Code == CodeEnum.Success)
            {
                response = result.Data;
            }

            if (request.RefType == Enum.SCActivity.RefType.SecKill && request.SCRateType == Enum.SCActivity.SCRateType.BySku)
            {
                return View("SCSeckillSkuRateItems", response.SCRefSkuList);//秒杀 - sku
            }
            else if (request.RefType == Enum.SCActivity.RefType.Group && request.SCRateType == Enum.SCActivity.SCRateType.BySku)
            {
                return View("SCGroupSkuRateItems", response.SCRefSkuList);//拼团 - sku
            }
            else if (request.RefType == Enum.SCActivity.RefType.MoneyOff && request.SCRateType == Enum.SCActivity.SCRateType.ByShopAndSku)
            {
                ViewBag.SCRefShopList = response.SCRefShopList;
                ViewBag.SCRefSkuList = response.SCRefSkuList;
                return View("SCShopAndSkuRateItems");//满减 - Shop\Sku
            }
            else if (request.RefType == Enum.SCActivity.RefType.Medal && request.SCRateType == Enum.SCActivity.SCRateType.ByShopAndSku)
            {
                ViewBag.SCRefShopList = response.SCRefShopList;
                ViewBag.SCRefSkuList = response.SCRefSkuList;
                return View("SCShopAndSkuRateItems");//勋章 - Shop\Sku
            }
            else if (request.RefType == Enum.SCActivity.RefType.PointsCash && request.SCRateType == Enum.SCActivity.SCRateType.ByShop) {
                return View("SCShopRateItems", response.SCRefShopList);//积分抵现 - Shop
            }
            else if (request.RefType == Enum.SCActivity.RefType.Member && request.SCRateType == Enum.SCActivity.SCRateType.ByShopAndSku)
            {
                ViewBag.SCRefShopList = response.SCRefShopList;
                ViewBag.SCRefSkuList = response.SCRefSkuList;
                return View("SCShopAndSkuRateItems");//会员折扣 - Shop\Sku
            }
            else
            {
                return View("SCShopRateItems", response.SCRefShopList);//优惠券 - shop
            }

        }


        #region 编辑、删除、上下线
        [CheckPermission(PermissionType.SCActivityList)]
        [CheckPermission(PermissionType.SCActivityEdit)]
        public ActionResult Edit(long mallID, long id = 0, bool readOnly = false)
        {
            var model = new SCActivity() { MallID = mallID, SCMallRate = 100 };
            var scRefListModels = new List<SCRefListModel>();

            if (id > 0)
            {
                // 1. 获取补差详情
                var result = CMSAPIClient._client.Post<SCActivityGetDetailRequest, Result<SCActivity>>(CMSAPIUrlConfig.SCGetDetail, new SCActivityGetDetailRequest
                {
                    MallID = mallID,
                    ID = id
                });
                if (result.Code != CodeEnum.Success)
                {
                    throw new Exception(result.Message);
                }
                model = result.Data;

                // 2. 获取补差项活动列表
                var resultRefList = CMSAPIClient._client.Post<SCRefListRequest, Result<List<SCRefListModel>>>(CMSAPIUrlConfig.SCGetSCRefList, new SCRefListRequest
                {
                    MallID = mallID,
                    RefType = result.Data.RefType
                });
                if (resultRefList.Code == CodeEnum.Success)
                {
                    scRefListModels = resultRefList.Data;
                }
            }

            ViewBag.SCRefListModels = scRefListModels;
            ViewBag.ReadOnly = readOnly;

            return View("Edit", model);
        }

        [HttpPost]
        [CheckPermission(PermissionType.SCActivityEdit)]
        public ActionResult DoEdit(SCActivity model)
        {
            try
            {
                #region 验证

                if (model == null)
                {
                    return Json(new { success = false, err = "参数有误" });
                }

                if (model.RefID <= 0)
                {
                    return Json(new { success = false, err = "请选择补差优惠项" });
                }

                if (model.ActivityEndTime <= model.ActivityStartTime)
                {
                    return Json(new { success = false, err = "活动时间有误" });
                }

                if (model.SCRateType == Enum.SCActivity.SCRateType.ByMall && (model.SCMallRate < 0 || model.SCMallRate > 100))
                {
                    return Json(new { success = false, err = "统一配置的补差比例应该在0-100之间" });
                }
                if (model.SCRateType == Enum.SCActivity.SCRateType.ByShop)
                {
                    foreach (var item in model.SCShopRateList)
                    {
                        if (item.Rate < 0 || item.Rate > 100)
                        {
                            return Json(new { success = false, err = "配置的补差比例应该在0-100之间" });
                        }
                    }
                }

                if (model.SCRateType == Enum.SCActivity.SCRateType.BySku)
                {
                    foreach (var item in model.SCSkuRateList)
                    {
                        if (item.Rate < 0 || item.Rate > 100)
                        {
                            return Json(new { success = false, err = "配置的补差比例应该在0-100之间" });
                        }
                    }
                }
                #endregion

                var userID = Identity.CMSUser.ID;
                var userName = Identity.CMSUser.Name;
                var now = DateTime.Now;

                model.CreateTime = now;
                model.CreatorID = userID;
                model.Creator = userName;
                model.UpdateTime = now;
                model.Updator = userName;
                model.UpdatorID = userID;

                var result = CMSAPIClient._client.Post<SCActivity, Result<SCActivity>>(CMSAPIUrlConfig.SCSave, model);
                if (result.Code != CodeEnum.Success)
                {
                    return Json(new { success = false, err = result.Message });
                }
                else
                {
                    return Json(new { success = true, id = result.Data.ID });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }

        /// <summary>
        /// 删除
        /// </summary>
        [HttpPost]
        [CheckPermission(PermissionType.SCActivityEdit)]
        public ActionResult DoDelete(long mallID, long id)
        {
            try
            {
                var result = CMSAPIClient._client.Post<SCActivityDeleteRequest, Result>(CMSAPIUrlConfig.SCDelete, new SCActivityDeleteRequest
                {
                    MallID = mallID,
                    ID = id
                });
                if (result.Code != CodeEnum.Success)
                {
                    return Json(new { success = false, err = result.Message });
                }
                else
                {
                    return Json(new { success = true });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }

        /// <summary>
        /// 上线
        /// </summary>
        [HttpPost]
        [CheckPermission(PermissionType.SCActivityEdit)]
        public ActionResult DoOnline(long mallID, long id)
        {
            try
            {
                var result = CMSAPIClient._client.Post<SCActivityOnlineRequest, Result>(CMSAPIUrlConfig.SCOnline, new SCActivityOnlineRequest
                {
                    MallID = mallID,
                    ID = id
                });
                if (result.Code != CodeEnum.Success)
                {
                    return Json(new { success = false, err = result.Message });
                }
                else
                {
                    return Json(new { success = true });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }

        /// <summary>
        /// 下线
        /// </summary>
        [HttpPost]
        [CheckPermission(PermissionType.SCActivityEdit)]
        public ActionResult DoOffline(long mallID, long id)
        {
            try
            {
                var result = CMSAPIClient._client.Post<SCActivityOfflineRequest, Result>(CMSAPIUrlConfig.SCOffline, new SCActivityOfflineRequest
                {
                    MallID = mallID,
                    ID = id
                });
                if (result.Code != CodeEnum.Success)
                {
                    return Json(new { success = false, err = result.Message });
                }
                else
                {
                    return Json(new { success = true });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }

        #endregion

        /// <summary>
        /// 查询不同RefType下的活动列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="refType"></param>
        /// <returns></returns>
        public JsonResult GetSCRefList(long mallID, int refType)
        {
            var result = CMSAPIClient._client.Post<SCRefListRequest, Result<List<SCRefListModel>>>(CMSAPIUrlConfig.SCGetSCRefList, new SCRefListRequest
            {
                MallID = mallID,
                RefType = (Enum.SCActivity.RefType)refType
            });

            if (result.Code == CodeEnum.Success)
            {
                return Json(new { model = result.Data });
            }
            else
            {
                return Json(new { msg = "查询失败" });
            }
        }

        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> Export(SCActivityRequest request)
        {
            try
            {
                var result = await CMSAPIClient._client.PostAsync<SCActivityRequest, Result>(CMSAPIUrlConfig.SCActivity_Export, request);
                return Json(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

}
