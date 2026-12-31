using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Api.Pgae;
using ShoppingMall.CMS.BusinessModel.Custom.Dto;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.BusinessModel.Custom.Response;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.CMS.WebSite.Controllers.Custom
{
    public class DepositConfigController : BaseController
    {
        /// <summary>
        /// 寄存配置
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.JiuCustom)]
        public ActionResult Index()
        {
            var url = string.Format(CMSAPIUrlConfig.MallProduct_GetShops, this.MallID, true,false);
            var result = CMSAPIClient._client.Get<Result<List<Mall.Entity.Shop>>>(url);

            ViewBag.MallID = MallID;
            return View(result.Data);
        }


        /// <summary>
        /// 寄存配置列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.JiuCustom)]
        public ActionResult ListView(GetDepositConfigListRequest request)
        {
            var result = CMSAPIClient._client.Post<GetDepositConfigListRequest, Result<GetDepositConfigListResponse>>(CMSAPIUrlConfig.Custom_DepositList, request);
            if (result.Code == CodeEnum.Error)
            {
                return Json(new { success = false, err = "查询失败" });
            }
            else
            {
                var pager = new Pager().GetJumperForAjax(request.PageIndex, request.PageSize, (int)result.Data.TotalCount, "getList({0})");

                ViewBag.pager = pager;
                ViewBag.Models = result.Data.DepositConfigDtos;
                return View();
            }
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="id"></param>
        /// <param name="readOnly"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.JiuCustom)]
        public ActionResult Edit([FromQuery]long mallID, [FromQuery]long id = 0, bool readOnly = false)
        {
            var model = new DepositConfigDto() { MallID = mallID };
            if (id > 0)
            {
                // 获取寄存配置规则
                var result = CMSAPIClient._client.Post<GetDepositConfigRequest, Result<DepositConfigDto>>(CMSAPIUrlConfig.Custom_DepositGetOne, new GetDepositConfigRequest
                {
                    MallID = mallID,
                    ID = id
                });
                if (result.Code != CodeEnum.Success)
                {
                    throw new Exception(result.Message);
                }
                model = result.Data;

                var shop = MallShopClient.GetShopCompact(model.ShopID);
                ViewBag.Shop = shop??new ShopCompact();

                ViewBag.itemListJson = Newtonsoft.Json.JsonConvert.SerializeObject(model.Items); 
            }
            else
            {
                //获取所有商户信息
                var url = string.Format(CMSAPIUrlConfig.MallProduct_GetShops, this.MallID, true, false);
                var shopResult = CMSAPIClient._client.Get<Result<List<Mall.Entity.Shop>>>(url);
                ViewBag.Shops = shopResult.Data;
            }
          
            return View("Edit", model);
        }

        /// <summary>
        /// 保存
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.JiuCustom)]
        [ValidateInput(false)]
        public ActionResult DoEdit(SaveDepositConfigRequest model)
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
                    return Json(new { success = false, err = "请选择寄存方式" });
                }
                if (model.Items.Count > 10)
                {
                    return Json(new { success = false, err = "最多选择10个寄存方式" });
                }
                if (model.ShopID <= 0)
                {
                    return Json(new { success = false, err = "请选择商铺" });
                }
                if (model.EffectTime<=0)
                {
                    return Json(new { success = false, err = "请填写有效的寄存最长时效" });
                }
                if (model.BillTime <= 0)
                {
                    return Json(new { success = false, err = "请填写有效的寄存超时处理时间" });
                }
                if (model.RecycleTime <= 0)
                {
                    return Json(new { success = false, err = "请填写有效的超时回收时间" });
                }
                if (model.RenewTime <= 0)
                {
                    return Json(new { success = false, err = "请填写有效的寄存续费时间" });
                }

                foreach (var item in model.Items)
                {
                    //if (string.IsNullOrEmpty(item.Name) || item.Name.Length > 8 )
                    //{
                    //    return Json(new { success = false, err = item.Name+ "的名称，限8个字" });
                    //}

                    //if (string.IsNullOrEmpty(item.Desc) || item.Desc.Length > 50)
                    //{
                    //    return Json(new { success = false, err = item.Name + "的介绍文案，限50个字" });
                    //}

                    if (string.IsNullOrEmpty(item.Photo))
                    {
                        return Json(new { success = false, err = item.Name + "的图片未选择" });
                    }
                }
                #endregion


                var result = CMSAPIClient._client.Post<SaveDepositConfigRequest, Result>(CMSAPIUrlConfig.Custom_DepositSave, model);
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
        /// 设置为厂长推荐
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public ActionResult Recommend(DepositRecommendRequest request) {
            var result = CMSAPIClient._client.Post<DepositRecommendRequest, Result>(CMSAPIUrlConfig.Custom_DepositRecommend, request);
            return Json(result);
        }
        /// <summary>
        /// 取消厂长推荐
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public ActionResult CancelRecommend(DepositRecommendRequest request)
        {
            var result = CMSAPIClient._client.Post<DepositRecommendRequest, Result>(CMSAPIUrlConfig.Custom_DepositCancelRecommend, request);
            return Json(result);
        } 
        
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public ActionResult SaveExpressWay([FromQuery]long id, [FromQuery] ExpressWayEnum expressWay)
        {
            var dict = new Dictionary<string, string>();
            dict.Add("id", id.ToString());
            dict.Add("expressWay", expressWay.ToString());
            var result = CMSAPIClient._client.Post<Result>(CMSAPIUrlConfig.Custom_SaveExpressWay, new Dictionary<string, string>(), dict);
            return Json(result);
        }
    }
}