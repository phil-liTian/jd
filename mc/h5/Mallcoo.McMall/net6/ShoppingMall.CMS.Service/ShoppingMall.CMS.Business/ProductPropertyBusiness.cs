using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
    /// <summary>
    /// 属性值
    /// </summary>
    public class ProductPropertyBusiness
    {
         #region GetInstance

        private static Lazy<ProductPropertyBusiness> _instance = new Lazy<ProductPropertyBusiness>(() => new ProductPropertyBusiness());
        public static ProductPropertyBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion
        

        private ProductPropertyBusiness()
        {

        }


        //#region 增加、修改

        ///// <summary>
        ///// 实体
        ///// </summary>
        ///// <param name="entity"></param>
        ///// <returns></returns>
        //public Result<List<ProductProperty>> AddEntity(List<ProductProperty> entityList)
        //{
        //    var result = new Result<List<ProductProperty>>();
        //    try
        //    {
        //        using (UnitOfWork work = new UnitOfWork())
        //        {
        //            foreach (var item in entityList)
        //            {
        //                work.PropertyRep.Insert(item);
        //            }
        //            work.Save();
        //            result.Data = entityList;                   
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        result.Exception = ex;
        //        result.Code = CodeEnum.Error;
        //    }
        //    return result;
        //}

        ///// <summary>
        ///// 修改
        ///// </summary>
        ///// <param name="entity"></param>
        ///// <returns></returns>
        //public Result<List<ProductProperty>> UpdateEntity(List<ProductProperty> entityList, out List<ProductProperty> entityReturnList)
        //{
        //    var result = new Result<List<ProductProperty>>();
        //    var reutrnList = new List<ProductProperty>();
        //    try
        //    {
        //        using (UnitOfWork work = new UnitOfWork())
        //        {
        //            var propertyModel = entityList.Count > 0 ? entityList.FirstOrDefault<ProductProperty>() : null;
        //            if (propertyModel != null)
        //            {
        //                var properList = work.PropertyRep.GetList(x => x.ProductID == propertyModel.ProductID).ToList();
        //                reutrnList.AddRange(properList);
        //                foreach (var item in entityList)
        //                {
        //                    var ProductPropertyEntity = properList.Find(x => x.ProductID == item.ProductID && x.ProductTypePropertyID == item.ProductTypePropertyID);
        //                    if (ProductPropertyEntity != null)
        //                    {
        //                        ProductPropertyEntity.Status = item.Status;
        //                        ProductPropertyEntity.UpdateTime = item.UpdateTime;
        //                        ProductPropertyEntity.Updator = item.Updator;
        //                        ProductPropertyEntity.UpdatorID = item.UpdatorID;
        //                        work.PropertyRep.Update(ProductPropertyEntity);
        //                    }
        //                    else
        //                    {
        //                        work.PropertyRep.Insert(item);
        //                        reutrnList.Add(item);
        //                    }
        //                }
        //                work.Save();
        //                result.Data = properList;
        //            }
        //            else
        //            {
        //                result.Message = "参数错误";
        //                result.Code = CodeEnum.Error;
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        result.Exception = ex;
        //        result.Code = CodeEnum.Error;
        //    }
        //    entityReturnList = reutrnList;
        //    return result;
        //}


        //#endregion
        
    }
}
