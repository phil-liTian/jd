using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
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
    /// 猫管家调用接口
    /// </summary>
    public class ShopProductApiController : BaseApiController
    {
        /// <summary>
        /// 商品相关信息新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ProductEdit)]
        [HttpPost]
        public async Task<Result<long>> AddUpdate(ProductAddUpdateModel entity)
        {
            var hasVires = CheckLoginUtil.CheckCurrentUserHasMallPermission(mallID: Convert.ToInt64(entity.Product?.MallID ?? 0));
            if (!hasVires)
            {
                return Result<long>.Error(CodeEnum.Error, "无权限");
            }
            return await ShopProductBusiness.GetInstance.AddUpdate(entity, this.ToUser(), CurrentCMSUser, true);
        }


        /// <summary>
        /// 商场保存前校验
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ProductEdit)]
        [HttpPost]
        public async Task<Result> PreCheck([FromBody] ProductAddUpdateModel entity)
        {
            return await ShopProductBusiness.GetInstance.CheckProduct(entity, CurrentCMSUser, true);
        }

        /// <summary>
        /// 获取自提点配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopId"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckPermission(PermissionType.ProductEdit)]
        [CheckUltraVires]
        public Result<List<GetProductPickUpResponse>> GetProductPickUp(long mallId, long shopId)
        {
            var result = new Result<List<GetProductPickUpResponse>>();
            var data = StorePickUpConfigBusiness.GetInstance.GetList(mallId, shopId);
            result.Data = data.Select(o => new GetProductPickUpResponse { Id = o.ID, Address = o.PText + o.CText + o.AText + o.Address }).ToList();
            return result;
        }

    }
}
