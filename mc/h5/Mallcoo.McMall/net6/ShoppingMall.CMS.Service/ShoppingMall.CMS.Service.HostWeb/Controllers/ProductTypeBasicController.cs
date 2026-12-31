using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Entity;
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
    /// 商品品类
    /// </summary>
    public class ProductTypeBasicController : BaseApiController
    {
        ///// <summary>
        ///// 添加商品品类
        ///// </summary>
        ///// <param name="ids"></param>
        ///// <param name="mallId"></param>
        ///// <returns></returns>
        //[CheckPermission(PermissionType.ProductTypeEdit)]
        //[HttpGet]
        //public Result AddProductTypes(string ids, long mallId)
        //{
        //    var result = ProductTypeBasicBusiness.GetInstance.AddProductTypes(ids, mallId);
        //    return result;
        //}

        ///// <summary>
        ///// 根据id获取其子分类
        ///// </summary>
        ///// <param name="id"></param>
        ///// <returns></returns>
        //[HttpGet]
        //[HttpPost]
        //[CheckPermission(PermissionType.ProductTypeList)]
        //public Result GetSubs([FromRouteAndQuery] int id)
        //{
        //    var result = ProductTypeBasicBusiness.GetInstance.GetSubs(id);
        //    return result;
        //}

        ///// <summary>
        ///// 根据mallID获取产品类型
        ///// </summary>
        ///// <param name="mallId"></param>
        ///// <param name="productTypeId"></param>
        ///// <returns></returns>
        //[HttpGet]
        //[CheckPermission(PermissionType.ProductTypeList)]
        //public Result<List<ProductType>> ProductType(long mallId, long productTypeId)
        //{
        //    var result = ProductTypeBasicBusiness.GetInstance.ProductType(mallId, productTypeId);
        //    return result;
        //}

        ///// <summary>
        ///// 根据商场以及商品品类或淘宝类型查询
        ///// </summary>
        ///// <param name="mallID"></param>
        ///// <param name="productTypeID"></param>
        ///// <param name="positionTypeBasicID"></param>
        ///// <returns></returns>
        //[HttpGet]
        //[HttpPost]
        //[CheckPermission(PermissionType.ProductTypeList)]
        //public Result<ProductType> GetEntityByIDOrBaseID(long mallID, long? productTypeID, long? positionTypeBasicID)
        //{
        //    return ProductTypeBasicBusiness.GetInstance.GetEntityByIDOrBaseID(mallID, productTypeID, positionTypeBasicID);
        //}

        ///// <summary>
        /////  查询(如果productTypeId=0则查询两级数据)
        ///// </summary>
        ///// <param name="mallId"></param>
        ///// <param name="productTypeId"></param>
        ///// <returns></returns>
        //[HttpGet]
        //[CheckPermission(PermissionType.ProductTypeList)]
        //public Result<List<ProductType>> GetTwoStageProductType(long mallId, long productTypeId)
        //{
        //    var result = ProductTypeBasicBusiness.GetInstance.GetTwoStageProductType(mallId, productTypeId);
        //    return result;
        //}

        ///// <summary>
        ///// 获取产品类型的品牌
        ///// </summary>
        ///// <param name="productTypeID"></param>
        ///// <returns></returns>
        //[HttpGet]
        //[CheckPermission(PermissionType.ProductTypeList)]
        //public Result<List<Brand>> GetBandList(long productTypeID)
        //{
        //    var result = BrandBusiness.GetInstance.GetBandList(productTypeID);
        //    return result;
        //}

        ///// <summary>
        ///// 删除商品品类
        ///// </summary>
        ///// <param name="mallId"></param>
        ///// <param name="productTypeId"></param>
        ///// <returns></returns>
        //[CheckPermission(PermissionType.ProductTypeDelete)]
        //[HttpGet]
        //public Result DeleteProductType(long mallId, long productTypeId)
        //{
        //    var result = ProductTypeBasicBusiness.GetInstance.DeleteProductType(mallId, productTypeId);
        //    return result;
        //}

    }
}
