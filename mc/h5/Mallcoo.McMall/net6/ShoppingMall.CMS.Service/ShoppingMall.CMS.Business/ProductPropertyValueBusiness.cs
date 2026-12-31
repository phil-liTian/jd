using Mc.Mall.Enum;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
    /// <summary>
    /// 商品属性值
    /// </summary>
    public class ProductPropertyValueBusiness
    {
        #region GetInstance

        private static Lazy<ProductPropertyValueBusiness> _instance = new Lazy<ProductPropertyValueBusiness>(() => new ProductPropertyValueBusiness());
        public static ProductPropertyValueBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion


        private ProductPropertyValueBusiness()
        {

        }


        //#region 增加、修改

        ///// <summary>
        ///// 实体
        ///// </summary>
        ///// <param name="entity"></param>
        ///// <returns></returns>
        //public Result<bool> AddEntity(List<ProductPropertyValue> entityList)
        //{
        //    var result = new Result<bool>();
        //    try
        //    {
        //        using (UnitOfWork work = new UnitOfWork())
        //        {
        //            foreach (var item in entityList)
        //            {
        //                work.PropertyValueRep.Insert(item);
        //            }
        //            work.Save();
        //            result.Data = true;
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
        //public Result<List<ProductPropertyValue>> UpdateEntity(List<ProductPropertyValue> entityList)
        //{
        //    var result = new Result<List<ProductPropertyValue>>();
        //    try
        //    {
        //        using (UnitOfWork work = new UnitOfWork())
        //        {
        //            var valueModel = entityList.Count > 0 ? entityList.FirstOrDefault<ProductPropertyValue>() : null;
        //            if (valueModel != null)
        //            {
        //                List<ProductPropertyValue> valuelist = work.PropertyValueRep.GetList(x => x.ProductID == valueModel.ProductID && x.Status == Status.Normal).ToList();

        //                foreach (var item in entityList)
        //                {
        //                    var model = valuelist.Find(x => x.ProductTypePropertyID == item.ProductTypePropertyID && x.ID == item.ID);
        //                    if (model != null)
        //                    {
        //                        model.Name = item.Name;
        //                        model.CustomerName = item.CustomerName;
        //                        model.ProductPropertyID = item.ProductPropertyID;
        //                        model.ProductTypePropertyID = item.ProductTypePropertyID;
        //                        model.ImgUrl = item.ImgUrl;
        //                        model.IsColor = item.IsColor;
        //                        model.IsSale = item.IsSale;
        //                        model.ProductPropertyName = item.ProductPropertyName;
        //                        model.ProductTypePropertyValueID = item.ProductTypePropertyValueID;
        //                        model.Value = item.Value;
        //                        model.Status = item.Status;
        //                        model.UpdateTime = item.UpdateTime;
        //                        model.Updator = item.Updator;
        //                        model.UpdatorID = item.UpdatorID;
        //                        work.PropertyValueRep.Update(model);
        //                    }
        //                    else
        //                    {
        //                        work.PropertyValueRep.Insert(item);
        //                    }
        //                    valuelist.RemoveAll(r => r.ProductPropertyName == item.ProductPropertyName && r.Name == item.Name);
        //                }
        //                foreach (var value in valuelist)
        //                {
        //                    value.Status = Status.Deleted;
        //                    work.PropertyValueRep.Update(value);
        //                }
        //                work.Save();
        //                result.Data = valuelist;
        //            }
        //            else
        //            {
        //                result.Message = "参数错误";
        //                result.Code = CodeEnum.Error;
        //                //                        var all = work.PropertyValueRep.GetList(x => x.ProductID == valueModel.ProductID).ToList();
        //            }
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
        //public Result<List<ProductPropertyValue>> UpdateEntity1(List<ProductPropertyValue> entityList, Product product)
        //{
        //    var result = new Result<List<ProductPropertyValue>>();
        //    try
        //    {
        //        using (UnitOfWork work = new UnitOfWork())
        //        {
        //            var valueModel = entityList.Count > 0 ? entityList.FirstOrDefault<ProductPropertyValue>() : null;
        //            if (valueModel != null)
        //            {
        //                List<ProductPropertyValue> valuelist = work.PropertyValueRep.GetList(x => x.ProductID == valueModel.ProductID && x.Status == Status.Normal).ToList();

        //                foreach (var item in entityList)
        //                {
        //                    var model = valuelist.Find(x => x.ProductTypePropertyID == item.ProductTypePropertyID && x.ID == item.ID);
        //                    if (model != null)
        //                    {
        //                        model.Name = item.Name;
        //                        model.CustomerName = item.CustomerName;
        //                        model.ProductPropertyID = item.ProductPropertyID;
        //                        model.ProductTypePropertyID = item.ProductTypePropertyID;
        //                        model.ImgUrl = item.ImgUrl;
        //                        model.IsColor = item.IsColor;
        //                        model.IsSale = item.IsSale;
        //                        model.ProductPropertyName = item.ProductPropertyName;
        //                        model.ProductTypePropertyValueID = item.ProductTypePropertyValueID;
        //                        model.Value = item.Value;
        //                        model.Status = item.Status;
        //                        model.UpdateTime = item.UpdateTime;
        //                        model.Updator = item.Updator;
        //                        model.UpdatorID = item.UpdatorID;
        //                        work.PropertyValueRep.Update(model);
        //                    }
        //                    else
        //                    {
        //                        work.PropertyValueRep.Insert(item);
        //                    }
        //                    valuelist.RemoveAll(r => r.ProductPropertyName == item.ProductPropertyName && r.Name == item.Name);
        //                }
        //                foreach (var value in valuelist)
        //                {
        //                    value.Status = Status.Deleted;
        //                    work.PropertyValueRep.Update(value);
        //                }
        //                work.Save();
        //                result.Data = valuelist;
        //            }
        //            else
        //            {
        //                var all = work.PropertyValueRep.GetList(x => x.ProductID == product.ID).ToList();
        //                foreach (var item in all)
        //                {
        //                    work.PropertyValueRep.Delete(item.ID);
        //                }
        //                var all1 = work.PropertyRep.GetList(x => x.ProductID == product.ID).ToList();
        //                foreach (var item in all1)
        //                {
        //                    work.PropertyRep.Delete(item.ID);
        //                }
        //                work.Save();
        //                result.Data = new List<ProductPropertyValue>();
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        result.Exception = ex;
        //        result.Code = CodeEnum.Error;
        //    }
        //    return result;
        //}



        //#endregion

        //#region 查询

        //public Result<List<ProductPropertyValue>> GetValueList(long productID)
        //{
        //    var result = new Result<List<ProductPropertyValue>>();
        //    try
        //    {
        //        using (UnitOfWork work = new UnitOfWork())
        //        {
        //            result.Data = work.PropertyValueRep.GetList(x => x.ProductID == productID && x.Status == Status.Normal).ToList();

        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        result.Exception = ex;
        //        result.Code = CodeEnum.Error;
        //    }
        //    return result;
        //}



        //#endregion

    }
}
