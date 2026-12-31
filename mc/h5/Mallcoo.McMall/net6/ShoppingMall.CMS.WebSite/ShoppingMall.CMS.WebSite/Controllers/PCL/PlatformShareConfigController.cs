using Mc.Mall.Service.ContractModel;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Config;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    /// <summary>
    /// 平台分账商场配置
    /// </summary>
    public class PlatformShareConfigController : BaseController
    {
        /// <summary>
        /// 平台分账商场配置列表页面
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            //获取商场列表
            var resultMalls = CMSAPIClient._client.Get<Result<List<MallInfoModel>>>(CMSAPIUrlConfig.Order_GetOpenedMalls);
            ViewBag.Malls = resultMalls.Data;

            #region 获取渠道列表：JDVOP、京东国际
            ProductChannelSourceTypeSearch search = new ProductChannelSourceTypeSearch
            {
                SourceTypes = new List<ProductSource3TP>()
                {
                    ProductSource3TP.JDVOP, ProductSource3TP.JDInternational, ProductSource3TP.JDWorldwide, ProductSource3TP.Fulu
                }
            };
            var rusultChannels = CMSAPIClient._client.Post<ProductChannelSourceTypeSearch, Result<ProductChannelDomain>>(CMSAPIUrlConfig.PCL_GetChannelsBySourceType, search);
            var channels = rusultChannels.Data.ProductChannels;
            ViewBag.Channels = channels;
            #endregion

            return View();
        }


        /// <summary>
        /// 查询不需要显示的商户ID集合
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public ActionResult GetNotShopIdList(long mallID, long? id)
        {
            var result = new Result<List<long>>();

            var url = string.Format(CMSAPIUrlConfig.PlatformShareConfig_GetNotShopIdList, mallID, id);
            var shopIdResult = CMSAPIClient._client.Get<Result<List<long>>>(url);
            result.Data = shopIdResult.Data;

            return Json(result);
        }

        /// <summary>
        /// 平台分账商场配置页面表格
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.PlatformShareConfigEdit)]
        public ActionResult ConfigListPage(PlatformBrokerageConfigSearch search)
        {
            try
            {
                var configListResult = CMSAPIClient._client.Post<PlatformBrokerageConfigSearch, Result<PlatformBrokerageConfigModel>>(CMSAPIUrlConfig.PlatformShareConfig_GetList, search);
                if (configListResult.Code == CodeEnum.Success
                   && configListResult.Data.ConfigList != null
                   && configListResult.Data.ConfigList.Count > 0)
                {
                    configListResult.Data.Page = new Pager().GetJumperForAjax(search.PageIndex, search.PageSize, (int)configListResult.Data.Count, "configlist.getConfigList({0})");
                }
                return View(configListResult.Data);
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }

        /// <summary>
        /// 编辑平台分账商场配置
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PlatformShareConfigEdit)]
        public ActionResult UpdateConfig(UpdatePSConfigModel model)
        {
            try
            {
                var updateResult = CMSAPIClient._client.Post<UpdatePSConfigModel, Result>(CMSAPIUrlConfig.PlatformShareConfig_UpdateConfig, model);
                return Json(updateResult);
            }
            catch (Exception)
            {
                var result = new Result();
                result.Code = CodeEnum.Error;
                result.Message = "编辑平台分账商场配置异常";
                return Json(result);
            }

        }

        #region 集团层

        /// <summary>
        /// 平台分账商场配置列表页面
        /// </summary>
        /// <returns></returns>
        [CheckGroup]
        [CheckPermission(PermissionType.GroupSubAccount)]
        public ActionResult GroupIndex()
        {
            //获取商场列表
            var resultMalls = CMSAPIClient._client.Get<Result<List<MallInfoModel>>>(CMSAPIUrlConfig.Group_Order_GetOpenedMalls + GroupID);
            ViewBag.Malls = resultMalls.Data;

            #region 获取渠道列表：JDVOP、京东国际
            ProductChannelSourceTypeSearch search = new ProductChannelSourceTypeSearch
            {
                SourceTypes = new List<ProductSource3TP>()
                {
                    ProductSource3TP.MallCoo,
                    ProductSource3TP.None
                },
                GroupID = GroupID
            };
            var rusultChannels = CMSAPIClient._client.Post<ProductChannelSourceTypeSearch, Result<ProductChannelDomain>>(CMSAPIUrlConfig.Group_GetChannelsBySourceType, search);
            var channels = rusultChannels.Data.ProductChannels;
            ViewBag.Channels = channels;
            #endregion

            return View();
        }


        /// <summary>
        /// 获取指定商场对应的收款商户号
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.GroupSubAccount)]
        public ActionResult GetSharePayAccountByMall(long mallID,long mgroupId)
        {
            //获取收款商户号
            //获取其对应的商场抽佣账号数据集合
            GetSharePayAccountForDDLRequest sharePayAccountRequest = new GetSharePayAccountForDDLRequest()
            {
                MallID = MallID,
                GroupID= mgroupId
            };
            List<GetSharePayAccountForDDLModel> sharePayModelList = CMSAPIClient._client.Post<GetSharePayAccountForDDLRequest, Result<List<GetSharePayAccountForDDLModel>>>(CMSAPIUrlConfig.Group_ShopConfig_GetSharePayAccount, sharePayAccountRequest).Data;
            if (sharePayModelList == null)
            {
                sharePayModelList = new List<GetSharePayAccountForDDLModel>();
            }
            return Json(sharePayModelList);
        }


        /// <summary>
        /// 平台分账商场配置页面表格
        /// </summary>
        /// <returns></returns>
        [CheckGroup]
        [CheckPermission(PermissionType.GroupSubAccount)]
        public ActionResult ConfigListPageForGroup(PlatformBrokerageConfigSearch search)
        {
            try
            {
                search.GroupID = GroupID;
                var configListResult = CMSAPIClient._client.Post<PlatformBrokerageConfigSearch, Result<PlatformBrokerageConfigModel>>(CMSAPIUrlConfig.Group_PlatformShareConfig_GetList, search);
                if (configListResult.Code == CodeEnum.Success
                   && configListResult.Data.ConfigList != null
                   && configListResult.Data.ConfigList.Count > 0)
                {
                    configListResult.Data.Page = new Pager().GetJumperForAjax(search.PageIndex, search.PageSize, (int)configListResult.Data.Count, "configlist.getConfigList({0})");
                }
                return View(configListResult.Data);
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }
        /// <summary>
        /// 编辑平台分账商场配置
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [CheckGroup]
        [CheckPermission(PermissionType.GroupSubAccount)]
        public ActionResult UpdateConfigForGroup(UpdatePSConfigModel model)
        {
            try
            {
                var updateResult = CMSAPIClient._client.Post<UpdatePSConfigModel, Result>(CMSAPIUrlConfig.Group_PlatformShareConfig_UpdateConfig, model);
                return Json(updateResult);
            }
            catch (Exception)
            {
                var result = new Result();
                result.Code = CodeEnum.Error;
                result.Message = "编辑平台分账商场配置异常";
                return Json(result);
            }

        }

        /// <summary>
        /// 配置启用
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [CheckGroup]
        [CheckPermission(PermissionType.GroupSubAccount)]
        public ActionResult ConfigEnableForGroup(ChangeStatusForGroupRequest request)
        {
            try
            {
                var updateResult = CMSAPIClient._client.Post<ChangeStatusForGroupRequest, Result>(CMSAPIUrlConfig.Group_PlatformShareConfig_ConfigEnable, request);
                return Json(updateResult);
            }
            catch (Exception ex)
            {
                var result = new Result();
                result.Code = CodeEnum.Error;
                result.Message = ex.Message;
                return Json(result);
            }

        }

        /// <summary>
        /// 配置禁用
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [CheckGroup]
        [CheckPermission(PermissionType.GroupSubAccount)]
        public ActionResult ConfigDisEnableForGroup(ChangeStatusForGroupRequest request)
        {
            try
            {
                var updateResult = CMSAPIClient._client.Post<ChangeStatusForGroupRequest, Result>(CMSAPIUrlConfig.Group_PlatformShareConfig_ConfigDisEnable, request);
                return Json(updateResult);
            }
            catch (Exception ex)
            {
                var result = new Result();
                result.Code = CodeEnum.Error;
                result.Message = ex.Message;
                return Json(result);
            }

        }
        #endregion
    }
}