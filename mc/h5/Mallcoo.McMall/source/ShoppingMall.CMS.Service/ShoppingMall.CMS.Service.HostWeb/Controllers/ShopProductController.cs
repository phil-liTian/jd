using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    public class ShopProductController : BaseApiController
    {

        /// <summary>
        /// 商品相关信息新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ProductEdit)]
        public Result<long> AddUpdate(ProductAddUpdateModel entity)
        {
            return ShopProductBusiness.GetInstance.AddUpdate(entity, this.ToUser());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Result<ProductOneDomain> GetProductOneDomain(long id)
        {
            return ShopProductBusiness.GetInstance.GetProductOneDomain(id);
        }

        /// <summary>
        /// 商品税率保存
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.ProductList)]
        public Result SaveTax(SaveProductTaxRequest request)
        {
            return ProductBusiness.GetInstance.SaveProductTax(request, CurrentCMSUser.Name, CurrentCMSUser.ID);
        }

        /// <summary>
        /// 判断自提配置是否已绑定商品
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public Result<bool> PickUpConfigIsBind(PickUpConfigIsBindRequest request)
        {
            var isBind = ProductPickUpConfigBussiness.GetInstance.IsBind(request.MallID, request.PickUpConfigID);
            return Result<bool>.Success(isBind);
        }

        /// <summary>
        /// 获取昂捷商品价格信息
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.ProductEdit)]
        public Result<GetRIMSProductInfoModel> RIMSProductInfo(GetRIMSProductInfoRequest req) {
            return ShopProductBusiness.GetInstance.GetRIMSProductInfo(req);
        }
    }
}