using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Asn1.Ocsp;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.CMS.Service.HostWeb.Core;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Enum;
using SkyWalking.NetworkProtocol.V3;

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
        [HttpPost]
        public async Task<Result<long>> AddUpdate(ProductAddUpdateModel entity)
        {
            var hasVires = CheckLoginUtil.CheckCurrentUserHasMallPermission(mallID: Convert.ToInt64(entity.Product?.MallID ?? 0));
            if (!hasVires)
            {
                return Result<long>.Error(CodeEnum.Error, "无权限");
            }
            return await ShopProductBusiness.GetInstance.AddUpdate(entity, this.ToUser(), CurrentCMSUser);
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
            return await ShopProductBusiness.GetInstance.CheckProduct(entity, CurrentCMSUser);
        }

        /// <summary>
        /// 获取商品信息
        /// [FromRoute] int? id, [FromQuery(Name = "id")] int? queryId,
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckUltraVires]
        [HttpPost]
        [HttpGet]
        [CheckPermissions]
        public Result<ProductOneDomain> GetProductOneDomain([FromRouteAndQuery] long id, long mallId)
        {
            return ShopProductBusiness.GetInstance.GetProductOneDomain(id, mallId);
        }

        /// <summary>
        /// 商品税率保存
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermissions(PermissionType.ProductList, PermissionType.TiktokProduct)]
        [CheckUltraVires]
        [HttpPost]
        public Result SaveTax(SaveProductTaxRequest request)
        {
            return ProductBusiness.GetInstance.SaveProductTax(request, CurrentCMSUser.Name, CurrentCMSUser.ID);
        }

        /// <summary>
        /// 判断自提配置是否已绑定商品
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUltraVires]
        [HttpPost]
        [CheckPermissions]
        public Result<bool> PickUpConfigIsBind(PickUpConfigIsBindRequest request)
        {
            var isBind = ProductPickUpConfigBussiness.GetInstance.IsBind(0, request.MallID, request.PickUpConfigID);
            return Result<bool>.Success(isBind);
        }

        /// <summary>
        /// 获取昂捷商品价格信息
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ProductEdit)]
        [CheckUltraVires]
        [HttpPost]
        public Result<GetRIMSProductInfoModel> RIMSProductInfo(GetRIMSProductInfoRequest req)
        {
            return ShopProductBusiness.GetInstance.GetRIMSProductInfo(req);
        }


        /// <summary>
        /// 获取商品信息
        /// [FromRoute] int? id, [FromQuery(Name = "id")] int? queryId,
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckUltraViresPCL]
        [HttpPost]
        [HttpGet]
        [CheckPermission(PermissionType.PCL_OperateTool)]
        public Result<ProductOneDomain> GetProductOneDomainForPCL([FromRouteAndQuery] long id, long mallId)
        {
            return ShopProductBusiness.GetInstance.GetProductOneDomain(id, mallId);
        }

        /// <summary>
        /// 商品相关信息新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_ProductList)]
        [HttpPost]
        [CheckUltraViresPCL]
        public async Task<Result<long>> AddUpdateForPCL(ProductAddUpdateModel entity)
        {
            return await ShopProductBusiness.GetInstance.AddUpdate(entity, this.ToUser(), CurrentCMSUser);
        }

        /// <summary>
        /// 商品相关信息新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.TiktokProduct)]
        [HttpPost]
        public async Task<Result<long>> AddUpdateForDY(ProductAddUpdateModel entity)
        {
            var hasVires = CheckLoginUtil.CheckCurrentUserHasMallPermission(mallID: Convert.ToInt64(entity.Product?.MallID ?? 0));
            if (!hasVires)
            {
                return Result<long>.Error(CodeEnum.Error, "无权限");
            }
            return await ShopProductBusiness.GetInstance.AddUpdate(entity, this.ToUser(), CurrentCMSUser);
        }

        /// <summary>
        /// 获取商品信息
        /// [FromRoute] int? id, [FromQuery(Name = "id")] int? queryId,
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckUltraVires]
        [HttpPost]
        [HttpGet]
        [CheckPermission(PermissionType.TiktokProduct)]
        public Result<ProductOneDomain> GetProductOneDomainForDY([FromRouteAndQuery] long id, long mallId)
        {
            return ShopProductBusiness.GetInstance.GetProductOneDomain(id, mallId);
        }


        /// <summary>
        /// 更新商品排序
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUltraVires]
        [HttpPost]
        [CheckPermissions(PermissionType.TiktokProduct, PermissionType.ProductList)]
        public Result UpdateProductRank(UpdateProductRankRequest request)
        {
            return ShopProductBusiness.GetInstance.UpdateProductRank(request, CurrentCMSUser);
        }

        #region 集团层

        /// <summary>
        /// 判断自提配置是否已绑定商品
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUltraViresGroup]
        [HttpPost]
        [CheckPermission(PermissionType.GroupProduct)]
        public Result<bool> PickUpConfigIsBindForGroup(PickUpConfigIsBindRequest request)
        {

            if (request.GroupID <= 0)
            {
                return Result<bool>.Error(CodeEnum.ParamError, "参数错误");
            }
            var isBind = ProductPickUpConfigBussiness.GetInstance.IsBind(request.GroupID, request.MallID, request.PickUpConfigID);
            return Result<bool>.Success(isBind);
        }

        /// <summary>
        /// 商品相关信息新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.GroupProduct)]
        public async Task<Result<long>> AddUpdateForGroup(ProductAddUpdateModel entity)
        {
            if (entity.Product == null || entity.Product.GroupID <= 0)
            {
                return Result<long>.Error(CodeEnum.ParamError, "参数错误");
            }
            var hasVires = CheckLoginUtil.CheckCurrentUserHasGroupPermission(groupID: entity.Product.GroupID);
            if (!hasVires)
            {
                return Result<long>.Error(CodeEnum.Error, "无权限");
            }
            entity.Product.ProductSource = ProductSource.GroupPublicProduct;
            return await ShopProductBusiness.GetInstance.AddUpdate(entity, this.ToUser(), CurrentCMSUser);
        }



        /// <summary>
        /// 获取商品信息
        /// [FromRoute] int? id, [FromQuery(Name = "id")] int? queryId,
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpGet]
        [CheckUltraViresGroup]
        [CheckPermission(PermissionType.GroupProduct)]
        public Result<ProductOneDomain> GetProductOneDomainForGroup([FromRouteAndQuery] long id, long groupId)
        {
            return ShopProductBusiness.GetInstance.GetProductOneDomain(id, 0, groupId);
        }

        #endregion
    }
}