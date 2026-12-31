using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.CMS.WebSite.Models;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    /// <summary>
    /// 渠道列表
    /// </summary>
    public class PCLChannelController : BaseController
    {
        /// <summary>
        ///  首页-查询
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_ChannelList)]
        public ActionResult Index()
        {
            return View();
        }
        /// <summary>
        /// 渠道列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_ChannelList)]
        public ActionResult PCLChannels(ProductChannelSearch model)
        {
            try
            {
                var result = CMSAPIClient._client.Post<ProductChannelSearch, Result<ProductChannelDomain>>(CMSAPIUrlConfig.PCL_ChannelList, model);
                if (result.Code == CodeEnum.Success)
                {
                    ViewBag.Page = new Pager().GetJumperForAjax(model.PageIndex, model.PageSize, result.Data.ProductChannelCount, "getProductChannelList({0})");
                    return View(result.Data);
                }
                else
                {
                    throw result.Exception;
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }


        /// <summary>
        /// 渠道编辑页面
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_ChannelEdit)]
        public ActionResult UpdateChannel(long id)
        {
            try
            {
                var result = CMSAPIClient._client.Post<ProductChannelSearch, Result<ProductChannelDomain>>(CMSAPIUrlConfig.PCL_ChannelList, new ProductChannelSearch() { Id = id, PageIndex = 1 });
                if (result.Code != CodeEnum.Success)
                {
                    throw result.Exception;
                }

                if (result.Data.ProductChannels.Count == 0)
                {
                    throw new Exception("未查询到相关记录");
                }

                var devlierResult = CMSAPIClient._client.Get<Result<List<DeliverTemplateByTierTypeModel>>>(CMSAPIUrlConfig.DeliverTemplate_GetListByTierType);
                ViewBag.DeliverList = devlierResult.Data;

                return View(result.Data.ProductChannels[0]);
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }


        }
        /// <summary>
        /// 渠道新增页面
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_ChannelEdit)]
        public ActionResult AddChannel(ProductChannel model)
        {
            var result = CMSAPIClient._client.Get<Result<List<DeliverTemplateByTierTypeModel>>>(CMSAPIUrlConfig.DeliverTemplate_GetListByTierType);
            ViewBag.DeliverList = result.Data;

            return View();
        }

        /// <summary>
        /// 渠道新增和修改控制器
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_ChannelEdit)]
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult AddUpdateChannel(ProductChannel model)
        {
            try
            {
                #region 数据校验
                if (model.Name == null || string.IsNullOrEmpty(model.Name.ToString().Trim()))
                {
                    throw new Exception("渠道名称不可为空");
                }
                model.Name = model.Name.Trim();
                if (model.DeliverTemplateID < 0)
                {
                    throw new Exception("请选择一个运费模板");
                }

                if (model.Comment != null && model.Comment.Length > 200)
                {
                    throw new Exception("商品库备注超出字数限制");
                }
                #endregion

                var result = CMSAPIClient._client.Post<ProductChannel, Result<ProductChannelDomain>>(CMSAPIUrlConfig.PCL_ChannelEdit, model);
                if (result.Code != CodeEnum.Success)
                {
                    throw result.Throw();
                }
                else
                {
                    return Json(new { });
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }

        /// <summary>
        ///  根据类型获取运费模板
        /// </summary>
        /// <param name="MallId"></param>
        /// <returns></returns>
        public JsonResult GetDeliverTemplates(ProductSource3TP sourceType = ProductSource3TP.MallCoo)
        {
            var result = CMSAPIClient._client.Get<Result<List<DeliverTemplateByTierTypeModel>>>(CMSAPIUrlConfig.DeliverTemplate_GetListByTierType);

            if (result.Code == CodeEnum.Success)
            {
                var returnData = result.Data;
                if (sourceType == ProductSource3TP.JD || sourceType == ProductSource3TP.JDCPT || sourceType == ProductSource3TP.JDWorldwide || sourceType == ProductSource3TP.JDVOP)
                {
                    returnData = result.Data.Where(x => x.TransportFormTypeList.Contains(TransportFormType.JDProduct)).ToList();
                }
                else
                {
                    returnData = result.Data.Where(x => x.TransportFormTypeList.Contains(TransportFormType.JDProduct) == false).ToList();
                }

                return Json(new { model = returnData });
            }
            else
            {
                return Json(new { msg = "查询失败" });
            }
        }

        /// <summary>
        /// 获取jdvop 账户余额
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public JsonResult VopAccountBalance(ProductSource3TP type = ProductSource3TP.JDVOP)
        {
            var result = CMSAPIClient._client.Post<object, Result<string>>(CMSAPIUrlConfig.PCL_Channel_VOP_Balance + "?type=" + type, null);
            return Json(result);
        }


        /// <summary>
        /// 渠道清结算中心资金池余额列表
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_ChannelList)]
        public ActionResult SettlementBalanceList(GetSettlementBalanceListRequest request)
        {
            try
            {
                var result = CMSAPIClient._client.Post<GetSettlementBalanceListRequest, Result<List<SettlementBalanceModel>>>(CMSAPIUrlConfig.PCL_Channel_Settlement_Balance, request);
                if (result.Code == CodeEnum.Success)
                {
                    return View(result.Data);
                }
                else
                {
                    throw result.Exception;
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }



        #region 集团层

        [CheckGroup]
        [CheckPermission(PermissionType.GroupProduct)]
        public ActionResult GroupIndex()
        {
            return View("Index");
        }

        /// <summary>
        /// 渠道列表
        /// </summary>
        /// <returns></returns>
        [CheckGroup]
        [CheckPermission(PermissionType.GroupProduct)]
        public ActionResult PCLChannelsForGroup(ProductChannelSearch model)
        {
            try
            {
                var result = CMSAPIClient._client.Post<ProductChannelSearch, Result<ProductChannelDomain>>(CMSAPIUrlConfig.Group_ChannelList, model);
                if (result.Code == CodeEnum.Success)
                {
                    ViewBag.Page = new Pager().GetJumperForAjax(model.PageIndex, model.PageSize, result.Data.ProductChannelCount, "getProductChannelList({0})");
                    return View("PCLChannels", result.Data);
                }
                else
                {
                    throw result.Exception;
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }

        /// <summary>
        /// 渠道新增页面
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [CheckGroup]
        [CheckPermission(PermissionType.GroupProduct)]
        public ActionResult GroupAddChannel(ProductChannel model)
        {
            //var result = CMSAPIClient._client.Get<Result<List<DeliverTemplateByTierTypeModel>>>(CMSAPIUrlConfig.Group_DeliverTemplate_GetListByTierType+GroupID);
            ViewBag.DeliverList = new List<DeliverTemplateByTierTypeModel>() ;
            return View("AddChannel");
        }


        /// <summary>
        ///  根据类型获取运费模板
        /// </summary>
        /// <param name="MallId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.GroupProduct)]
        public JsonResult GetDeliverTemplatesForGroup(ProductSource3TP sourceType = ProductSource3TP.MallCoo)
        {
            var result = CMSAPIClient._client.Get<Result<List<DeliverTemplateByTierTypeModel>>>(CMSAPIUrlConfig.Group_DeliverTemplate_GetListByTierType+ GroupID);

            if (result.Code == CodeEnum.Success)
            {
                var returnData = result.Data;
                //if (sourceType == ProductSource3TP.JD || sourceType == ProductSource3TP.JDCPT || sourceType == ProductSource3TP.JDWorldwide || sourceType == ProductSource3TP.JDVOP)
                //{
                //    returnData = result.Data.Where(x => x.TransportFormTypeList.Contains(TransportFormType.JDProduct)).ToList();
                //}
                //else
                //{
                //    returnData = result.Data.Where(x => x.TransportFormTypeList.Contains(TransportFormType.JDProduct) == false).ToList();
                //}

                return Json(new { model = returnData });
            }
            else
            {
                return Json(new { msg = "查询失败" });
            }
        }

        /// <summary>
        /// 渠道编辑页面
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>

        [CheckGroup]
        [CheckPermission(PermissionType.GroupProduct)]
        public ActionResult UpdateChannelForGroup(long id,long mgroupid)
        {
            try
            {
                var result = CMSAPIClient._client.Post<ProductChannelSearch, Result<ProductChannelDomain>>(CMSAPIUrlConfig.Group_ChannelList, new ProductChannelSearch() { Id = id, PageIndex = 1, GroupID = mgroupid });
                if (result.Code != CodeEnum.Success)
                {
                    throw result.Exception;
                }

                if (result.Data.ProductChannels.Count == 0)
                {
                    throw new Exception("未查询到相关记录");
                }

                var devlierResult = CMSAPIClient._client.Get<Result<List<DeliverTemplateByTierTypeModel>>>(CMSAPIUrlConfig.Group_DeliverTemplate_GetListByTierType);
                ViewBag.DeliverList = devlierResult.Data;

                return View("UpdateChannel", result.Data.ProductChannels[0]);
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }


        }


        /// <summary>
        /// 渠道新增和修改控制器
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateInput(false)]
        [CheckGroup]
        [CheckPermission(PermissionType.GroupProduct)]
        public ActionResult AddUpdateChannelForGroup(ProductChannel model)
        {
            try
            {
                #region 数据校验
                if (model.Name == null || string.IsNullOrEmpty(model.Name.ToString().Trim()))
                {
                    throw new Exception("渠道名称不可为空");
                }
                model.Name = model.Name.Trim();
                if (model.DeliverTemplateID < 0)
                {
                    throw new Exception("请选择一个运费模板");
                }

                if (model.Comment != null && model.Comment.Length > 200)
                {
                    throw new Exception("商品库备注超出字数限制");
                }
                #endregion

                var result = CMSAPIClient._client.Post<ProductChannel, Result<ProductChannelDomain>>(CMSAPIUrlConfig.Group_ChannelEdit, model);
                if (result.Code != CodeEnum.Success)
                {
                    throw result.Throw();
                }
                else
                {
                    return Json(new { });
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }

        #endregion
    }
}