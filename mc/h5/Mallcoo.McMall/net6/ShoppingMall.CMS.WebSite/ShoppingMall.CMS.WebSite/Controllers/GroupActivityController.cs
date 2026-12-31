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
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    /// <summary>
    /// 拼团
    /// </summary>

    public class GroupActivityController : BaseController
    {
        [CheckMaint(ProdCode)]
        [CheckPermission(PermissionType.GroupActivityList)]
        // GET: GroupActivity
        public ActionResult Index()
        {
            var result = CMSAPIClient._client.Post<GroupSettingRequest, Result<GroupSetting>>(CMSAPIUrlConfig.GroupActivityGetSetting, new GroupSettingRequest { MallID = MallID });
            ViewBag.GroupSetting = (result.Code == CodeEnum.Success && result.Data != null) ? result.Data : new GroupSetting();

            ViewBag.GroupListLink = $"{WebConfig.SiteDoamin_Shopping_M}pintuan/activelist?mid={MallID}";
            return View();
        }

        /// <summary>
        /// 拼团列表
        /// </summary>
        [CheckMaint(ProdCode)]
        [CheckPermission(PermissionType.GroupActivityList)]
        public ActionResult ListView(GroupListRequestModel request)
        {
            var result = CMSAPIClient._client.Post<GroupListRequestModel, Result<List<GroupActivityModel>, long>>(CMSAPIUrlConfig.GroupActivityGetList, request);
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
        /// 上线
        /// </summary>
        [HttpPost]
        [CheckPermission(PermissionType.GroupActivityEdit)]
        public ActionResult DoOnline(long id, bool isOnline)
        {
            try
            {
                var result = CMSAPIClient._client.Post<GroupOnlineRequest, Result>(CMSAPIUrlConfig.GroupActivityOnline, new GroupOnlineRequest
                {
                    ID = id,
                    IsOnline = isOnline,
                    MallID=MallID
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
        /// 删除
        /// </summary>
        [HttpPost]
        [CheckPermission(PermissionType.GroupActivityEdit)]
        public ActionResult DoDelete(long id)
        {
            try
            {
                var result = CMSAPIClient._client.Post<GroupDeleteRequest, Result>(CMSAPIUrlConfig.GroupActivityDelete, new GroupDeleteRequest
                {
                    ID = id,
                    MallID=MallID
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
        [CheckPermission(PermissionType.GroupActivityEdit)]
        public ActionResult DoChangeRank(long Id, int Rank)
        {
            try
            {
                var result = CMSAPIClient._client.Post<GroupChangeRankRequest, Result>(CMSAPIUrlConfig.GroupActivityChangeRank, new GroupChangeRankRequest
                {
                    ID = Id,
                    Rank = Rank,
                    MallID=MallID,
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
        [CheckPermission(PermissionType.GroupActivityList)]
        public ActionResult Detail(long mallID, long id)
        {
            return Edit(mallID, id, true);
        }
        #region  编辑
        /// <summary>
        /// 拼团明细列表
        /// </summary>
        [CheckPermission(PermissionType.GroupActivityEdit)]
        [HttpPost]
        public ActionResult ItemListView(GroupActivityRequest<List<GroupItemsDetailModel>> model)
        {
            ViewBag.ItemModels = model?.Products;
            ViewBag.groupCount = model?.GroupCount;
            ViewBag.gaType = model?.GAType;
            ViewBag.isParentDisCount = model?.IsParentDisCount;
            return View();
        }
        [CheckPermission(PermissionType.GroupActivityEdit)]
        public ActionResult Edit(long mallID, long id = 0, bool readOnly = false)
        {
            var model = new GroupDetailModel() { MallID = mallID };
            var itemModels = new List<GroupItemsDetailModel>();

            if (id > 0)
            {
                // 获取拼团详情
                var result = CMSAPIClient._client.Post<GroupGetDetailRequest, Result<GroupDetailModel>>(CMSAPIUrlConfig.GroupActivityGetDetail, new GroupGetDetailRequest
                {
                    MallID = mallID,
                    ID = id
                });
                if (result.Code != CodeEnum.Success)
                {
                    throw new Exception(result.Message);
                }
                model = result.Data;

                // 获取拼团明细列表
                itemModels = GetGroupItemModels(model);
            }
            else
            {
                model.GroupLadder = new List<GroupLadder>();
                var groupLadder = new GroupLadder();
                model.GroupLadder.Add(groupLadder);
                model.GroupLadder.Add(groupLadder);
                model.IsPublic = true;
            }
            #region 获取配置的商品金额与积分的转换比例
            var mallConfigGetUrl = string.Format(CMSAPIUrlConfig.MallConfig_Get, mallID);
            var mallConfigResult = CMSAPIClient._client.Get<Result<Entity.MallConfig>>(mallConfigGetUrl);
            if (mallConfigResult.Data == null)
            {
                mallConfigResult.Data = new Entity.MallConfig();
            }
            ViewBag.MallConfig = mallConfigResult.Data;
            #endregion
            ViewBag.groupCount = model.GroupLadder.Count;
            ViewBag.gaType = model.GAType;
            ViewBag.isParentDisCount = model.IsParentDisCount;
            ViewBag.ItemModels = itemModels;
            ViewBag.ReadOnly = readOnly;
            ViewBag.Day = model.Period / 1440;
            var temp = model.Period % 1440;
            ViewBag.Hour = temp / 60;
            ViewBag.Minute = temp % 60;

            var url = string.Format(CMSAPIUrlConfig.MallProduct_GetShops, this.MallID, true,false);
            var shopResult = CMSAPIClient._client.Get<Result<List<Mall.Entity.Shop>>>(url);
            ViewBag.Shops = shopResult.Data;
            return View("Edit", model);
        }
        private List<GroupItemsDetailModel> GetGroupItemModels(GroupDetailModel groupActivity)
        {
            var itemModels = new List<GroupItemsDetailModel>();
            //var mallID = groupActivity.MallID;
            //var id = groupActivity.ID;

            //// 获取拼团活动明细
            //var groupResult = CMSAPIClient._client.Post<GroupGetDetailRequest, Result<GroupActivity>>(CMSAPIUrlConfig.SeckillGetDetail, new GroupGetDetailRequest
            //{
            //    MallID = mallID,
            //    ID = id
            //});

            //if (groupResult.Code != CodeEnum.Success)
            //{
            //    return itemModels;
            //}

            var productIDs = groupActivity.GroupItems?.Select(t => t.ProductID)?.ToList();
            var propertyValueIds = groupActivity.GroupItems?.Select(t => t.PropertyValueIds)?.ToList();

            // 获取秒杀商品相关信息（商户、库存销售价等）
            var retList = CMSAPIClient._client.Post<GetProductAndSpecRequest, Result<ProductAndSpecDomain>>(CMSAPIUrlConfig.Product_GetProductAndSpecList, new GetProductAndSpecRequest
            {
                MallID = groupActivity.MallID,
                ProductIDs = productIDs,
                IsFilterBannedShop = false,
                PageSize = 5000
            });
            if (retList.Code != CodeEnum.Success)
            {
                return itemModels;
            }

            // 获取sku价格等信息
            var models = GroupActivityUtil.ConvertToProductAndSpecModels(retList.Data);
            itemModels = models.Where(t => propertyValueIds.Contains(t.PropertyValueIds)).ToList();

            // 设置拼团价
            foreach (var itemModel in itemModels)
            {
                var item = groupActivity.GroupItems.FirstOrDefault(t => t.ProductID == itemModel.ProductID && t.PropertyValueIds == itemModel.PropertyValueIds);
                if (item != null)
                {
                    itemModel.ID = item.ID;
                    itemModel.Rank = item.Rank;
                    itemModel.ItemID = item.ItemID;
                    itemModel.ItemType = item.ItemType;
                    itemModel.PropertyValueIds = item.PropertyValueIds;
                    itemModel.GroupLadderItems = item.GroupLadderItems;
                    itemModel.GroupStock = item.GroupStock;
                    itemModel.PutInId = item.PutInId;
                    itemModel.PutInItemId = item.PutInItemId;
                }
            }
            itemModels = itemModels.OrderByDescending(o => o.Rank).ToList();
            return itemModels;
        }

        [HttpPost]
        [CheckPermission(PermissionType.GroupActivityEdit)]
        public ActionResult DoEdit(GroupActivityRequest model)
        {
            try
            {
                #region 验证

                if (model == null)
                {
                    return Json(new { success = false, err = "参数有误" });
                }
                if (model.GroupItems == null || model.GroupItems.Count == 0)
                {
                    return Json(new { success = false, err = "请选择商品" });
                }
                if (model.GroupItems.Count > 500)
                {
                    return Json(new { success = false, err = "最多选择500个商品SKU" });
                }
                if (model.Period <= 0)
                {
                    return Json(new { success = false, err = "请选择活动有效期" });
                }
                if (string.IsNullOrWhiteSpace(model.Name))
                {
                    return Json(new { success = false, err = "请填写活动名称" });
                }
                if (model.Name.Length > 20)
                {
                    return Json(new { success = false, err = "活动名称过长" });
                }
                if (model.STime.AddMinutes(model.Period) > model.ETime)
                {
                    return Json(new { success = false, err = "拼团有效期超出活动时间" });
                }
                if (DateTime.Now.AddMinutes(model.Period) > model.ETime)
                {
                    return Json(new { success = false, err = "拼团有效期超出活动时间" });
                }
                if (model.Period < 15 || model.Period > 10080)
                {
                    return Json(new { success = false, err = "拼团有效期需在15分钟至7天之间" });
                }

                if (DateTime.Now >= model.ETime)
                {
                    return Json(new { success = false, err = "活动时间已过期" });
                }
                foreach (var item in model.GroupItems)
                {
                    if (item.Rank < 0 || item.Rank > 9999)
                    {
                        return Json(new { success = false, err = "权重必须大于等于0且小于等于9999" });
                    }
                    foreach (var priceItem in item.GroupLadderItems)
                    {
                        if (priceItem.GroupPrice <= 0 || priceItem.GroupPrice > 999999)
                        {
                            return Json(new { success = false, err = "拼团价价必须大于0且小于等于999999" });
                        }
                    }
                }
                // 检查是否存在重复sku
                var duplicateGroups = model.GroupItems.GroupBy(t => t.PropertyValueIds).Where(t => t.Count() > 1);
                if (duplicateGroups.Count() > 0)
                {
                    var skuMsg = duplicateGroups.First().ElementAt(0).PropertyValueIds;
                    return Json(new { success = false, err = $"重复的商品规格：{skuMsg}" });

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

                var result = CMSAPIClient._client.Post<GroupActivityRequest, Result<GroupActivityRequest>>(CMSAPIUrlConfig.GroupActivitySave, model);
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
        #region 商品
        /// <summary>
        /// 商品列表
        /// </summary>
        [CheckPermission(PermissionType.ProductList)]
        public ActionResult ProductListView(GetGroupProductAndSpecRequest search)
        {
            if (search.IsInit)
            {
                ViewBag.Models = new List<GroupItemModel>();
                return View();
            }

            var retList = CMSAPIClient._client.Post<GetGroupProductAndSpecRequest, Result<GroupProductAndSpecDomain>>(CMSAPIUrlConfig.GetGroupProductAndSpecList, search);
            if (retList.Code == CodeEnum.Success)
            {
                var count = retList.Data.ProductCount;
                var pager = new Pager().GetJumperForAjax(search.PageIndex, search.PageSize, (int)count, search.jsFunc + "({0})");

                var models = GroupActivityUtil.ConvertToGroupProductAndSpecModels(retList.Data);

                ViewBag.Models = models;
                ViewBag.pager = pager;
            }
            return View();
        }
        /// <summary>
        /// 选中商品列表
        /// </summary>
        //[CheckPermission(PermissionType.ProductList)]
        [HttpPost]
        public ActionResult ProductSelectedListView(GroupActivityRequest<List<GroupItemModel>> model)
        {
            ViewBag.Models = model.Products ?? new List<GroupItemModel>();
            ViewBag.gaType = model.GAType;
            ViewBag.groupCount = model.GroupCount;
            ViewBag.isParentDisCount = model.IsParentDisCount;
            return View();
        }
        #endregion
        #region 拼团配置

        public ActionResult DoSaveSetting(GroupSetting groupSetting)
        {
            try
            {
                var result = CMSAPIClient._client.Post<GroupSetting, Result<GroupSetting>>(CMSAPIUrlConfig.GroupActivitySaveSetting, groupSetting);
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
        /// 导出
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> Export(GroupListRequestModel request)
        {
            try
            {
                var result = await CMSAPIClient._client.PostAsync<GroupListRequestModel, Result>(CMSAPIUrlConfig.Group_Export, request);
                return Json(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}