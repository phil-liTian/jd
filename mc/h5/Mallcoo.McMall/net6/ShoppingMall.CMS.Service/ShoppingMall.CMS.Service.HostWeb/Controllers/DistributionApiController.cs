using Mc.MPUserIdentity.ContractModel;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Api.Request;
using ShoppingMall.CMS.BusinessModel.Api.Response;
using ShoppingMall.CMS.Service.HostWeb.Core;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 提供给猫管家的分销接口api
    /// </summary>
    public class DistributionApiController : BaseApiController
    {

        /// <summary>
        ///  分销信息总览
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.DistributionMG)]
        [HttpPost]
        [CheckUltraVires]
        public Result<DisSummaryResponse> Summary(DisSummaryRequest request)
        {
            //CMSUserSModel cmsUser = new CMSUserSModel()
            //{
            //    ID= 123675,
            //    Name= "xyc40",
            //    Mobile= "13007567542"
            //};
            //return DistributionBusiness.GetInstance.Summary(request, cmsUser);
            return DistributionBusiness.GetInstance.Summary(request, this.CurrentCMSUser);
        }

        /// <summary>
        /// 分销商品内容列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.DistributionMG)]
        [HttpPost]
        [CheckUltraVires]
        public Result<DisItemListResponse> ItemList(DisItemListRequest request)
        {
            return DistributionBusiness.GetInstance.MgItemList(request);
        } 

        /// <summary>
        /// 分销收益明细
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.DistributionMG)]
        [HttpPost]
        public Result<DisOrderDetailListResponse> DOrderDetailList(DisOrderDetailListRequest request)
        {
            return DistributionBusiness.GetInstance.DOrderDetailList(request, this.CurrentCMSUser);
        }
    }
}