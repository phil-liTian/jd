using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.BusinessModel;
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
    /// 商品分组
    /// </summary>
    public class CategoryBasicController : BaseApiController
    {
        #region 查询


        /// <summary>
        /// 根据类型ID查询属性
        /// </summary>
        /// <param name="productTypeID"></param>
        /// <returns></returns>
        //[HttpPost]
        //[HttpGet]
        //[CheckPermission(PermissionType.ProductList)]
        //public Result GetPropertyList(long productTypeID)
        //{
        //    return Business.ProductTypePropertyBasicBusiness.GetInstance.GetPropertyList(productTypeID);
        //}

        /// <summary>
        /// 根据属性ID查询属性值
        /// </summary>
        /// <param name="propertyID"></param>
        /// <param name="typeBasicID"></param>
        /// <returns></returns>
        //[HttpPost]
        //[HttpGet]
        //[CheckPermission(PermissionType.ProductList)]
        //public Result GetValueList(long propertyID, long typeBasicID)
        //{
        //    return Business.ProductTypePropertyValueBasicBusiness.GetInstance.GetValueList(propertyID, typeBasicID);
        //}

        #endregion


        /// <summary>
        /// 
        /// </summary>
        /// <param name="productTypeID"></param>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="productID"></param>
        /// <returns></returns>
        //[HttpPost]
        //[HttpGet]
        //[CheckPermission(PermissionType.ProductList)]
        //[CheckUltraVires]
        //[Obsolete]
        //public Result<PropertyBasicModel> GetBasePropertyValueByTypeBasicID(long productTypeID, long mallID, long shopID, long productID)
        //{
        //    return Business.ProductTypePropertyBasicBusiness.GetInstance.GetBasePropertyValueByTypeBasicID(productTypeID, mallID, shopID, productID);
        //}

    }
}
