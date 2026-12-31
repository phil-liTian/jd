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
    public class ProductTypePropertyValueBasicBusiness
    {
        #region GetInstance

        private static Lazy<ProductTypePropertyValueBasicBusiness> _instance = new Lazy<ProductTypePropertyValueBasicBusiness>(() => new ProductTypePropertyValueBasicBusiness());
        public static ProductTypePropertyValueBasicBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        private ProductTypePropertyValueBasicBusiness()
        {

        }

        ProductTypePropertyValueBasicRepository pTypeValueRep
        {
            get { return RepositoryContainer.Resolve<ProductTypePropertyValueBasicRepository>(); }
        }

        #region 基础信息属性值只用于查询
        /// <summary>
        /// 根据属性ID查询属性值
        /// </summary>
        /// <param name="propertyID"></param>
        /// <returns></returns>
        //public Result<List<ProductTypePropertyValueBasic>> GetValueList(long propertyID, long typeBasicID)
        //{
        //    var result = new Result<List<ProductTypePropertyValueBasic>>();
        //    try
        //    {
        //        if (propertyID == 0)
        //        {
        //            var filter = ProductTypePropertyValueBasicRepository.Filter.Where(x => x.ProductTypeBasicID == typeBasicID);
        //            var sort = ProductTypePropertyValueBasicRepository.Sort.Descending(r => r.ID);
        //            result.Data = pTypeValueRep.GetList(filter: filter, sort: sort);
        //            //result.Data = pTypeValueRep.GetList(x => x.ProductTypeBasicID == typeBasicID, x => x.OrderByDescending(y => y.ID)).ToList();
        //        }
        //        else
        //        {
        //            var filter = ProductTypePropertyValueBasicRepository.Filter.Where(x => x.PropertyID == propertyID && x.ProductTypeBasicID == typeBasicID);
        //            var sort = ProductTypePropertyValueBasicRepository.Sort.Descending(r => r.ID);
        //            result.Data = pTypeValueRep.GetList(filter: filter, sort: sort);
        //            //result.Data = pTypeValueRep.GetList(x => x.PropertyID == propertyID && x.ProductTypeBasicID == typeBasicID, x => x.OrderByDescending(y => y.ID)).ToList();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        result.SetException(ex);
        //    }
        //    return result;
        //}

        #endregion 
    }
}
