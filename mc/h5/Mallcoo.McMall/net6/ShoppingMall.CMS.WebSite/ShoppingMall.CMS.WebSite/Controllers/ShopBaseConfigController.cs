using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Config;
using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.Entity.Other;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    public class ShopBaseConfigController : BaseController
    {
        private List<long> SupportAutfundMall = new List<long> { 10365, 12317, 12450 };

        // GET: ShopBaseConfig
        [CheckPermission(PermissionType.ShopBaseConfigEdit)]
        public ActionResult Index()
        {
            #region 获取商场关于商户显示的配置
            ShopBaseConfigRequest request = new ShopBaseConfigRequest
            {
                MallID = MallID,
                ShopID = ShopID
            };
            var getmallConfigResult = CMSAPIClient._client.Post<ShopBaseConfigRequest, Result<ShopBaseConfig>>(CMSAPIUrlConfig.ShopBaseConfig_Get, request);
            if (getmallConfigResult.Data == null)
            {
                getmallConfigResult.Data = new ShopBaseConfig()
                {
                    ShopID = this.ShopID,
                    MallID = this.MallID
                };
            }
            var CMSUserResult = CMSAPIClient._client.Get<Result<IEnumerable<ShopCMSUserModel>>>(string.Format(CMSAPIUrlConfig.ShopBaseConfig_GetShopAccount, this.MallID, ShopID));
            ViewBag.CMSUsers = new List<ShopCMSUserModel>();
            if (CMSUserResult.Code == CodeEnum.Success)
            {
                ViewBag.CMSUsers = CMSUserResult.Data;
            }
            #endregion
            if (ShopID > 0 && ShopID != WebConfig.VirtulShopID)
            {
                var data2 = new Dictionary<string, string>
            {
                { "mallID", MallID.ToString() },
                { "shopID", ShopID.ToString() }
            };
                var shopShowConfigResult = CMSAPIClient._client.Get<Result<ShopShowListModel>>(CMSAPIUrlConfig.ShopConfig_GetShopShowConfigByShopID, data2);
                ViewBag.IsMallShop = shopShowConfigResult.Data?.IsMallShop ?? false;
            }
            else
            {
                ViewBag.IsMallShop = false;
            }

            ViewBag.SupportAutfund = SupportAutfundMall.Contains(MallID);
            var api = string.Format(CMSAPIUrlConfig.MallConfig_GetMallConfig, this.MallID);
            var result = CMSAPIClient._client.Get<Result<MallConfigVm>>(api);
            ViewBag.MallConfig = result.Data.mallConfig ?? new Entity.MallConfig();
            return View(getmallConfigResult.Data);
        }

        /// <summary>
        /// 新增或更新
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ShopBaseConfigEdit)]
        public ActionResult AddUpdate(ShopConfigSaveModel model)
        {
            try
            {
                var result = CMSAPIClient._client.Post<ShopConfigSaveModel, Result>(CMSAPIUrlConfig.ShopBaseConfig_AddUpdate, model);
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new Result { Code = CodeEnum.Error, Message = ex.Message });
            }
        }


        /// <summary>
        /// 餐饮相关配置
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.TakeOutProduct)]
        public ActionResult Repast()
        {
            ShopBaseConfigRequest request = new ShopBaseConfigRequest
            {
                MallID = MallID,
                ShopID = ShopID
            };
            var getmallConfigResult = CMSAPIClient._client.Post<ShopBaseConfigRequest, Result<ShopBaseConfig>>(CMSAPIUrlConfig.ShopBaseConfig_Get, request);
            if (getmallConfigResult.Data == null)
            {
                getmallConfigResult.Data = new ShopBaseConfig()
                {
                    ShopID = this.ShopID,
                    MallID = this.MallID
                };
            }
            //获取自提点配置
            var data = new Dictionary<string, string>();
            data.Add("mallID", this.MallID.ToString());
            data.Add("shopID", this.ShopID.ToString());
            var result = CMSAPIClient._client.Get<Result<List<StorePickUpConfigResponse>>>(CMSAPIUrlConfig.StorePickUpConfig_List, data);
            ViewBag.PickUpList = result.Data;

            return View(getmallConfigResult.Data);
        }

        /// <summary>
        /// 新增或更新
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.TakeOutProduct)]
        public ActionResult SaveRepastConfig(SaveRepastConfigRequest model)
        {
            try
            {
                var result = CMSAPIClient._client.Post<SaveRepastConfigRequest, Result>(CMSAPIUrlConfig.ShopBaseConfig_SaveRepastConfig, model);
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new Result { Code = CodeEnum.Error, Message = ex.Message });
            }
        }

        #region 公共库

        /// <summary>
        /// 配置页面
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_OperateTool)]
        public ActionResult PCLIndex()
        {
            #region 获取商场关于商户显示的配置
            ShopBaseConfigRequest request = new ShopBaseConfigRequest
            {
                MallID = MallID,
                ShopID = ShopID,
            };
            var getmallConfigResult = CMSAPIClient._client.Post<ShopBaseConfigRequest, Result<ShopBaseConfig>>(CMSAPIUrlConfig.PCL_ShopBaseConfig_Get, request);
            if (getmallConfigResult.Data == null)
            {
                getmallConfigResult.Data = new ShopBaseConfig()
                {
                    ShopID = this.ShopID,
                    MallID = this.MallID
                };
            }
            ViewBag.CMSUsers = new List<ShopCMSUserModel>();

            #endregion
            ViewBag.IsMallShop = false;
            ViewBag.SupportAutfund = false;
            ViewBag.MallConfig = new Entity.MallConfig();
            return View("index", getmallConfigResult.Data);
        }

        /// <summary>
        /// 新增或更新
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_OperateTool)]
        public ActionResult AddUpdatePCL(ShopConfigSaveModel model)
        {
            try
            {
                var result = CMSAPIClient._client.Post<ShopConfigSaveModel, Result>(CMSAPIUrlConfig.PCL_ShopBaseConfig_AddUpdate, model);
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new Result { Code = CodeEnum.Error, Message = ex.Message });
            }
        }
        #endregion

        #region 集团
        /// <summary>
        /// 配置页面
        /// </summary>
        /// <returns></returns>
        [CheckGroup]
        [CheckPermission(PermissionType.GroupBaseConfig)]
        public ActionResult GroupIndex()
        {
           
            #region 获取商场关于商户显示的配置
            ShopBaseConfigRequest request = new ShopBaseConfigRequest
            {
                MallID = MallID,
                ShopID = ShopID,
                GroupID = GroupID,
            };
            var getmallConfigResult = CMSAPIClient._client.Post<ShopBaseConfigRequest, Result<ShopBaseConfig>>(CMSAPIUrlConfig.Group_ShopBaseConfig_Get, request);
            if (getmallConfigResult.Data == null)
            {
                getmallConfigResult.Data = new ShopBaseConfig()
                {
                    ShopID = this.ShopID,
                    MallID = this.MallID,
                    GroupID = this.GroupID,
                };
            }
            ViewBag.CMSUsers = new List<ShopCMSUserModel>();

            #endregion
            ViewBag.IsMallShop = false;
            ViewBag.SupportAutfund = false;
            ViewBag.MallConfig = new Entity.MallConfig();
            return View("index", getmallConfigResult.Data);
        }

        /// <summary>
        /// 新增或更新
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.GroupBaseConfig)]
        public ActionResult AddUpdateGroup(ShopConfigSaveModel model)
        {
            try
            {
                var result = CMSAPIClient._client.Post<ShopConfigSaveModel, Result>(CMSAPIUrlConfig.Group_ShopBaseConfig_AddUpdate, model);
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new Result { Code = CodeEnum.Error, Message = ex.Message });
            }
        }
        #endregion
    }
}