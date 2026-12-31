using Mc.Custom.Entity;
using Mc.Custom.Entity.CustomControl;
using Mc.Custom.MP.Business;
using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Util;
using Mc.Mall.Service.ContractModel;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class CustomControlController : BaseController
    {
        public async Task<ActionResult> WYHomeControl(long mallid)
        {
            var entity = await CustomControlSettingBusiness.FindAsync(mallid);
            if (entity == null)
            {
                entity = new CustomControlSetting()
                {
                    Items = new List<CustomControlModel>()
                    {
                        new CustomControlModel()
                    }
                };
            }
            return View(entity);
        }
        [HttpPost]
        public async Task<ActionResult> WYHomeControl(CustomControlSetting entity)
        {
            var result = new ResponseModel() { Code = 1 };
            try
            {
                await CustomControlSettingBusiness.Save(entity);
            }
            catch (Exception ex)
            {
                result.Code = 0;
                result.Message = ex.Message;
            }
            return JsonResult(result);
        }

        public async Task<ActionResult> TabSettingControl(long mallid)
        {
            var entity = await CustomControlTabSettingBusiness.FindAsync(mallid);
            if (entity == null)
            {
                entity = new CustomControlTabSetting()
                {
                    Items = new List<CustomControlTabModel>()
                    {
                        new CustomControlTabModel()
                    }
                };
            }
           
            return View(entity);
        }

        [HttpPost]
        public async Task<ActionResult> TabSettingControl(CustomControlTabSetting entity)
        {
            var result = new ResponseModel() { Code = 1 };
            try
            {
                await CustomControlTabSettingBusiness.Save(entity);
            }
            catch (Exception ex)
            {
                result.Code = 0;
                result.Message = ex.Message;
            }
           
            return JsonResult(result);
        }

        public async Task<JsonResult> GetSubDataSource(long mid)
        {
            var cid = "";
            var result = await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.Any(new Mc.MVip.Contract.Param.AnyParam
            {
                MallID = 1,
                Method = "GetShoppingList",
                Args = new List<string> { mid.ToString(), cid }
            })).ConfigureAwait(false);

            return JsonResult(result.Data.Response);
        }


        public static async Task<List<ProductCategoryModel>> GetShoppingCategoryDataSource(long mid)
        {
            var cid = "";
            var result = await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.Any(new Mc.MVip.Contract.Param.AnyParam
            {
                MallID = 1,
                Method = "GetShoppingList",
                Args = new List<string> { mid.ToString(), cid }
            })).ConfigureAwait(false);

            try
            {
                var shoppingData = Newtonsoft.Json.JsonConvert.DeserializeObject<ShoppingListResponse>(result.Data.Response);
                if (shoppingData.m == 1 && shoppingData.d != null && shoppingData.d.ProductCategoryList != null && shoppingData.d.ProductCategoryList.Count > 0)
                {
                    var shoppingList = shoppingData.d.ProductCategoryList.OrderBy(u => u.ID).ToList();
                    return shoppingData.d.ProductCategoryList;// shoppingList;
                }
                return null;

            }
            catch (Exception ex)
            {
                return null;
            }

        }


        #region 南翔印象城 定制Tab组件  积分换礼、团购、秒杀、直播、活动 5块业务数据
        [CheckPermission(PermissionList.TabModuleConfig)]
        public async Task<ActionResult> TabModule(long mallid)
        {
            ViewBag.MallID = mallid;
            var entity = await CustomControlTabSettingBusiness.FindAsync(mallid);
            if (entity == null)
            {
                entity = new CustomControlTabSetting()
                {
                    Items = new List<CustomControlTabModel>()
                    {
                        new CustomControlTabModel()
                    }
                };
            }
            var giftCategory = await Gift.Client.APIClient.GetInstance.GetCategoryListAsync(new Gift.ClientApp.Service.ContractModel.GiftCategoryRequest
            {
                MallID = mallid,
                PageIndex = 1,
                PageSize = 100
            });
            if (giftCategory.Code == 1 && giftCategory.Data != null && giftCategory.Data.Count > 0)
            {
                ViewBag.GiftCategoryList = JsonConvert.SerializeObject(giftCategory.Data);
            }
            else
            {
                var gift = new List<Gift.ClientApp.Service.ContractModel.GiftCategoryModel>()
                {
                    new Gift.ClientApp.Service.ContractModel.GiftCategoryModel()
                };
                ViewBag.GiftCategoryList = "";// JsonConvert.SerializeObject(gift);

            }

            var tuanCategory = await Tuan.Service.Client.APIClient.GetInstance.GetCategorysAsync(new Tuan.API.ContractModel.TuanList.GetCategoryList
            {
                MallID = mallid,
            });
            if (tuanCategory.Code == 1 && tuanCategory.Data != null && tuanCategory.Data.Count > 0)
            {
                ViewBag.TuanCategoryList = JsonConvert.SerializeObject(tuanCategory.Data);
            }
            else
            {
                var tuan = new List<Tuan.API.ContractModel.Dto.CategoryDto>()
                {
                    new Tuan.API.ContractModel.Dto.CategoryDto()
                };
                ViewBag.TuanCategoryList = "";// JsonConvert.SerializeObject(tuan);

            }

            var activityCategory = await Promotion.Service.Client.APIClient.GetInstance.GetCategoryListAsync(new Promotion.Service.ContractModel.PromotionCategoryListRequest
            {
                MallID = mallid,
                UsedForType = Mall.Enum.PromotionUsedForType.Activity
            });
            if (activityCategory.Code == 1 && activityCategory.Data != null && activityCategory.Data.Count > 0)
            {
                ViewBag.ActivityCategoryList = JsonConvert.SerializeObject(activityCategory.Data);
            }
            else
            {
                var activity = new List<Promotion.Service.ContractModel.PromotionCategoryModel>()
                {
                    new Promotion.Service.ContractModel.PromotionCategoryModel()
                };
                ViewBag.ActivityCategoryList = "";// JsonConvert.SerializeObject(activity);

            }

            var shoppingCategory = await GetShoppingCategoryDataSource(mallid);
            if (shoppingCategory != null && shoppingCategory.Count > 0)
            {
                ViewBag.ShoppingCategoryList = JsonConvert.SerializeObject(shoppingCategory);
            }
            else
            {
                ViewBag.ShoppingCategoryList = "";// JsonConvert.SerializeObject(activity);
            }


            return View(entity);
        }

        [HttpPost]
        public async Task<ActionResult> SaveTabModule(CustomControlTabSetting entity)
        {
            var result = new ResponseModel() { Code = 1 };
            try
            {
                await CustomControlTabSettingBusiness.Save(entity);
            }
            catch (Exception ex)
            {
                result.Code = 0;
                result.Message = ex.Message;
            }

            return JsonResult(result);
        }
        #endregion
    }
}