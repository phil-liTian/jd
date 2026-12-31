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
using System.Web.Mvc;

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
    }
}