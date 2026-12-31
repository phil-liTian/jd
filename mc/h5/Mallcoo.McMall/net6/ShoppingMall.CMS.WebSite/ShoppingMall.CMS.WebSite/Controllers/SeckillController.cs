using Mallcoo.PMS.Client;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Seckill;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.CMS.WebSite.Util;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Enum.PutInProduct;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    /// <summary>
    /// 秒杀活动
    /// </summary>
    
    public class SeckillController : BaseController
    {
        // GET: Seckill
        [CheckMaint(ProdCode)]
        [CheckPermission(PermissionType.SeckillList)]
        public ActionResult Index()
        {
            var result = CMSAPIClient._client.Post<GetSettingRequest, Result<SeckillSetting>>(CMSAPIUrlConfig.SeckillGetSetting, new GetSettingRequest { MallID = MallID });
            ViewBag.SeckillSetting = (result.Code == CodeEnum.Success && result.Data != null) ? result.Data : new SeckillSetting();

            ViewBag.SeckillListLink = $"{WebConfig.SiteDoamin_Shopping_M}strike/grouplist?mid={MallID}";

            return View();
        }

        /// <summary>
        /// 秒杀列表
        /// </summary>
        [ CheckMaint(ProdCode)]
        [CheckPermission(PermissionType.SeckillList)]
        public ActionResult ListView(SeckillsRequestModel request)
        {
            ViewBag.Classify = request.Classify;
            var result = CMSAPIClient._client.Post<SeckillsRequestModel, Result<List<SeckillModel>, long>>(CMSAPIUrlConfig.SeckillGetList, request);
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
        /// 秒杀明细列表
        /// </summary>
        [CheckPermission(PermissionType.SeckillList)]
        public ActionResult ItemListView(Request<List<SeckillItemModel>> model)
        {
            ViewBag.ItemModels = model.Data;
            return View();
        }

        private List<SeckillItemModel> GetSeckillItemModels(Seckill seckill)
        {
            var itemModels = new List<SeckillItemModel>();
            var mallID = seckill.MallID;
            var id = seckill.ID;



            var productIDs = seckill.Items?.Select(t => t.ProductID)?.ToList();
            var specIDs = seckill.Items?.Select(t => t.SpecID)?.ToList();

            // 获取秒杀商品相关信息（商户、库存销售价等）
            var retList = CMSAPIClient._client.Post<GetProductAndSpecRequest, Result<ProductAndSpecDomain>>(CMSAPIUrlConfig.Product_GetProductAndSpecList, new GetProductAndSpecRequest
            {
                MallID = mallID,
                ProductIDs = productIDs,
                PageSize = 5000
            });
            if (retList.Code != CodeEnum.Success)
            {
                return itemModels;
            }

            // 获取sku价格等信息
            var models = SeckillUtil.ConvertToProductAndSpecModels(retList.Data);
            itemModels = models.Where(t => specIDs.Contains(t.SpecID)).ToList();

            // 设置秒杀价
            foreach (var itemModel in itemModels)
            {
                var item = seckill.Items.FirstOrDefault(t => t.ProductID == itemModel.ProductID && t.SpecID == itemModel.SpecID);
                if (item != null)
                {
                    itemModel.SeckillPrice = item.SeckillPrice;
                    itemModel.Rank = item.Rank;
                    itemModel.Id = item.Id;
                }
            }

            // 获取秒杀商品库存
            var seckillResult = CMSAPIClient._client.Post<GetSeckillProductStockRequest, Result<GetSeckillroductStockResponse>>(CMSAPIUrlConfig.SeckillStock, new GetSeckillProductStockRequest
            {
                MallId = mallID,
                PutInIds = seckill.Items.Select(o => o.PutInId).ToList(),
                PutType = PutTypeEnum.Seckill
            });

            if (seckillResult.Code != CodeEnum.Success)
            {
                return itemModels;
            }
            if (seckillResult.Data?.list == null || seckillResult.Data.list.Count() == 0)
            {
                return itemModels;
            }
            // 设置秒杀库存
            foreach (var itemModel in itemModels)
            {
                var item = seckillResult.Data.list.FirstOrDefault(t => t.ProductID == itemModel.ProductID && t.SkuID == itemModel.SpecID && t.ChildItemId == itemModel.Id + "");
                if (item != null)
                {
                    itemModel.SeckillStock = item.StoreOverCount;
                }
            }

            return itemModels;
        }

        [CheckPermission(PermissionType.SeckillList)]
        public ActionResult Detail(long mallID, long id)
        {
            return Edit(mallID, id, true);
        }


        #region 编辑、删除、上下线

        [CheckPermission(PermissionType.SeckillEdit)]
        public ActionResult Edit(long mallID, long id = 0, bool readOnly = false)
        {
            var model = new Seckill();
            var itemModels = new List<SeckillItemModel>();

            if (id > 0)
            {
                // 获取秒杀详情
                var result = CMSAPIClient._client.Post<SeckillGetDetailRequest, Result<GetSeckillReponse>>(CMSAPIUrlConfig.SeckillGetDetail, new SeckillGetDetailRequest
                {
                    MallID = mallID,
                    ID = id
                });
                if (result.Code != CodeEnum.Success)
                {
                    throw new Exception(result.Message);
                }
                model = Web.Util.ModelConverter.ConvertObject<SeckillBModel, Seckill>(result.Data.seckill);

                // 获取秒杀明细列表
                itemModels = result.Data.seckillItems;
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

            ViewBag.ItemModels = itemModels;
            ViewBag.ReadOnly = readOnly;
            var url = string.Format(CMSAPIUrlConfig.MallProduct_GetShops, this.MallID, true, false);
            var shopResult = CMSAPIClient._client.Get<Result<List<Mall.Entity.Shop>>>(url);
            ViewBag.Shops = shopResult.Data;
            return View("Edit", model);
        }

        [HttpPost]
        [CheckPermission(PermissionType.SeckillEdit)]
        public ActionResult DoEdit(SeckillSaveRequest model)
        {
            try
            {
                // 数据验证
                var checkResult = CheckData(model);
                if (checkResult.Code != CodeEnum.Success)
                {
                    return Json(new { success = false, err = checkResult.Message });
                }

                var userID = Identity.CMSUser.ID;
                var userName = Identity.CMSUser.Name;
                var now = DateTime.Now;

                model.CreateTime = now;
                model.CreatorID = userID;
                model.Creator = userName;
                model.UpdateTime = now;
                model.Updator = userName;
                model.UpdatorID = userID;

                var result = CMSAPIClient._client.Post<SeckillSaveRequest, Result<Seckill>>(CMSAPIUrlConfig.SeckillSave, model);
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
        /// 是否已存在同时段sku（排除指定秒杀）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult ExistSamePeriod(ExistSamePeriodRequest request)
        {
            try
            {
                var result = CMSAPIClient._client.Post<ExistSamePeriodRequest, Result<List<long>>>(CMSAPIUrlConfig.SeckillExistSamePeriod, request);
                if (result.Code != CodeEnum.Success)
                {
                    return Json(new { success = false, err = result.Message });
                }
                else
                {
                    return Json(new { success = true, data = result.Data });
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
        [CheckPermission(PermissionType.SeckillEdit)]
        public ActionResult DoDelete(long mallID, long id)
        {
            try
            {
                var result = CMSAPIClient._client.Post<SeckillDeleteRequest, Result>(CMSAPIUrlConfig.SeckillDelete, new SeckillDeleteRequest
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
        [CheckPermission(PermissionType.SeckillEdit)]
        public ActionResult DoOnline(long mallID, long id)
        {
            try
            {
                var result = CMSAPIClient._client.Post<SeckillOnlineRequest, Result>(CMSAPIUrlConfig.SeckillOnline, new SeckillOnlineRequest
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
        [CheckPermission(PermissionType.SeckillEdit)]
        public ActionResult DoOffline(long mallID, long id)
        {
            try
            {
                var result = CMSAPIClient._client.Post<SeckillOfflineRequest, Result>(CMSAPIUrlConfig.SeckillOffline, new SeckillOfflineRequest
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
        /// 修改权重
        /// </summary>
        [HttpPost]
        [CheckPermission(PermissionType.SeckillEdit)]
        public ActionResult DoChangeRank(long mallID, long id, int rank)
        {
            try
            {
                var result = CMSAPIClient._client.Post<SeckillChangeRankRequest, Result>(CMSAPIUrlConfig.SeckillChangeRank, new SeckillChangeRankRequest
                {
                    MallID = mallID,
                    ID = id,
                    Rank = rank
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
        [CheckPermission(PermissionType.ProductList)]
        public ActionResult ProductListView(GetSeckillProductAndSpecRequest search)
        {
            if (search.IsInit)
            {
                ViewBag.Models = new List<SelectProductItem>();
                return View();
            }

            var retList = CMSAPIClient._client.Post<GetSeckillProductAndSpecRequest, Result<SelectProductModel>>(CMSAPIUrlConfig.GetSeckillSelectProduct, search);
            if (retList.Code == CodeEnum.Success)
            {
                var count = retList.Data.Total;
                var pager = new Pager().GetJumperForAjax(search.PageIndex, search.PageSize, (int)count, search.jsFunc + "({0})");

                ViewBag.Models = retList.Data.Products;
                ViewBag.pager = pager;
            }
            return View();
        }

        /// <summary>
        /// 选中商品列表
        /// </summary>
        [CheckPermission(PermissionType.ProductList)]
        public ActionResult ProductSelectedListView(Request<List<SeckillItemModel>> model)
        {
            ViewBag.Models = model.Data ?? new List<SeckillItemModel>();
            return View();
        }

        #endregion


        #region 秒杀配置

        public ActionResult DoSaveSetting(SeckillSetting seckillSetting)
        {
            try
            {
                var result = CMSAPIClient._client.Post<SeckillSetting, Result<SeckillSetting>>(CMSAPIUrlConfig.SeckillSaveSetting, seckillSetting);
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

        #region 秒杀二期
        /// <summary>
        /// 秒杀保存 数据验证
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private Result CheckData(SeckillSaveRequest model)
        {
            Result result = new Result();
            if (model == null)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "参数有误";
                return result;
            }
            if (string.IsNullOrWhiteSpace(model.Name))
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "请填写活动名称";
                return result;
            }
            if (model.Items == null || model.Items.Count == 0)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "请选择商品";
                return result;
            }
            if (model.ActivityType == SeckillType.TimePeriod && model.ActivityDate < DateTime.Today)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "请选择有效活动日期";
                return result;
            }
            if (model.ActivityType == SeckillType.TimePeriod && model.Period < 0)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "请选择活动时段";
                return result;
            }

            //if (model.ActivityType == SeckillType.ValidityPeriod && model.EndTime < DateTime.Today)
            //{
            //    result.Code = CodeEnum.ParamError;
            //    result.Message = "请选择有效活动日期";
            //    return result;
            //}

            if (model.ActivityType == SeckillType.ValidityPeriod && model.OpenedPT && model.PartTimeList.Count == 0)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "【时段配置】请至少选择一天";
                return result;
            }

            foreach (var item in model.Items)
            {
                if (item.Rank < 0 || item.Rank > 9999)
                {
                    result.Code = CodeEnum.ParamError;
                    result.Message = "权重必须大于等于0且小于等于9999";
                    return result;
                }

                if (item.SeckillPrice <= 0 || item.SeckillPrice > 999999)
                {
                    result.Code = CodeEnum.ParamError;
                    result.Message = "秒杀价必须大于0且小于等于999999";
                    return result;
                }
            }



            return result;
        }
        #endregion

        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> Export(SeckillsRequestModel request)
        {
            try
            {
                var result = await CMSAPIClient._client.PostAsync<SeckillsRequestModel, Result>(CMSAPIUrlConfig.Seckill_Export, request);
                return Json(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #region 商户秒杀

        /// <summary>
        /// 秒杀审批通过
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.SeckillEdit)]
        public ActionResult Approve(SeckillAuditRequest request)
        {
            try
            {
                var result = CMSAPIClient._client.Post<SeckillAuditRequest, Result>(CMSAPIUrlConfig.Seckill_Approve, request);
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(Result.Error(CodeEnum.Error,ex.Message));
            }
        }

        /// <summary>
        /// 秒杀审批驳回
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.SeckillEdit)]
        public ActionResult Reject(SeckillAuditRequest request)
        {
            try
            {
                var result = CMSAPIClient._client.Post<SeckillAuditRequest, Result>(CMSAPIUrlConfig.Seckill_Reject, request);
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(Result.Error(CodeEnum.Error,ex.Message));
            }
        }

        #endregion
    }

}
