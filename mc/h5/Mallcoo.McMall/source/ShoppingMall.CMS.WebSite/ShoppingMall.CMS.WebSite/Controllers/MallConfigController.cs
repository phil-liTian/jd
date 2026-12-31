using Mall.Entity;
using Mallcoo.PMS.Client;
using NPOI.SS.Formula.Functions;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.CMS.WebSite.Models;
using ShoppingMall.CMS.WebSite.Service;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Other;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    /// <summary>
    /// 商场基础配置
    /// </summary>
    [CheckMaint(ProdCode)]
    public class MallConfigController : BaseController
    {
        /// <summary>
        /// 首页
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.MallConfigEdit)]
        public ActionResult Index()
        {
            var api = string.Format(CMSAPIUrlConfig.MallConfig_GetMallConfig, this.MallID);
            var result = CMSAPIClient._client.Get<Result<MallConfigVm>>(api);
            MallConfig config = result.Data.mallConfig;
            ViewBag.OpenQyWx = result.Data.OpenQyWx;
            if (config == null)
            {
                config = new MallConfig()
                {
                    MallID = this.MallID,
                    IsProductChangeOnSale = false
                };
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(config.QiyukfCode))
                {
                    config.QiyukfCode = HttpUtility.HtmlDecode(config.QiyukfCode);

                    //老数据，QiyukfCode有js地址，CustServiceStatus没有状态值时，默认为开通客服
                    if (!config.CustServiceStatus.HasValue)
                    {
                        config.CustServiceStatus = ShoppingMall.Enum.CustomerServiceStatus.Open;
                    }
                }

                if (!string.IsNullOrWhiteSpace(config.QiyukfCode))
                {
                    config.QiyukfCode2 = HttpUtility.HtmlDecode(config.QiyukfCode2);
                }
            }
            CardLevelModel cardLevelModel = MallCardService.GetInstance.GetCardLevelByMallID(MallID);

            ViewBag.MallCardLevelList = cardLevelModel.MallCardLevelList;
            ViewBag.VIPCardLevelList = cardLevelModel.MemberCardConfig;
            ViewBag.AdjustBonusRateRecord = result.Data.adjustBonusRateRecord;
            return View(config);
        }


        /// <summary>
        /// 添加更新
        /// </summary>
        /// <returns></returns>
        [ValidateInput(false)]
        [CheckPermission(PermissionType.MallConfigEdit)]
        public ActionResult AddUpdate(MallConfig model)
        {
            try
            {
                //表示 1.00 元 可以折合成多少积分
                model.ProductMoney = 1.00M;
                int productBonusInt = (int)model.ProductBonus;
                if (model.ProductBonus <= 0 || model.ProductBonus != productBonusInt)
                {
                    throw new Exception("积分金额换算比率的【积分】必须要是大于0的整数");
                }
                if (model.ProductBonus > 9999) { model.ProductBonus = 9999; }

                model.CustServiceStatus = model.CustServiceStatus;

                //if (model.CustServiceStatus == CustomerServiceStatus.Open)
                //{
                //    if (string.IsNullOrWhiteSpace(model.QiyukfCode))
                //    {
                //        throw new Exception("客服接入地址必填");
                //    }
                //    model.QiyukfCode = HttpUtility.HtmlEncode(model.QiyukfCode);
                //}
                //else if (model.CustServiceStatus == CustomerServiceStatus.Close)
                //{
                //    if (string.IsNullOrWhiteSpace(model.QiyukfCode2))
                //    {
                //        throw new Exception("客服接入暂不开通文案必填");
                //    }
                //    model.QiyukfCode2 = HttpUtility.HtmlEncode(model.QiyukfCode2);
                //}
                var result = CMSAPIClient._client.Post<MallConfig, Result>(CMSAPIUrlConfig.MallConfig_AddUpdate, model);

                if (result.Code == CodeEnum.Success)
                {
                    return Json(new { });
                }
                else
                {
                    return Json(new { AlertMessage =result.Message });
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }

        /// <summary>
        /// 添加积分金额调整记录
        /// </summary>
        /// <param name="reques"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.MallConfigEdit)]
        public ActionResult AdjustBonusRate(AdjustBonusRateRequest reques)
        {
            var result = CMSAPIClient._client.Post<AdjustBonusRateRequest, Result>(CMSAPIUrlConfig.MallConfig_AdjustBonusRate, reques);
            return Json(result);
        } 
        
        /// <summary>
        /// 重置积分金额调整
        /// </summary>
        /// <param name="reques"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.MallConfigEdit)]
        public ActionResult ResetBonusRate(AdjustBonusRateRequest reques) {
            var result = CMSAPIClient._client.Post<AdjustBonusRateRequest, Result>(CMSAPIUrlConfig.MallConfig_ResetBonusRate, reques);
            return Json(result);
        }

        /// <summary>
        /// 获取商场楼层信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public JsonResult GetMallFloors() {
            var result = CMSAPIClient._client.Get<Result<List<string>>>(CMSAPIUrlConfig.MallConfig_GetMallFloors+ "?mallID="+MallID, new Dictionary<string,string>());
            return Json(result);
        }

        /// <summary>
        /// 消息推送配置
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.MallConfigEdit)]
        public ActionResult MessageConfig()
        {
            ViewBag.MallID = MallID;
            return View();
        }

        /// <summary>
        /// 获取商场消息推送配置
        /// </summary>
        /// <returns></returns>
        public JsonResult GetMessageConfig()
        {
            var url = CMSAPIUrlConfig.MallConfig_MessageConfig + "?mallId=" + MallID;
            var result = CMSAPIClient._client.Get<Result<MessageConfig>>(url);
            return Json(result);
        }

        /// <summary>
        /// 保存商场消息推送配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public JsonResult SaveMessageConfig(SaveMessageConfigRequest request)
        {
            var result = CMSAPIClient._client.Post<SaveMessageConfigRequest, Result>(CMSAPIUrlConfig.MallConfig_SaveMessageConfig, request);
            return Json(result);
        }

        /// <summary>
        ///  保存专属客服 企业微信配置
        /// </summary>
        /// <param name="reques"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.KfQyWxConfig)]
        public ActionResult SaveQyWxConfig(SaveQyWxConfigRequest request)
        {
            var result = CMSAPIClient._client.Post<SaveQyWxConfigRequest, Result>(CMSAPIUrlConfig.MallConfig_SaveQyWxConfig, request);
            return Json(result);
        }

        /// <summary>
        /// 获取专属客服 企业微信配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.KfQyWxConfig)]
        public JsonResult GetQyWxConfig() {
            var mallConfigGetUrl = string.Format(CMSAPIUrlConfig.MallConfig_Get, MallID);
            var mallConfigResult = CMSAPIClient._client.Get<Result<MallConfig>>(mallConfigGetUrl);
            var mallConfig = mallConfigResult.Data ?? new MallConfig();
            var result = new Result<long>();
            result.Data = mallConfig.QyWxConfigID;
            return Json(result);
        }

        #region 抖音相关 配置

        /// <summary>
        /// 抖音小程序配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult SaveTiktokAppletConfig(TiktokAppletConfig request)
        {
            return Json(CMSAPIClient._client.Post<TiktokAppletConfig, Result>(CMSAPIUrlConfig.TiktokApplet_SaveConfig, request));
        }

        #endregion
    }
}