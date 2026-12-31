using Mc.Mall.Enum;
using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Asn1.Ocsp;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.CMS.Service.HostWeb.Core;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 商品
    /// </summary>
    public class ProductController : BaseApiController
    {
        #region 商品

        #region 查询
        /// <summary>
        /// 查询实体
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckUltraVires]
        [HttpPost]
        [HttpGet]
        [CheckPermissions(PermissionType.MallProductList, PermissionType.ProductList)]
        public Result<Product> GetEntity([FromRouteAndQuery] long id, long mallId)
        {
            return ProductBusiness.GetInstance.GetEntity(id, mallId);
        }

        /// <summary>
        /// 根据条件查询商品List
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="keyword"></param>
        /// <param name="pt"></param>
        /// <param name="ifPagging"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [CheckUltraVires]
        [HttpPost]
        [HttpGet]
        [CheckPermissions(PermissionType.MallProductList, PermissionType.ProductList, PermissionType.PCL_ProductList)]
        public Result GetList(long mallID, long shopID, string keyword, ShoppingMall.Enum.PhotoType pt = ShoppingMall.Enum.PhotoType.ProductPhoto, bool ifPagging = true, int pageIndex = 1, int pageSize = 10)
        {
            return ProductBusiness.GetInstance.GetProductList(mallID, shopID, keyword, pt, pageIndex, pageSize);
        }

        /// <summary>
        /// 通过条件查询商品信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="onSaleStatus"></param>
        /// <param name="needBooking"></param>
        /// <param name="status"></param>
        /// <param name="name"></param>
        /// <param name="code"></param>
        /// <param name="ifPaging"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [CheckUltraVires]
        [HttpPost]
        [HttpGet]
        [CheckPermissions(PermissionType.MallProductList, PermissionType.ProductList, PermissionType.PCL_ProductList)]
        public Result<List<Product>> GetProductList(long? mallID, long? shopID, OnSaleStatus? onSaleStatus, bool? needBooking = null, Status? status = null, string name = "", string code = "", bool ifPaging = true, int pageIndex = 1, int pageSize = 10)
        {
            return ProductBusiness.GetInstance.GetProductList(mallID, shopID, onSaleStatus, needBooking, status, name, code, ifPaging, pageIndex, pageSize);
        }


        #endregion

        #region 新增、修改

        ///// <summary>
        ///// 商品新增
        ///// </summary>
        ///// <param name="entity"></param>
        ///// <returns></returns>
        //[CheckPermission(PermissionType.ProductEdit)]
        //[Obsolete]
        //[HttpPost]
        //public Result AddEntity(Product entity)
        //{
        //    return ProductBusiness.GetInstance.AddEntity(entity);
        //}

        ///// <summary>
        ///// 商品修改
        ///// </summary>
        ///// <param name="entity"></param>
        ///// <returns></returns>
        //[Obsolete]
        //[CheckPermission(PermissionType.ProductEdit)]
        //[HttpPost]
        //public Result<Product> UpdateEntity(Product entity)
        //{
        //    return ProductBusiness.GetInstance.UpdateEntity(entity);
        //}

        /// <summary>
        /// 商品上下架状态修改
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ProductPublish)]
        [CheckUltraVires]
        [HttpPost]
        public async Task<Result<Product>> UpdateOnSaleStatus(Product entity)
        {
            return await ProductBusiness.GetInstance.UpdateOnSaleStatus(entity, CurrentCMSUser);
        }

        #endregion

        #endregion

        #region 商品属性
        ///// <summary>
        ///// 商品属性新增
        ///// </summary>
        ///// <param name="entityList"></param>
        ///// <returns></returns>
        //[Obsolete]
        //[HttpPost]
        //[CheckPermissions(PermissionType.MallProductList, PermissionType.ProductList, PermissionType.PCL_ProductList)]
        //public Result<List<ProductProperty>> AddPropertyEntity(List<ProductProperty> entityList)
        //{
        //    return ProductPropertyBusiness.GetInstance.AddEntity(entityList);
        //}

        #endregion

        #region 商品属性值
        ///// <summary>
        ///// 商品属性值新增
        ///// </summary>
        ///// <param name="entityList"></param>
        ///// <returns></returns>
        //[Obsolete]
        //[HttpPost]
        //[CheckPermissions(PermissionType.MallProductList, PermissionType.ProductList, PermissionType.PCL_ProductList)]
        //public Result AddPropertyValueEntity(List<ProductPropertyValue> entityList)
        //{
        //    return ProductPropertyValueBusiness.GetInstance.AddEntity(entityList);
        //}
        ///// <summary>
        ///// 商品属性值修改
        ///// </summary>
        ///// <param name="entityList"></param>
        ///// <returns></returns>
        //[Obsolete]
        //[HttpPost]
        //[CheckPermissions(PermissionType.MallProductList, PermissionType.ProductList, PermissionType.PCL_ProductList)]
        //public Result<List<ProductPropertyValue>> UpdatePropertyValueEntity(List<ProductPropertyValue> entityList)
        //{
        //    return ProductPropertyValueBusiness.GetInstance.UpdateEntity(entityList);
        //}
        /// <summary>
        /// 根据商品ID查询商品属性值
        /// </summary>
        /// <param name="productID">商品ID</param>
        /// <returns></returns>
        //[Obsolete]
        //[HttpPost]
        //[HttpGet]
        //[CheckPermissions(PermissionType.MallProductList, PermissionType.ProductList, PermissionType.PCL_ProductList)]
        //public Result<List<ProductPropertyValue>> GetValueList(long productID)
        //{
        //    return ProductPropertyValueBusiness.GetInstance.GetValueList(productID);
        //}

        #endregion

        #region 商品规格
        ///// <summary>
        ///// 商品规格新增
        ///// </summary>
        ///// <param name="entityList"></param>
        ///// <returns></returns>
        //[Obsolete]
        //[HttpPost]
        //[CheckPermissions(PermissionType.MallProductList, PermissionType.ProductList, PermissionType.PCL_ProductList)]
        //public Result<List<ProductSpec>> AddSpecEntity(List<ProductSpec> entityList)
        //{
        //    return ProductSpecBusiness.GetInstance.AddEntity(entityList);
        //}

        /// <summary>
        /// 商品规格修改
        /// </summary>
        /// <param name="entityList"></param>
        /// <param name="entityList1"></param>
        /// <returns></returns>
        //[Obsolete]
        //[HttpPost]
        //[HttpGet]
        //[CheckPermissions(PermissionType.MallProductList, PermissionType.ProductList, PermissionType.PCL_ProductList)]
        //public Result<List<ProductSpec>> UpdateSpecEntity(List<ProductSpec> entityList)
        //{
        //    List<ProductSpec> entityList1 = null;
        //    return ProductSpecBusiness.GetInstance.UpdateEntity(entityList, out entityList1);
        //}
        #endregion

        #region 商品规格计费方式
        ///// <summary>
        ///// 商品规格计费方式新增
        ///// </summary>
        ///// <param name="entity"></param>
        ///// <returns></returns>
        //[Obsolete]
        //[HttpPost]
        //[CheckPermissions(PermissionType.MallProductList, PermissionType.ProductList, PermissionType.PCL_ProductList)]
        //public Result AddSpecExpEntity(List<ProductSpecExpenses> entity)
        //{
        //    return ProductSpecExpensesBusiness.GetInstance.AddEntity(entity);
        //}

        ///// <summary>
        ///// 商品规格计费方式修改
        ///// </summary>
        ///// <param name="entity"></param>
        ///// <param name="oldentityList"></param>
        ///// <returns></returns>
        //[Obsolete]
        //[HttpPost]
        //[CheckPermissions(PermissionType.MallProductList, PermissionType.ProductList, PermissionType.PCL_ProductList)]
        //public List<ProductSpecExpenses> UpdateSpecExpEntity(List<ProductSpecExpenses> entity)
        //{
        //    List<ProductSpecExpenses> oldEntityList = null;
        //    return ProductSpecExpensesBusiness.GetInstance.UpdateEntity(entity, out oldEntityList);
        //}
        #endregion

        #region 图片新增

        ///// <summary>
        ///// 图片新增、修改
        ///// </summary>
        ///// <param name="entityList"></param>
        ///// <returns></returns>
        //[Obsolete]
        //[HttpPost]
        //[CheckPermissions(PermissionType.MallProductList, PermissionType.ProductList, PermissionType.PCL_ProductList)]
        //public Result PhotoAddEndity(List<Photo> entityList)
        //{
        //    return ProductBusiness.GetInstance.PhotoAdd(entityList);
        //}

        ///// <summary>
        ///// 查询
        ///// </summary>
        ///// <param name="ids"></param>
        ///// <param name="isDefault"></param>
        ///// <param name="pt"></param>
        ///// <returns></returns>
        //[Obsolete]
        //[HttpPost]
        //[HttpGet]
        //[CheckPermissions(PermissionType.MallProductList, PermissionType.ProductList, PermissionType.PCL_ProductList)]
        //public Result GetPhotoList(string ids, bool isDefault = true, ShoppingMall.Enum.PhotoType? pt = ShoppingMall.Enum.PhotoType.ProductPhoto)
        //{
        //    return ProductBusiness.GetInstance.GetPhotoList(ids, isDefault, pt);
        //}

        ///// <summary>
        ///// 根据商品ID查询图片
        ///// </summary>
        ///// <param name="productID"></param>
        ///// <returns></returns>

        //[Obsolete]
        //[HttpPost]
        //[HttpGet]
        //[CheckPermissions(PermissionType.MallProductList, PermissionType.ProductList, PermissionType.PCL_ProductList)]
        //public Result<List<Photo>> GetPhototListByProductID(long productID)
        //{
        //    return ProductBusiness.GetInstance.GetPhotoByProductID(productID);
        //}

        #endregion

        #region 商品介绍说明

        ///// <summary>
        ///// 商品介绍说明新增
        ///// </summary>
        ///// <param name="entity"></param>
        ///// <returns></returns>
        //[Obsolete]
        //[HttpPost]
        //[CheckPermissions(PermissionType.MallProductList, PermissionType.ProductList, PermissionType.PCL_ProductList)]
        //public Result ProductDescAdd(ProductDesc entity)
        //{
        //    return ProductBusiness.GetInstance.PhotoDescAdd(entity);
        //}
        ///// <summary>
        ///// 图片介绍修改
        ///// </summary>
        ///// <param name="entity"></param>
        ///// <param name="productID"></param>
        ///// <returns></returns>
        //[Obsolete]
        //[HttpPost]
        //[HttpGet]
        //[CheckPermissions(PermissionType.MallProductList, PermissionType.ProductList, PermissionType.PCL_ProductList)]
        //public Result ProductDescUpdate(ProductDesc entity, long productID)
        //{
        //    return ProductBusiness.GetInstance.PhotoDescUpdate(entity);
        //}
        /// <summary>
        /// 根据商品ID查询简介
        /// </summary>
        /// <param name="productID"></param>
        /// <returns></returns>
        //[Obsolete]
        //[HttpPost]
        //[HttpGet]
        //[CheckPermissions(PermissionType.MallProductList, PermissionType.ProductList, PermissionType.PCL_ProductList)]
        //public Result<ProductDesc> GetDesc(long productID)
        //{
        //    return ProductBusiness.GetInstance.GetDesc(productID);
        //}

        #endregion

        #region 商品相关整体查询根据商品ID与商场
        /// <summary>
        /// 商品相关整体查询根据商品
        /// </summary>
        /// <param name="shopid"></param>
        /// <param name="productid"></param>
        /// <returns></returns>
        //[Obsolete]
        //[HttpPost]
        //[HttpGet]
        //[CheckPermissions(PermissionType.MallProductList, PermissionType.ProductList, PermissionType.PCL_ProductList)]
        //public Result GetProductInterfix(long shopid, long productid)
        //{
        //    var result = new Result<ShopProductModel>();

        //    try
        //    {
        //        ShopProductModel model = new ShopProductModel();
        //        model = ProductSpecBusiness.GetInstance.GetProductInterfix(shopid, productid);
        //        model.ProductEntity = ProductBusiness.GetInstance.GetEntity(productid, model.ProductEntity.MallID).Data;
        //        model.ValueList = ProductPropertyValueBusiness.GetInstance.GetValueList(productid).Data;
        //        model.Photo = ProductBusiness.GetInstance.GetPhotoByProductID(productid).Data;
        //        model.Desc = ProductBusiness.GetInstance.GetDesc(productid).Data;
        //        result.Data = model;
        //    }
        //    catch (Exception ex)
        //    {
        //        result.Code = CodeEnum.Error;
        //        result.Exception = ex;
        //    }

        //    return result;

        //}

        /// <summary>
        /// 商品修改
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        //[CheckPermission(PermissionType.ProductEdit)]
        //[Obsolete]
        //[HttpPost]
        //public Result ShopProductUpdate(ShopProductModel entity)
        //{
        //    var result = new Result<bool>();
        //    try
        //    {
        //        if (entity.ProductEntity.ID > 0)
        //        {
        //            ProductHistory history = new ProductHistory();
        //            history.Creator = entity.ProductEntity.Updator;
        //            history.CreatorID = entity.ProductEntity.UpdatorID;
        //            var productResult = ProductBusiness.GetInstance.UpdateEntity(entity.ProductEntity);//商品信息

        //            CategoryMapEndity(entity.ProductCategoryMapEntity);//对应关系

        //            history.OldProduct = productResult.Code == CodeEnum.Success ? productResult.Data : new Product();
        //            history.NewProduct = entity.ProductEntity;
        //            // UpdatePropertyEntity(entity.PropertyList);//商品属性
        //            var currentBaseProperList = new List<ProductProperty>();
        //            var propertyList = ProductPropertyBusiness.GetInstance.UpdateEntity(entity.PropertyList, out currentBaseProperList);
        //            history.OldProductProperty = propertyList.Data;
        //            history.NewProductProperty = entity.PropertyList;

        //            foreach (var value in entity.ValueList)
        //            {
        //                if (value.ProductPropertyID == 0)
        //                {
        //                    value.ProductPropertyID = currentBaseProperList.First(r => r.ProductTypePropertyID == value.ProductTypePropertyID).ID;
        //                }
        //            }

        //            var propertyValueList = ProductPropertyValueBusiness.GetInstance.UpdateEntity1(entity.ValueList, entity.ProductEntity);//商品属性值
        //            history.OldProductPropertyValue = propertyValueList.Data;
        //            history.NewProductPropertyValue = entity.ValueList;

        //            var valueResult = ProductPropertyValueBusiness.GetInstance.GetValueList(entity.ProductEntity.ID);//product_property_value
        //            if (valueResult.Code == CodeEnum.Success)
        //            {
        //                var isHasSale = true;
        //                var valuelist = valueResult.Data;
        //                if (valuelist.Count > 0)
        //                {
        //                    List<ProductSpec> productSpecList = new List<ProductSpec>();
        //                    foreach (var item in entity.Spec)
        //                    {
        //                        if (item.IsDefault == true)
        //                        {
        //                            isHasSale = false;
        //                        }
        //                        else
        //                        {
        //                            #region 获取属性

        //                            string propertyIds = "";
        //                            var valueids = item.BasePropertyIds.Split(','); //属性值数组
        //                            for (int i = 0; i < valueids.Length; i++)
        //                            {
        //                                long id = Convert.ToInt64(valueids[i]);
        //                                var model = valuelist.Find(x => x.ProductTypePropertyID == id);
        //                                if (model != null)
        //                                {
        //                                    if (string.IsNullOrEmpty(propertyIds))
        //                                        propertyIds = model.ProductPropertyID.ToString();
        //                                    else
        //                                        propertyIds += "," + model.ProductPropertyID.ToString();
        //                                }
        //                            }

        //                            #endregion

        //                            #region 获取属性值

        //                            string propertyvalueIds = "";
        //                            var valueids1 = item.BasePropertyValueIds.Split(','); //属性值数组
        //                            for (int i = 0; i < valueids1.Length; i++)
        //                            {
        //                                long id = Convert.ToInt64(valueids1[i]);
        //                                if (id != 0)
        //                                {
        //                                    var model = valuelist.Find(x => x.ProductTypePropertyValueID == id);
        //                                    if (model != null)
        //                                    {
        //                                        if (string.IsNullOrEmpty(propertyvalueIds))
        //                                            propertyvalueIds = model.ID.ToString();
        //                                        else
        //                                            propertyvalueIds += "," + model.ID.ToString();
        //                                    }
        //                                }
        //                                else
        //                                {
        //                                    id = Convert.ToInt64(valueids[i]);
        //                                    var name = item.PropertyValueNames.Split(',')[i];
        //                                    var model = valuelist.Find(x => x.ProductTypePropertyID == id && x.Name == name);
        //                                    if (model != null)
        //                                    {
        //                                        if (string.IsNullOrEmpty(propertyvalueIds))
        //                                            propertyvalueIds = model.ID.ToString();
        //                                        else
        //                                            propertyvalueIds += "," + model.ID.ToString();
        //                                    }
        //                                }
        //                            }
        //                            #endregion

        //                            item.PropertyIds = propertyIds;
        //                            item.PropertyValueIds = propertyvalueIds;
        //                            productSpecList.Add(item);
        //                        }
        //                    }
        //                    if (isHasSale == true)
        //                    {
        //                        var outSpeList = new List<ProductSpec>();
        //                        var speResult = ProductSpecBusiness.GetInstance.UpdateEntity(productSpecList, out outSpeList);//规格
        //                        history.OldProductSpecList = outSpeList;
        //                        if (speResult.Code == CodeEnum.Success)
        //                        {
        //                            List<ProductSpecExpenses> expensList = new List<ProductSpecExpenses>();
        //                            var speList = speResult.Data;
        //                            history.NewProductSpecList = speList;
        //                            foreach (var item in speList)
        //                            {
        //                                ProductSpecExpenses proEntity = new ProductSpecExpenses();
        //                                proEntity.Creator = item.Creator;
        //                                proEntity.CreatorID = item.CreatorID;
        //                                proEntity.ExpensesType = ExpensesType.Cash;
        //                                proEntity.Price = entity.SpecAndExpenses.Find(x => x.BasePropertyValueIds == item.BasePropertyValueIds).SkuPrice;
        //                                proEntity.ProductID = item.ProductID;
        //                                proEntity.ProductSpecID = item.ID;
        //                                proEntity.Updator = item.Updator;
        //                                proEntity.UpdatorID = item.UpdatorID;
        //                                expensList.Add(proEntity);
        //                            }
        //                            var oldSpeExpenList = new List<ProductSpecExpenses>();
        //                            var explist = ProductSpecExpensesBusiness.GetInstance.UpdateEntity(expensList, out oldSpeExpenList);//计费方式
        //                            history.OldProductSpecExpensesList = oldSpeExpenList;
        //                            history.NewProductSpecExpensesList = explist;
        //                        }
        //                    }
        //                }
        //                #region 判断是否是没有销售属性

        //                var isHaveSale = true;
        //                foreach (var item in entity.Spec)
        //                {
        //                    if (item.IsDefault == true && item.PropertyValueIds.Equals("-1"))
        //                    {
        //                        isHaveSale = false;
        //                    }
        //                }
        //                if (isHaveSale == false)
        //                {
        //                    #region 属性值没有时直接插入规格信息

        //                    var outSpeList = new List<ProductSpec>();
        //                    //根据商品查询规格ID
        //                    List<ProductSpec> productSpecList = new List<ProductSpec>();
        //                    var productSpecMode = entity.Spec.FirstOrDefault<ProductSpec>();
        //                    var list = ProductSpecBusiness.GetInstance.GetSpecByMallIDAProductID(entity.ProductEntity.ShopID, entity.ProductEntity.ID);
        //                    if (list.Count > 0)
        //                    {
        //                        productSpecMode.ID = list.FirstOrDefault<ProductSpec>().ID;
        //                    }
        //                    productSpecList.Add(productSpecMode);

        //                    var speResult = ProductSpecBusiness.GetInstance.UpdateEntity(productSpecList, out outSpeList);//规格
        //                    history.OldProductSpecList = outSpeList;

        //                    if (speResult.Code == CodeEnum.Success)
        //                    {
        //                        var specExp = new List<ProductSpecExpenses>();
        //                        var speList = speResult.Data;
        //                        var SpecAndExpensesJson = entity.SpecAndExpenses;
        //                        foreach (var item in speList)
        //                        {
        //                            ProductSpecExpenses speentity = new ProductSpecExpenses();
        //                            speentity.Creator = item.Creator;
        //                            speentity.CreatorID = item.CreatorID;
        //                            speentity.ExpensesType = ExpensesType.Cash;
        //                            speentity.Price = entity.ProductEntity.Price;
        //                            speentity.ProductID = item.ProductID;
        //                            speentity.ProductSpecID = item.ID;
        //                            speentity.Updator = item.Updator;
        //                            speentity.UpdatorID = item.UpdatorID;
        //                            speentity.UpdateTime = DateTime.Now;
        //                            specExp.Add(speentity);
        //                        }

        //                        var oldSpeExpenList = new List<ProductSpecExpenses>();
        //                        var explist = ProductSpecExpensesBusiness.GetInstance.UpdateEntity(specExp, out oldSpeExpenList);//计费方式
        //                        history.OldProductSpecExpensesList = oldSpeExpenList;
        //                        history.NewProductSpecExpensesList = explist;
        //                    }

        //                    #endregion
        //                }

        //                #endregion
        //            }
        //            ProductBusiness.GetInstance.PhotoAdd(entity.Photo);
        //            ProductBusiness.GetInstance.PhotoDescUpdate(entity.Desc);
        //            //商品变更记录
        //            ProductBusiness.GetInstance.ProductHistoryAdd(history);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        result.Code = CodeEnum.Error;
        //        result.Exception = ex;
        //    }
        //    return result;
        //}

        /// <summary>
        /// 商品相关信息新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        //[CheckPermission(PermissionType.ProductEdit)]
        //[Obsolete]
        //[HttpPost]
        //public Result ShopProductAdd(ShopProductModel entity)
        //{
        //    var result = new Result<bool>();
        //    try
        //    {
        //        List<ProductPropertyValue> valuList = new List<ProductPropertyValue>();
        //        ProductBusiness.GetInstance.UpdateEntity(entity.ProductEntity);//商品
        //        CategoryMapEndity(entity.ProductCategoryMapEntity);//对应关系
        //        var propertyresult = ProductPropertyBusiness.GetInstance.AddEntity(entity.PropertyList);
        //        if (propertyresult.Code == CodeEnum.Success)
        //        {
        //            foreach (var item in entity.ValueList)
        //            {
        //                var valueEntity = propertyresult.Data.Find(x => x.ProductTypePropertyID == item.ProductTypePropertyID);
        //                if (valueEntity != null)
        //                {
        //                    item.ProductPropertyID = valueEntity.ID;
        //                    valuList.Add(item);
        //                }
        //            }

        //            ProductPropertyValueBusiness.GetInstance.AddEntity(valuList);
        //        }
        //        ProductBusiness.GetInstance.PhotoAdd(entity.Photo);
        //        ProductBusiness.GetInstance.PhotoDescAdd(entity.Desc);
        //        if (valuList.Count > 0)
        //        {
        //            var isHasSale = true;
        //            List<ProductSpec> productSpecList = new List<ProductSpec>();
        //            foreach (var item in entity.Spec)
        //            {
        //                if (item.IsDefault == true && item.PropertyIds.Equals("-1"))
        //                {
        //                    isHasSale = false;
        //                }
        //                else
        //                {
        //                    #region 获取属性

        //                    string propertyIds = "";
        //                    var valueids = item.BasePropertyIds.Split(','); //属性值数组
        //                    for (int i = 0; i < valueids.Length; i++)
        //                    {
        //                        long id = Convert.ToInt64(valueids[i]);
        //                        var model = valuList.Find(x => x.ProductTypePropertyID == id);
        //                        if (model != null)
        //                        {
        //                            if (string.IsNullOrEmpty(propertyIds))
        //                                propertyIds = model.ProductPropertyID.ToString();
        //                            else
        //                                propertyIds += "," + model.ProductPropertyID.ToString();
        //                        }
        //                    }

        //                    #endregion

        //                    #region 获取属性值

        //                    string propertyvalueIds = "";
        //                    var valueids1 = item.BasePropertyValueIds.Split(','); //属性值数组
        //                    for (int i = 0; i < valueids1.Length; i++)
        //                    {
        //                        long id = Convert.ToInt64(valueids1[i]);
        //                        if (id != 0)
        //                        {
        //                            var model = valuList.Find(x => x.ProductTypePropertyValueID == id);
        //                            if (model != null)
        //                            {
        //                                if (string.IsNullOrEmpty(propertyvalueIds))
        //                                    propertyvalueIds = model.ID.ToString();
        //                                else
        //                                    propertyvalueIds += "," + model.ID.ToString();
        //                            }
        //                        }
        //                        else
        //                        {
        //                            id = Convert.ToInt64(valueids[i]);
        //                            var name = item.PropertyValueNames.Split(',')[i];
        //                            var model = valuList.Find(x => x.ProductTypePropertyID == id && x.Name == name);
        //                            if (model != null)
        //                            {
        //                                if (string.IsNullOrEmpty(propertyvalueIds))
        //                                    propertyvalueIds = model.ID.ToString();
        //                                else
        //                                    propertyvalueIds += "," + model.ID.ToString();
        //                            }
        //                        }
        //                    }
        //                    #endregion
        //                    item.PropertyIds = propertyIds;
        //                    item.PropertyValueIds = propertyvalueIds;
        //                    productSpecList.Add(item);
        //                }
        //            }
        //            if (isHasSale == true)
        //            {
        //                var speresult = ProductSpecBusiness.GetInstance.AddEntity(productSpecList);

        //                if (speresult.Code == CodeEnum.Success)
        //                {
        //                    var specExp = new List<ProductSpecExpenses>();
        //                    var speList = speresult.Data;
        //                    var SpecAndExpensesJson = entity.SpecAndExpenses;
        //                    foreach (var item in speList)
        //                    {
        //                        ProductSpecExpenses speentity = new ProductSpecExpenses();
        //                        speentity.Creator = item.Creator;
        //                        speentity.CreatorID = item.CreatorID;
        //                        speentity.ExpensesType = ExpensesType.Cash;
        //                        speentity.Price = entity.SpecAndExpenses.Find(x => x.BasePropertyValueIds == item.BasePropertyValueIds).SkuPrice; ;
        //                        speentity.ProductID = item.ProductID;
        //                        speentity.ProductSpecID = item.ID;
        //                        speentity.Updator = item.Updator;
        //                        speentity.UpdatorID = item.UpdatorID;
        //                        specExp.Add(speentity);
        //                    }
        //                    ProductSpecExpensesBusiness.GetInstance.AddEntity(specExp);
        //                }
        //            }
        //        }

        //        #region 判断是否是没有销售属性

        //        var isHaveSale = true;
        //        foreach (var item in entity.Spec)
        //        {
        //            if (item.IsDefault == true && item.PropertyValueIds.Equals("-1"))
        //            {
        //                isHaveSale = false;
        //            }
        //        }
        //        if (isHaveSale == false)
        //        {
        //            #region 属性值没有时直接插入规格信息

        //            var speresult = ProductSpecBusiness.GetInstance.AddEntity(entity.Spec);

        //            if (speresult.Code == CodeEnum.Success)
        //            {
        //                var specExp = new List<ProductSpecExpenses>();
        //                var speList = speresult.Data;
        //                foreach (var item in speList)
        //                {
        //                    ProductSpecExpenses specExpModel = new ProductSpecExpenses();
        //                    specExpModel.CreateTime = DateTime.Now;
        //                    specExpModel.Creator = entity.ProductEntity.Creator;
        //                    specExpModel.CreatorID = entity.ProductEntity.CreatorID;
        //                    specExpModel.ExpensesType = ExpensesType.Cash;
        //                    specExpModel.Price = entity.ProductEntity.Price;
        //                    specExpModel.ProductID = entity.ProductEntity.ID;
        //                    specExpModel.ProductSpecID = item.ID;
        //                    specExpModel.Updator = item.Updator;
        //                    specExpModel.UpdatorID = item.UpdatorID;
        //                    specExp.Add(specExpModel);
        //                }
        //                ProductSpecExpensesBusiness.GetInstance.AddEntity(specExp);
        //            }
        //            #endregion
        //        }

        //        #endregion

        //    }
        //    catch (Exception ex)
        //    {
        //        result.Code = CodeEnum.Error;
        //        result.Exception = ex;
        //    }
        //    return result;
        //}

        #endregion

        #region 批量上下架，批量申请上架

        /// <summary>
        /// 商品上下架状态修改 - 批量
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ProductPublish)]
        [CheckUltraVires]
        [HttpPost]
        public async Task<Result> UpdateOnSaleStatusBatch(UpdateOnSaleStatusBatchRequest request)
        {
            return await ProductBusiness.GetInstance.UpdateOnSaleStatusBatch(request, CurrentCMSUser);
        }

        #endregion

        #region 申请上架

        /// <summary>
        /// 申请上架
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ProductPublish)]
        [CheckUltraVires]
        [HttpPost]
        [HttpGet]
        public async Task<Result> ApplyOnSale([FromRouteAndQuery] long id, long mallId)
        {
            return await ProductBusiness.GetInstance.ApplyOnSale(id, mallId, this.CurrentCMSUser);
        }

        #endregion

        #region 商品查询

        /// <summary>
        /// 商品查询
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [CheckPermissions]
        [CheckUltraVires]
        [HttpPost]
        public Result ChosenSearch(ProductChosenSearch search)
        {
            return ProductBusiness.GetInstance.GetProductList(search.MallID, search.ShopID, search.Keyword, search.PhotoType, search.PageIndex, search.PageSize, search.ChannnelId, channelType: search.ChannelType);
        }

        /// <summary>
        /// 获取商品信息及规格、价格
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ProductList)]
        [HttpPost]
        [CheckUltraVires]
        public Result GetProductAndSpecList(GetProductAndSpecRequest request)
        {
            return ProductBusiness.GetInstance.GetProductAndSpecList(request.MallID, request.ShopID, request.ProductIDs, request.Keyword, request.PageIndex, request.PageSize, IsFilterBannedShop: request.IsFilterBannedShop);
        }
        #endregion

        #region 根据商品ID查询商品基本信息
        /// <summary>
        /// 根据商品ID查询商品基本信息
        /// </summary>
        /// <param name="productID">商品ID</param>
        /// <param name="mallId">商场Id</param>
        /// <returns></returns>
        [CheckUltraVires]
        [HttpPost]
        [HttpGet]
        [CheckPermissions(PermissionType.MallProductList, PermissionType.ProductList, PermissionType.PCL_ProductList)]
        public Result<ProductInfoByIDDomain> GetInfoByID(long productID, long mallId)
        {
            return ProductBusiness.GetInstance.GetInfoByID(productID, mallId);
        }
        #endregion

        #region 获取指定商品的价格体系
        /// <summary>
        /// 获取指定商品的价格体系
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="productID">公共商品ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ProductList)]
        [CheckUltraVires]
        [HttpPost]
        [HttpGet]
        public Result<List<GetPubSpecInfoByProductIDModel>> GetPubSpecInfoByProductID(long mallID, long productID)
        {
            return ProductPriceBusiness.GetInstance.GetPubSpecInfoByProductID(mallID, productID);
        }
        #endregion

        #region 调整某个商场下对应公共商品配置的价格体系
        /// <summary>
        /// 调整某个商场下对应公共商品配置的价格体系
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ProductEdit)]
        [CheckUltraVires]
        [HttpPost]
        public Result AdjustPrice(AdjustPriceRequest request)
        {


            request.SourceForm = AdjustSourceForm.mall;
            return ProductPriceBusiness.GetInstance.AdjustPrice(request, CurrentCMSUser);
        }
        #endregion

        #region 调整某个商户下对应的商品的价格

        /// <summary>
        /// 调整某个商户下对应的商品的价格
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ProductEdit)]
        [CheckUltraVires]
        [HttpPost]
        public Result AdjustPriceForShop(AdjustPriceRequest request)
        {

            request.SourceForm = AdjustSourceForm.shop;
            return ProductPriceBusiness.GetInstance.AdjustPrice(request, CurrentCMSUser);
        }
        #endregion


        #region 批量修改公共商品价格
        /// <summary>
        /// 批量修改公共商品价格
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ProductEdit)]
        [CheckUltraVires]
        [HttpPost]
        public Result BatchChangePrice(BatchChangePriceRequest request)
        {

            return ProductPriceBusiness.GetInstance.BatchChangePrice(request, CurrentCMSUser);
        }
        #endregion

        #region 商品 与 商品分类 对应关系

        #region 商品对应关系新增或修改
        /// <summary>
        /// 商品对应关系新增或修改
        /// </summary>
        /// <param name="entity"></param>
        [Obsolete]
        [HttpPost]
        [CheckPermissions(PermissionType.MallProductList, PermissionType.ProductList, PermissionType.PCL_ProductList)]
        public void CategoryMapEndity(ProductCategoryMap entity)
        {
            ProductBusiness.GetInstance.CategoryMapAddEntity(entity);
        }
        #endregion

        #region 根据指定商品ID集合获取其对应的商品分类对应关系
        /// <summary>
        /// 根据指定商品ID集合获取其对应的商品分类对应关系
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUltraVires]
        [CheckPermissions(PermissionType.MallProductList, PermissionType.ProductList, PermissionType.PCL_ProductList,PermissionType.TiktokProduct)]
        public Result<List<ProductCategoryMap>> GetCategoryMapListByProductIDs(GetCategoryMapListByProductIDsRequest request)
        {
            return ProductBusiness.GetInstance.GetCategoryMapListByProductIDs(request);
        }
        #endregion

        #region 公共商品 在 此商场 的 展示/隐藏 操作
        /// <summary>
        /// 公共商品 在 此商场 的 展示/隐藏 操作
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUltraVires]
        [CheckPermissions]
        public Result ProductDisplay(ProductDisplayRequest request)
        {
            return ProductBusiness.GetInstance.ProductDisplay(request);
        }
        #endregion

        #endregion

        #region 商品的会员权限

        /// <summary>
        /// 获取商场下该商品的会员权限配置
        /// </summary>
        /// <param name="productID"></param>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckUltraVires]
        [HttpPost]
        [HttpGet]
        [CheckPermissions]
        public Result<ProductAuth> GetVipRights(long productID, long mallID)
        {
            return ProductAuthBusiness.GetInstance.GetVipRights(productID, mallID);
        }

        /// <summary>
        /// 更新商品的会员权限
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermissions]
        [CheckUltraVires]
        [HttpPost]
        public Result UpdateVipRights(UpdateVipRightsRequest request)
        {
            return ProductAuthBusiness.GetInstance.UpdateVipRights(request, CurrentCMSUser);
        }

        #endregion


        #region 对接第三方商品

        /// <summary>
        /// 批量第三方渠道商品价格
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_ProductEdit)]
        [HttpPost]
        public Result BatchChange3TPPrice(BatchChange3TPPriceRequest request)
        {
            return ProductPriceBusiness.GetInstance.BatchChange3TPPrice(request, CurrentCMSUser);
        }


        /// <summary>
        /// 获取PCL层按渠道上浮调价第三方商品的比例
        /// </summary>
        /// <param name="channelID"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.PCL_ProductEdit)]
        public Result GetChannelScale(long channelID)
        {
            return ProductPriceBusiness.GetInstance.GetChannelScale(channelID);
        }
        #endregion

        #region 修改商品库存
        /// <summary>
        /// 修改商品库存
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallId"></param>
        /// <param name="storeCount">正数表示新增库存 负数表示减少库存</param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ProductEdit)]
        [CheckUltraVires]
        [HttpPost]
        [HttpGet]
        public Result UpdateStoreCount([FromRouteAndQuery] long id, int storeCount, long mallId)
        {
            return ProductSpecBusiness.GetInstance.UpdateStoreCount(id, storeCount, mallId, this.CurrentCMSUser);
        }

        #endregion

        #region 商品导出

        /// <summary>
        /// 商品导出
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [CheckPermissions(PermissionType.ProductList, PermissionType.TiktokProduct)]
        [CheckUltraVires]
        [HttpPost]
        public async Task<Result> ProductExport(ProductSearch model)
        {

            return await ProductBusiness.GetInstance.ProductExportTask(model, this.CurrentCMSUser, Core.WebConfig.Search_Minute);
        }

        #endregion

        #region 商品标签相关

        /// <summary>
        /// 商品SPU 选择弹框数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermissions]
        [HttpPost]
        [CheckUltraVires]
        public PageResult<List<ProductForSelectViewModel>> GetProductForSelectView(ProductForSelectViewRequest request)
        {
            // 获取已经选择过的商品Id集合
            var productIds = ProductBusiness.GetInstance.GetSelectProductIds(request);
            return ProductBusiness.GetInstance.GetProductForSelectView(request, productIds);
        }

        /// <summary>
        /// 保存商品标签活动
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUltraVires]
        [CheckPermissions(PermissionType.ProductList, PermissionType.TiktokProduct)]
        public Result SaveProductLabelActivity(SaveProductLabelRequest request)
        {
            return ProductBusiness.GetInstance.SaveProductLabelActivity(request, CurrentCMSUser);
        }

        /// <summary>
        /// 获取商户 商品标签活动列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUltraVires]
        [CheckPermissions(PermissionType.ProductList,PermissionType.TiktokProduct)]
        public PageResult<List<GetProductLabelModel>> GetLabelActivities(GetProductLabelRequest request)
        {
            return ProductBusiness.GetInstance.GetLabelActivities(request);
        }


        /// <summary>
        /// 标签活动状态调整
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUltraVires]
        [CheckPermissions(PermissionType.ProductList, PermissionType.TiktokProduct)]
        public Result UpdLabelActivityStatus(UpdLabelActivityStatusRequest request)
        {
            return ProductBusiness.GetInstance.UpdLabelActivityStatus(request, CurrentCMSUser);
        }

        /// <summary>
        /// 获取单个活动信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUltraVires]
        [CheckPermissions(PermissionType.ProductList, PermissionType.TiktokProduct)]
        public Result<GetLabelActivityModel> GetProductLabelActivity(GetLabelActivityRequest request)
        {
            return ProductBusiness.GetInstance.GetProductLabelActivity(request);
        }
        #endregion

        #region 商品弹框选择数据
        /// <summary>
        ///商品SKu 选择数据 不包括公共商品层商品数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ProductList)]
        [HttpPost]
        [CheckUltraVires]
        public Result<SelectProductModel> GetSkuForSelect(GetSkuForSelectRequest request)
        {
            var result = new Result<SelectProductModel>();
            var data = ProductBusiness.GetInstance.GetSkuForSelect(request);
            result.Data = data;
            return result;
        }
        #endregion


        /// <summary>
        /// 税率导入
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.PCL_ProductList)]
        public Result ImportTaxData(IFormFile file)
        {
            var result = new Result();
            //var files = Request.Form.Files;
            if (file == null)
            {
                result.Code = CodeEnum.Error;
                result.Message = "文件不能为空";
                return result;
            }
            string currFileExtension = file.FileName.Substring(file.FileName.LastIndexOf("."));
            if (currFileExtension != ".xlsx" && currFileExtension != ".xls")
            {
                result.Code = CodeEnum.Error;
                result.Message = "请上传Excel文件";
                return result;
            }
            string userName = this.CurrentCMSUser.Name;
            long uid = this.CurrentCMSUser.ID;
            using (var stream = file.OpenReadStream())
            {
                return ProductBusiness.GetInstance.ImportTaxData(stream, currFileExtension, uid, userName);
            }

        }

        /// <summary>
        /// 商品税率保存
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.PCL_ProductList)]
        [CheckUltraVires]
        public Result SaveTax(SaveProductTaxRequest request)
        {
            return ProductBusiness.GetInstance.SaveProductTax(request, CurrentCMSUser.Name, CurrentCMSUser.ID);
        }

        /// <summary>
        /// 税率导入
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermissions(PermissionType.ProductList, PermissionType.TiktokProduct)]
        [CheckUltraVires]
        public Result ShopImportTaxData(long mallId, IFormFile file)
        {
            var result = new Result();
            //var files = Request.Form.Files;
            if (file == null)
            {
                result.Code = CodeEnum.Error;
                result.Message = "文件不能为空";
                return result;
            }
            //var file = files[0];
            string currFileExtension = file.FileName.Substring(file.FileName.LastIndexOf("."));
            if (currFileExtension != ".xlsx" && currFileExtension != ".xls")
            {
                result.Code = CodeEnum.Error;
                result.Message = "请上传Excel文件";
                return result;
            }
            string userName = this.CurrentCMSUser.Name;
            long uid = this.CurrentCMSUser.ID;
            using (var stream = file.OpenReadStream())
            {
                return ProductBusiness.GetInstance.ImportTaxData(stream, currFileExtension, uid, userName, true);
            }
        }


        /// <summary>
        /// 商品查询
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_OperateTool)]
        [HttpPost]
        [CheckUltraViresPCL]
        public Result ChosenSearchForPCL(ProductChosenSearch search)
        {
            return ProductBusiness.GetInstance.GetProductList(search.MallID, search.ShopID, search.Keyword, search.PhotoType, search.PageIndex, search.PageSize, search.ChannnelId, channelType: search.ChannelType);
        }


        /// <summary>
        /// 商品导出
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_ProductList)]
        [CheckUltraViresPCL]
        [HttpPost]
        public async Task<Result> PCLProductExport(ProductSearch model)
        {
            return await ProductBusiness.GetInstance.ProductExportTask(model, this.CurrentCMSUser, Core.WebConfig.Search_Minute);
        }

        /// <summary>
        /// 查询实体
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckUltraViresPCL]
        [HttpPost]
        [HttpGet]
        [CheckPermissions(PermissionType.PCL_ProductList)]
        public Result<Product> GetEntityForPCL([FromRouteAndQuery] long id, long mallId)
        {
            return ProductBusiness.GetInstance.GetEntity(id, mallId);
        }

        /// <summary>
        /// 商品上下架状态修改
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_ProductEdit)]
        [CheckUltraViresPCL]
        [HttpPost]
        public async Task<Result<Product>> UpdateOnSaleStatusForPCL(Product entity)
        {
            return await ProductBusiness.GetInstance.UpdateOnSaleStatus(entity, CurrentCMSUser);
        }

        /// <summary>
        /// 商品上下架状态修改 - 批量
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_ProductEdit)]
        [CheckUltraViresPCL]
        [HttpPost]
        public async Task<Result> UpdateOnSaleStatusBatchForPCL(UpdateOnSaleStatusBatchRequest request)
        {
            return await ProductBusiness.GetInstance.UpdateOnSaleStatusBatch(request, CurrentCMSUser,true);
        }

        /// <summary>
        /// 修改商品库存
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallId"></param>
        /// <param name="storeCount">正数表示新增库存 负数表示减少库存</param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_ProductEdit)]
        [CheckUltraVires]
        [HttpPost]
        [HttpGet]
        public Result UpdateStoreCountForPCL([FromRouteAndQuery] long id, int storeCount, long mallId)
        {
            return ProductSpecBusiness.GetInstance.UpdateStoreCount(id, storeCount, mallId, this.CurrentCMSUser);
        }


        #region 集团层

        /// <summary>
        /// 查询实体
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckUltraViresGroup]
        [HttpPost]
        [HttpGet]
        [CheckPermission(PermissionType.GroupProduct)]
        public Result<Product> GetEntityForGroup([FromRouteAndQuery] long id,long groupId)
        {
            if (groupId <= 0)
            {
                return Result<Product>.Error(CodeEnum.ParamError, "参数错误");
            }
            return ProductBusiness.GetInstance.GetEntity(id, 0, groupId);
        }

        /// <summary>
        /// 商品上下架状态修改
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [CheckUltraViresGroup]
        [HttpPost]
        [CheckPermission(PermissionType.GroupProduct)]
        public async Task<Result<Product>> UpdateOnSaleStatusForGroup(Product entity)
        {
            if (entity.GroupID <= 0)
            {
                return Result<Product>.Error(CodeEnum.ParamError, "参数错误");
            }
            return await ProductBusiness.GetInstance.UpdateOnSaleStatus(entity, CurrentCMSUser);
        }

        /// <summary>
        /// 商品上下架状态修改 - 批量
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUltraViresGroup]
        [HttpPost]
        [CheckPermission(PermissionType.GroupProduct)]
        public async Task<Result> UpdateOnSaleStatusBatchForGroup(UpdateOnSaleStatusBatchRequest request)
        {
            if (request.GroupID <= 0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误");
            }
            return await ProductBusiness.GetInstance.UpdateOnSaleStatusBatch(request, CurrentCMSUser, true);
        }


        /// <summary>
        /// 修改商品库存
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallId"></param>
        /// <param name="storeCount">正数表示新增库存 负数表示减少库存</param>
        /// <returns></returns>
        [CheckUltraViresGroup]
        [HttpPost]
        [HttpGet]
        [CheckPermission(PermissionType.GroupProduct)]
        public Result UpdateStoreCountForGroup([FromRouteAndQuery] long id, int storeCount, long mallId,long groupId)
        {
            if (groupId <= 0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误");
            }
            return ProductSpecBusiness.GetInstance.UpdateStoreCount(id, storeCount, mallId, this.CurrentCMSUser, groupId);
        }


        /// <summary>
        /// 商品导出
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [CheckUltraViresGroup]
        [HttpPost]
        [CheckPermission(PermissionType.GroupProduct)]
        public async Task<Result> GroupProductExport(ProductSearch model)
        {
            return await ProductBusiness.GetInstance.ProductExportTask(model, this.CurrentCMSUser, Core.WebConfig.Search_Minute);
        }
        #endregion
    }
}
