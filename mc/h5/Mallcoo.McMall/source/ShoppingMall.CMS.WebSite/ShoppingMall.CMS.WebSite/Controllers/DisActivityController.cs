using Mallcoo.PMS.Client;
using Newtonsoft.Json;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Distribution;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.CMS.WebSite.Util;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Distribution;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Distribution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    /// <summary>
    /// 分销活动
    /// </summary>
    public class DisActivityController : BaseController
    {
        [CheckMaint(ProdCode)]
        [CheckPermission(PermissionType.DistributionActivityList)]
        public ActionResult Index()
        {
            var request = new GetDistributionConfigRequest
            {
                MallID = this.MallID
            };
            var result = CMSAPIClient._client.Post<GetDistributionConfigRequest, Result<DistributionConfig>>(CMSAPIUrlConfig.DisGetConfig, request);
            if (result.Code == CodeEnum.Error)
            {
                return Json(new { success = false, err = "查询分销配置失败" });
            }
            else
            {
                ViewBag.DisConfigID = result.Data == null ? 0 : result.Data.ID;
                ViewBag.BindingType = result.Data == null ? ((int)DistributionBindingType.NoBinding) : (int)result.Data.BindingType;
                ViewBag.SelfBuyingBrokerage = result.Data == null ? false : result.Data.SelfBuyingBrokerage;
            }

            //查询分销配置
            return View();
        }

        /// <summary>
        /// 分销列表
        /// </summary>
        [CheckMaint(ProdCode)]
        [CheckPermission(PermissionType.DistributionActivityList)]
        public ActionResult ListView(DActivityListRequest request)
        {
            var result = CMSAPIClient._client.Post<DActivityListRequest, Result<List<DActivityModel>, long>>(CMSAPIUrlConfig.DisGetList, request);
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
        /// 分销内容列表
        /// </summary>
        [CheckPermission(PermissionType.DistributionActivityList)]
        public ActionResult ItemListView(DItemListRequest request)
        {
            var result = CMSAPIClient._client.Post<DItemListRequest, Result<List<DItemModel>>>(CMSAPIUrlConfig.DisGetDItemList, request);
            if (result.Code == CodeEnum.Error)
            {
                return Json(new { success = false, err = "查询失败" });
            }
            else
            {
                if (string.IsNullOrEmpty(request.postDataList) == false)
                {
                    try
                    {
                        List<DItemModel> chosenList = JsonConvert.DeserializeObject<List<DItemModel>>(request.postDataList, settings);

                        if (chosenList.Count > 0)
                        {
                            result.Data.AddRange(chosenList);
                        }
                    }
                    catch (Exception)
                    {
                    }
                }

                ViewBag.Models = result.Data;
                ViewBag.CommissionType = request.CommissionType;
                ViewBag.ReadOnly = request.ReadOnly;

                return View();
            }
        }

        /// <summary>
        /// 查看
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.DistributionActivityEdit)]
        public ActionResult Detail(long mallID, long id)
        {
            return Edit(mallID, id, true);
        }


        #region 编辑、删除、上下线

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="id"></param>
        /// <param name="readOnly"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.DistributionActivityEdit)]
        public ActionResult Edit(long mallID, long id = 0, bool readOnly = false)
        {
            var model = new DistributionActivity() { MallID = mallID };

            if (id > 0)
            {
                // 获取分销的基础信息
                var result = CMSAPIClient._client.Post<DisBaseRequest, Result<DistributionActivity>>(CMSAPIUrlConfig.DisGetDetail, new DisBaseRequest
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

            var url = string.Format(CMSAPIUrlConfig.MallProduct_GetShops, this.MallID, true);
            var shopResult = CMSAPIClient._client.Get<Result<List<Mall.Entity.Shop>>>(url);
            ViewBag.Shops = shopResult.Data;
            return View("Edit", model);
        }

        [HttpPost]
        [CheckPermission(PermissionType.DistributionActivityEdit)]
        public ActionResult DoEdit(DActivitySaveRequest model)
        {
            try
            {
                #region 验证

                if (model == null)
                {
                    return Json(new { success = false, err = "参数有误" });
                }
                if (model.Items == null || model.Items.Count == 0)
                {
                    return Json(new { success = false, err = "请选择商品" });
                }
                if (model.Items.Count > 500)
                {
                    return Json(new { success = false, err = "最多选择500个商品SKU" });
                }
                if (string.IsNullOrWhiteSpace(model.Activity.Name))
                {
                    return Json(new { success = false, err = "请填写活动名称" });
                }
                if (model.Activity.Name.Length > 20)
                {
                    return Json(new { success = false, err = "活动名称过长" });
                }
                if (DateTime.Now >= model.Activity.ETime)
                {
                    return Json(new { success = false, err = "结束时间必须大于当前时间" });
                }
                if (model.Activity.TotalCap <= 0 || model.Activity.TotalCap > 9999999900)
                {
                    return Json(new { success = false, err = "分销奖励补贴上限，上限值99999999，仅支持大于0的整数" });
                }
                if (model.Activity.CommissionType == CommissionType.None)
                {
                    return Json(new { success = false, err = "请选择佣金计算方式" });
                }
                if (model.Activity.DisActivityType == DisActivityType.None)
                {
                    return Json(new { success = false, err = "请选择分销活动类型" });
                }

                foreach (var item in model.Items)
                {
                    if (model.Activity.CommissionType == CommissionType.ByAmount)
                    {
                        if (item.DItemAmount > item.SumPrice)
                        {
                            return Json(new { success = false, err = "佣金不得大于销售价" });
                        }

                    }
                    else if (model.Activity.CommissionType == CommissionType.ByRate)
                    {
                        if (item.DItemRate <= 0 || item.DItemRate > 100)
                        {
                            return Json(new { success = false, err = "佣金比例为大于等于1，小于等于100的正整数" });
                        }
                    }

                }
                // 检查是否存在重复sku
                var duplicateGroups = model.Items.GroupBy(t => t.PropertyValueIds).Where(t => t.Count() > 1);
                if (duplicateGroups.Count() > 0)
                {
                    var skuMsg = duplicateGroups.First().ElementAt(0).PropertyValueIds;
                    return Json(new { success = false, err = $"重复的商品规格：{skuMsg}" });

                }
                #endregion

                var result = CMSAPIClient._client.Post<DActivitySaveRequest, Result>(CMSAPIUrlConfig.DisSave, model);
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
        /// 删除
        /// </summary>
        [HttpPost]
        [CheckPermission(PermissionType.DistributionActivityEdit)]
        public ActionResult DoDelete(long mallID, long id)
        {
            try
            {
                var result = CMSAPIClient._client.Post<DisBaseRequest, Result>(CMSAPIUrlConfig.DisDelete, new DisBaseRequest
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
        [CheckPermission(PermissionType.DistributionActivityEdit)]
        public ActionResult DoOnline(long mallID, long id)
        {
            try
            {
                var result = CMSAPIClient._client.Post<DisBaseRequest, Result>(CMSAPIUrlConfig.DisOnline, new DisBaseRequest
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
        [CheckPermission(PermissionType.DistributionActivityEdit)]
        public ActionResult DoOffline(long mallID, long id)
        {
            try
            {
                var result = CMSAPIClient._client.Post<DisBaseRequest, Result>(CMSAPIUrlConfig.DisOffline, new DisBaseRequest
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

        #region 商品列表

        /// <summary>
        /// 商品列表
        /// </summary>
        public ActionResult ProductListView(GetDisProductSpecRequest search)
        {
            if (search.IsInit == true)
            {
                ViewBag.Models = new List<DItemModel>();
                return View();
            }

            var retList = CMSAPIClient._client.Post<GetDisProductSpecRequest, Result<GetDisProductSpecDomain>>(CMSAPIUrlConfig.DisGetProductAndSpecList, search);
            if (retList.Code == CodeEnum.Success)
            {
                var count = retList.Data.ProductCount;
                var pager = new Pager().GetJumperForAjax(search.PageIndex, search.PageSize, (int)count, search.jsFunc + "({0})");

                ViewBag.Models = retList.Data.DItemModelList;
                ViewBag.pager = pager;
            }
            return View();
        }

        #endregion

        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> Export(DActivityListRequest request)
        {
            try
            {
                var result = await CMSAPIClient._client.PostAsync<DActivityListRequest, Result>(CMSAPIUrlConfig.Distribution_Export, request);
                return Json(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// 编辑分销配置
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.DistributionActivityEdit)]
        public ActionResult DoEditDisConfig(DisConfigEditRequest request)
        {
            try
            {
                if (request == null)
                {
                    return Json(new { success = false, err = "参数有误" });
                }
                if (request.BindingType == DistributionBindingType.None)
                {
                    return Json(new { success = false, err = "请选择绑定类别" });
                }

                var result = CMSAPIClient._client.Post<DisConfigEditRequest, Result>(CMSAPIUrlConfig.DisEditConfig, request);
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
    }

}
