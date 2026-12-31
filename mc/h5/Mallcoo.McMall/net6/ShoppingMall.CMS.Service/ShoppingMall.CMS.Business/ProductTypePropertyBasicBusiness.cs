using Mc.Mall.Enum;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
    public class ProductTypePropertyBasicBusiness
    {
        #region GetInstance

        private static Lazy<ProductTypePropertyBasicBusiness> _instance = new Lazy<ProductTypePropertyBasicBusiness>(() => new ProductTypePropertyBasicBusiness());
        public static ProductTypePropertyBasicBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        private ProductTypePropertyBasicBusiness()
        {

        }
        /// <summary>
        /// 属性
        /// </summary>
        ProductTypePropertyBasicRepository ptpbRep
        {
            get { return RepositoryContainer.Resolve<ProductTypePropertyBasicRepository>(); }
        }
        /// <summary>
        /// 属性值
        /// </summary>
        ProductTypePropertyValueBasicRepository pTypeValueRep
        {
            get { return RepositoryContainer.Resolve<ProductTypePropertyValueBasicRepository>(); }
        }
        /// <summary>
        /// 品牌
        /// </summary>
        BrandRepository brandRep
        {
            get { return RepositoryContainer.Resolve<BrandRepository>(); }
        }

        ProductCategoryMapRepository mapRep
        {
            get { return RepositoryContainer.Resolve<ProductCategoryMapRepository>(); }
        }


        #region 基础类型属性 只用于查询

        ///// <summary>
        ///// 根据类型ID查询属性列表
        ///// </summary>
        ///// <param name="productTypeBasicID"></param>
        ///// <returns></returns>
        //public Result<List<ProductTypePropertyBasic>> GetPropertyList(long productTypeBasicID)
        //{
        //    var result = new Result<List<ProductTypePropertyBasic>>();
        //    try
        //    {
        //        List<ProductTypePropertyBasic> list = ptpbRep.GetList(x => x.ProductTypeBasicID == productTypeBasicID && x.Status == Status.Normal && x.PropertyID != 20000).ToList();
        //        result.Data = list;
        //    }
        //    catch (Exception ex)
        //    {
        //        result.SetException(ex);
        //    }
        //    return result;
        //}

        #endregion

        //public Result<PropertyBasicModel> GetBasePropertyValueByTypeBasicID(long productTypeBasicID, long mallID, long shopID, long productID)
        //{
        //    var result = new Result<PropertyBasicModel>();
        //    PropertyBasicModel model = new PropertyBasicModel();
        //    try
        //    {
        //        model.PropertyList = ptpbRep.GetList(x => x.ProductTypeBasicID == productTypeBasicID && x.Status == Status.Normal && x.PropertyID != 20000).ToList();
        //        model.PropertyValueList = pTypeValueRep.GetList(filter: ProductTypePropertyValueBasicRepository.Filter.Where(x => x.ProductTypeBasicID == productTypeBasicID && x.Status == Status.Normal),
        //                                                        sort: ProductTypePropertyValueBasicRepository.Sort.Descending(r => r.ID)).ToList();
        //        // model.BrandList = brandRep.GetList(x => x.ProductTypeBasicID == productTypeBasicID && x.Status == Status.Normal).OrderBy(x => x.Name).ToList();
        //        if (productID > 0)
        //        {
        //            model.ProductCategoryMapEntity = mapRep.GetList(productID);
        //        }
        //        var tempResult = DeliverTemplateBusiness.GetInstance.GetListByShopID(shopID);
        //        if (tempResult.Code == CodeEnum.Success)
        //        {
        //            model.DeliverTemplateList = tempResult.Data;
        //        }
        //        else
        //        {
        //            model.DeliverTemplateList = new List<DeliverTemplate>();
        //        }
        //        var search = new CustomerCategorySearch()
        //        {
        //            MallID = mallID,
        //            PageSize = 10000,
        //            Status = Status.Normal,
        //            PageIndex = 1,
        //            ShopID = shopID,
        //        };
        //        var customerCategoryResult = CustomerCategoryBusiness.GetInstance.Search(search);
        //        if (customerCategoryResult.Code == CodeEnum.Success)
        //        {
        //            model.CustomerCategoryList = customerCategoryResult.Data.CustomerCategorys;
        //        }
        //        else
        //        {
        //            model.CustomerCategoryList = new List<CustomerCategory>();
        //        }
        //    }
        //    catch { }
        //    result.Data = model;
        //    return result;
        //}

    }
}
