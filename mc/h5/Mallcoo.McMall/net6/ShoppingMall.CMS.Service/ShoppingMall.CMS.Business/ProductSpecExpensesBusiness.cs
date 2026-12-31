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
    /// 商品计费方式
    /// </summary>
    public class ProductSpecExpensesBusiness
    {
        #region GetInstance

        private static Lazy<ProductSpecExpensesBusiness> _instance = new Lazy<ProductSpecExpensesBusiness>(() => new ProductSpecExpensesBusiness());
        public static ProductSpecExpensesBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion


        private ProductSpecExpensesBusiness()
        {

        }


        //#region 增加、修改

        ///// <summary>
        ///// 实体
        ///// </summary>
        ///// <param name="entity"></param>
        ///// <returns></returns>
        //public Result<bool> AddEntity(List<ProductSpecExpenses> entityList)
        //{
        //    var result = new Result<bool>();
        //    try
        //    {
        //        using (UnitOfWork work = new UnitOfWork())
        //        {
        //            foreach (var item in entityList)
        //            {
        //                work.ProductSpecExpenses.Insert(item);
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
        //public List<ProductSpecExpenses> UpdateEntity(List<ProductSpecExpenses> entityList, out List<ProductSpecExpenses> oldentityList)
        //{
        //    List<ProductSpecExpenses> specExpensesList = new List<ProductSpecExpenses>();
        //    try
        //    {
        //        using (UnitOfWork work = new UnitOfWork())
        //        {

        //            var exp = entityList.Count > 0 ? entityList.FirstOrDefault<ProductSpecExpenses>() : null;
        //            if (exp != null)
        //            {
        //                List<ProductSpecExpenses> speList = work.ProductSpecExpenses.GetList(x => x.ProductID == exp.ProductID && x.Status == Mc.Mall.Enum.Status.Normal).ToList();
        //                oldentityList = speList;
        //                //删除数据
        //                foreach (var item in speList)
        //                {
        //                    var entityExp = entityList.Find(x => x.ProductSpecID == item.ProductSpecID && x.ProductID == item.ProductID);
        //                    if (entityExp == null)
        //                    {
        //                        item.Status = Mc.Mall.Enum.Status.Deleted;
        //                        work.ProductSpecExpenses.Update(item);
        //                        specExpensesList.Add(item);
        //                    }
        //                }

        //                foreach (var item in entityList)
        //                {
        //                    var entityExp = speList.Find(x => x.ProductSpecID == item.ProductSpecID && x.ProductID == item.ProductID);
        //                    if (entityExp != null)
        //                    {
        //                        entityExp.Price = item.Price;
        //                        entityExp.UpdateTime = item.UpdateTime;
        //                        entityExp.Updator = item.Updator;
        //                        entityExp.UpdatorID = item.UpdatorID;
        //                        work.ProductSpecExpenses.Update(entityExp);
        //                        specExpensesList.Add(entityExp);
        //                    }
        //                    else
        //                    {
        //                        work.ProductSpecExpenses.Insert(item);
        //                        specExpensesList.Add(item);
        //                    }
        //                }
        //                work.Save();
        //            }
        //            else
        //            {
        //                oldentityList = entityList; 
        //            }
        //        }
        //    }
        //    catch
        //    {
        //        oldentityList = entityList;
        //    }
        //    return specExpensesList;
        //}


        //#endregion
    }
}
