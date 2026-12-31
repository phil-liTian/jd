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
    ///     满减/满折
    /// </summary>
    public class MoneyOffController : BaseController
    {
        [CheckMaint(ProdCode)]
        public ActionResult Index()
        {
            ViewBag.mallID = this.MallID;
            ViewBag.mallName = this.MallName;
            CMSAPIClient._client.Post<Mc.MPUserIdentity.ContractModel.CMSUserSModel, Result<bool>>(CMSAPIUrlConfig.DCoupon_SetPromotionSetting + "?mallId=" + this.Identity.MallID, this.Identity.CMSUser);
            return View();
        }

        /// <summary>
        ///     满减/满折列表
        /// </summary>
        [CheckMaint(ProdCode)]
        [CheckPermission(PermissionType.MoneyOffList)]
        public ActionResult ListView(MoneyOffRequestModel request)
        {
            var result = CMSAPIClient._client.Post<MoneyOffRequestModel, Result<List<MoneyOff>, long>>(CMSAPIUrlConfig.MoneyOffGetList, request);
            if (result.Code == CodeEnum.Error)
            {
                return Json(new { success = false, err = "查询失败" });
            }
            else
            {
                var pager = new Pager().GetJumperForAjax(request.PageIndex, request.PageSize, (int)result.Data2, "getList({0})");

                ViewBag.pager = pager;
                ViewBag.Models = result.Data;
                return View(result.Data);
            }
        }

        /// <summary>
        ///     编辑。
        /// </summary>
        [CheckMaint(ProdCode)]
        [CheckPermission(PermissionType.MoneyOffEdit)]
        public ActionResult Edit(long mallID, long id = 0, bool readOnly = false)
        {
            var model = new MoneyOffGetListModel() { MallID = mallID };

            if (id > 0)
            {
                // 获取详情
                var result = CMSAPIClient._client.Post<MoneyOffGetDetailRequest, Result<MoneyOffGetListModel>>(CMSAPIUrlConfig.MoneyOffGetDetail, new MoneyOffGetDetailRequest
                {
                    MallID = mallID,
                    ID = id
                });
                if (result.Code != CodeEnum.Success)
                {
                    throw new Exception(result.Message);
                }
                model = result.Data;
            }

            ViewBag.ReadOnly = readOnly;
            return View("Edit", model);
        }

        [HttpPost]
        [CheckPermission(PermissionType.MoneyOffEdit)]
        public ActionResult DoEdit(SaveMoneyOffRequest model)
        {
            try
            {
                #region 验证

                if (model == null)
                {
                    return Json(new { success = false, err = "参数有误" });
                }

                if (string.IsNullOrWhiteSpace(model.Name))
                {
                    return Json(new { success = false, err = "请填写活动名称" });
                }

                if (model.Name.Trim().Length > 20)
                {
                    return Json(new { success = false, err = "活动名称限20个字" });
                }

                if (model.BeginTime == default(DateTime))
                {
                    return Json(new { success = false, err = "请填写活动开始时间" });
                }

                if (model.EndTime == default(DateTime))
                {
                    return Json(new { success = false, err = "请填写活动结束时间" });
                }

                if (model.BeginTime >= model.EndTime)
                {
                    return Json(new { success = false, err = "活动结束时间必须大于活动开始时间" });
                }

                if (model.MoneyOffDiscountList.Any(t => t.JoinType == MoneyOffJoinType.PartShop && (t.Items == null || t.Items.Count() == 0)))
                {
                    return Json(new { success = false, err = "请选择参与商户" });
                }
                if (model.MoneyOffDiscountList.Any(t => t.JoinType == MoneyOffJoinType.ApplyProduct && (t.Items == null || t.Items.Count() == 0)))
                {
                    return Json(new { success = false, err = "请选择参与的商品" });
                }

                // 参与商户为全部时，有且只有一组优惠规则。页面已限制，防止直接修改接口数据。
                if (model.MoneyOffDiscountList.Any(t => t.JoinType == MoneyOffJoinType.AllShop) && model.MoneyOffDiscountList.Count(t => t.JoinType != MoneyOffJoinType.AllShop) > 1)
                {
                    return Json(new { success = false, err = "参与商户为全部时，只能有一组优惠规则" });
                }

                // 每一组商户优惠中，最多只能有五级优惠。页面已限制，防止直接修改接口数据。
                if (model.MoneyOffDiscountList.Any(t => t.DiscountRuleList.Count() > 5))
                {
                    return Json(new { success = false, err = "每组最多存在五级优惠" });
                }

                if (model.MoneyOffType == Enum.MoneyOffType.FullMoney &&
                    model.MoneyOffDiscountList.Any(t => t.DiscountRuleList.Any(p => GetPointDigits(p.SatisfyAmount) > 2 || p.SatisfyAmount <= 0)))
                {
                    return Json(new { success = false, err = "优惠门槛（金额）必须大于0，最多支持两位小数" });
                }

                if (model.MoneyOffType == Enum.MoneyOffType.FullQuantity &&
                    model.MoneyOffDiscountList.Any(t => t.DiscountRuleList.Any(p => !IsPositiveInteger(p.SatisfyAmount))))
                {
                    return Json(new { success = false, err = "优惠门槛（件）必须是正整数" });
                }

                if (model.MoneyOffDiscountList.Any(t => t.DiscountRuleList.FindAll(p => p.DiscountType == Enum.DiscountType.DiscountRate).Any(p => p.Discount > (decimal)0.99)))
                {
                    return Json(new { success = false, err = "减免折扣请勿超过9.9折" });
                }

                if (model.MoneyOffDiscountList.Any(t => t.DiscountRuleList.FindAll(p => p.DiscountType == Enum.DiscountType.DiscountRate).Any(p => GetPointDigits(p.Discount) > 2 || p.Discount <= 0)))
                {
                    return Json(new { success = false, err = "减免折扣必须大于0，最多支持两位小数" });
                }

                if (model.MoneyOffDiscountList.Any(t => t.DiscountRuleList.FindAll(p => p.DiscountType == Enum.DiscountType.DiscountAmount).Any(p => GetPointDigits(p.Discount) > 2 || p.Discount <= 0)))
                {
                    return Json(new { success = false, err = "优惠金额必须大于0，最多支持两位小数" });
                }

                if (model.MoneyOffType == MoneyOffType.FullMoney && model.MoneyOffDiscountList.Any(t => t.DiscountRuleList.FindAll(p => p.DiscountType == Enum.DiscountType.DiscountAmount).Any(p => p.SatisfyAmount <= p.Discount)))
                {
                    return Json(new { success = false, err = "订单优惠金额必须小于优惠门槛金额" });
                }

                // 高一级优惠的优惠门槛金额必须大于低一级优惠门槛金额。
                foreach (var item in model.MoneyOffDiscountList)
                {
                    var discountAmountRuleList = item.DiscountRuleList;
                    if (item.IsAllShop)
                    {
                        item.JoinShopList = new List<Entity.JoinShop>();
                    }
                    if (discountAmountRuleList.Count > 1)
                    {
                        for (int i = 0; i < discountAmountRuleList.Count - 1; i++)
                        {
                            if (discountAmountRuleList[i].SatisfyAmount >= discountAmountRuleList[i + 1].SatisfyAmount)
                            {
                                return Json(new { success = false, err = "高一级优惠门槛（金额/件）必须大于低一级优惠门槛（金额/件）" });
                            }
                        }
                    }
                }

                //验证是否有重复的商品 或商户
                Result res = VerifyRepeat(model.MoneyOffDiscountList);
                if (res.Code != CodeEnum.Success)
                {
                    return Json(new { success = false, err = res.Message });
                }
                #endregion

                var result = CMSAPIClient._client.Post<SaveMoneyOffRequest, Result<MoneyOff>>(CMSAPIUrlConfig.MoneyOffSave, model);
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
        /// 验证商品说着商户是否重复添加
        /// </summary>
        /// <param name="moneyOffDiscountList"></param>
        /// <returns></returns>
        private Result VerifyRepeat(List<MoneyOffDiscountDto> moneyOffDiscountList)
        {
            var result = new Result();
            Dictionary<int, List<long>> shopDic = new Dictionary<int, List<long>>();
            Dictionary<int, List<string>> productDic = new Dictionary<int, List<string>>();
            Dictionary<int, List<long>> productShopDic = new Dictionary<int, List<long>>();
            for (int i = 0; i < moneyOffDiscountList.Count; i++)
            {
                var item = moneyOffDiscountList[i];
                if (item.JoinMode == MoneyOffJoinMode.Shop && item.JoinType == MoneyOffJoinType.AllShop)
                {
                    if (moneyOffDiscountList.Count > 1)
                    {
                        result.SetError($"参与方式有误，请检查");
                    }
                    return result;
                }
                item.Items = item.Items?.Distinct().ToList()??new List<MoneyOffDiscountItem>();

                var shopIds = item.Items.Select(x => x.ShopId).Distinct().ToList();
                if (item.JoinMode == MoneyOffJoinMode.Shop)
                {
                    if (shopDic.Count > 0)
                    {
                        foreach (var keyValue in shopDic)
                        {

                            if ((shopIds.Intersect(keyValue.Value)).Count() > 0)
                            {
                                result.SetError($"第{i}级优惠参与商户有重复,请检查");
                                return result;
                            }
                        }
                    }
                    if (productShopDic.Count > 0) {
                        foreach (var keyValue in productShopDic)
                        {

                            if ((shopIds.Intersect(keyValue.Value)).Count() > 0)
                            {
                                result.SetError($"第{i}级优惠参与商户有重复,请检查");
                                return result;
                            }
                        }
                    }
                    shopDic.Add(i, shopIds);
                }
                else 
                {
                    List<string> skuIds = item.Items.Select(x => x.PropertyValueIds).ToList();
                    if (productDic.Count > 0)
                    {
                        foreach (var keyValue in productDic)
                        {
                            if ((skuIds.Intersect(keyValue.Value)).Count() > 0)
                            {
                                result.SetError($"第{i}级优惠参与商品有重复,请检查");
                                return result;
                            }
                        }
                    }
                    if (shopDic.Count > 0)
                    {
                        foreach (var keyValue in shopDic)
                        {

                            if ((shopIds.Intersect(keyValue.Value)).Count() > 0)
                            {
                                result.SetError($"第{i}级优惠参与商品有重复,请检查");
                                return result;
                            }
                        }
                    }
                    productShopDic.Add(i, shopIds);
                    productDic.Add(i, skuIds);
                }

            }
            return result;
        }

        /// <summary>
        ///     上线。
        /// </summary>
        [HttpPost]
        [CheckPermission(PermissionType.MoneyOffEdit)]
        public ActionResult DoOnline(long mallID, long id)
        {
            try
            {
                var result = CMSAPIClient._client.Post<MoneyOffOnlineRequest, Result>(CMSAPIUrlConfig.MoneyOffOnline, new MoneyOffOnlineRequest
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
        ///     下线。
        /// </summary>
        [HttpPost]
        [CheckPermission(PermissionType.MoneyOffEdit)]
        public ActionResult DoOffline(long mallID, long id)
        {
            try
            {
                var result = CMSAPIClient._client.Post<MoneyOffOfflineRequest, Result>(CMSAPIUrlConfig.MoneyOffOffline, new MoneyOffOfflineRequest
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
        ///     删除。
        /// </summary>
        [HttpPost]
        [CheckPermission(PermissionType.MoneyOffEdit)]
        public ActionResult DoDelete(long mallID, long id)
        {
            try
            {
                var result = CMSAPIClient._client.Post<MoneyOffDeleteRequest, Result>(CMSAPIUrlConfig.MoneyOffDelete, new MoneyOffDeleteRequest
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
        ///     获取小数位数。
        /// </summary>
        private int GetPointDigits(decimal d)
        {
            int num = (int)d;
            var diff = d - num;
            if (diff == 0)
            {
                return 0;
            }

            return diff.ToString().Length - 2;
        }

        /// <summary>
        ///     是否是正整数。
        /// </summary>
        public bool IsPositiveInteger(decimal d)
        {
            return d > 0 && GetPointDigits(d) == 0;
        }

        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> Export(MoneyOffRequestModel request)
        {
            try
            {
                var result = await CMSAPIClient._client.PostAsync<MoneyOffRequestModel, Result>(CMSAPIUrlConfig.MoneyOff_Export, request);
                return Json(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}