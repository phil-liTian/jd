using MallCoo.Framework.MongoDB;
using MongoDB.Driver;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
    public class CustomerCategoryChosenBusiness
    {
        #region GetInstance

        private static Lazy<CustomerCategoryChosenBusiness> _instance = new Lazy<CustomerCategoryChosenBusiness>(() => new CustomerCategoryChosenBusiness());
        public static CustomerCategoryChosenBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        private CustomerCategoryChosenBusiness()
        {

        }

        CustomerCategoryChosenRepository ProductChosenRep
        {
            get { return RepositoryContainer.Resolve<CustomerCategoryChosenRepository>(); }
        }

        CustomerCategoryRepository CustomerCategoryRepo => RepositoryContainer.Resolve<CustomerCategoryRepository>();
        #region 查询
        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="count"></param>
        /// <param name="mallId"></param>
        /// <param name="ifPaging">是否分页</param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public Result<List<CustomerCategoryChosen>> GetList(out long count, long? mallId, bool ifPaging = true, int pageIndex = 1, int pageSize = 10)
        {
            var result = new Result<List<CustomerCategoryChosen>>();
            try
            {
                var filterList = new List<FilterDefinition<CustomerCategoryChosen>>();

                //var query = this.ProductChosenRep.QueryableCollection();
                if (mallId.HasValue)
                {
                    //query = query.Where(r => r.MallID == mallId.Value);
                    filterList.Add(CustomerCategoryChosenRepository.Filter.Where(r => r.MallID == mallId.Value));
                }
                //query = query.OrderByDescending(r => r.Rank);
                //result.Data = ProductChosenRep.GetList(out count, mallId, ifPaging, pageIndex, pageSize);
                //result.Data = this.ProductChosenRep.GetPageList(out count, query, pageIndex, 10);
                var filter = CustomerCategoryChosenRepository.Filter.And(filterList);
                result.Data = this.ProductChosenRep.GetPageList(filter, pageIndex, 10);
                count = this.ProductChosenRep.GetPageList(filter).Count;
            }
            catch (Exception ex)
            {
                count = 0;
                result.Exception = ex;
                result.Code = CodeEnum.Error;
            }
            return result;
        }
        #endregion

        #region 保存精选分类数据
        /// <summary>
        /// 新增设置的精选分类
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public Result AddEntity(CustomerCategory chosenCategory)
        {
            var result = new Result<bool>();
            try
            {
                var entity = CustomerCategoryRepo.Get(x => x.MallID == chosenCategory.MallID && x.Status == Mc.Mall.Enum.Status.Normal, sortExp: x => x.ChosenRank, sortType: SortType.Ascending);
                chosenCategory.ChosenRank = (entity?.ChosenRank ?? 0) - 1;
                //给指定商品分类添加 精选 标记
                CustomerCategoryRepo.ChosenByID(chosenCategory.MallID, chosenCategory.ID,true, chosenCategory.ChosenRank, chosenCategory.ProductSource);

                //只有在 公共库 新增 精选分类 才会同步到各个商场
                PCLSyncBusiness.GetInstance.ConductChoseCategory(chosenCategory);

                result.Data = true;
            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
            }
            return result;
        }

        /// <summary>
        /// 修改设置的精选分类
        /// </summary>
        /// <param name="chosenCategoryList"></param>
        /// <returns></returns>
        public Result UpdateEntity(List<CustomerCategory> chosenCategoryList)
        {
            var result = new Result<bool>();
            try
            {
                //给指定商品分类添加 精选 标记
                foreach (var chosenCategory in chosenCategoryList)
                {
                    CustomerCategoryRepo.ChosenByID(chosenCategory.MallID, chosenCategory.ID, chosenCategory.IsChosen, chosenCategory.ChosenRank, chosenCategory.ProductSource);

                    //公共商品库删除精选分类时，需要同步到各个商场
                    PCLSyncBusiness.GetInstance.ConductChoseCategory(chosenCategory,null,false);
                }

                result.Data = true;
            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
            }
            return result;
        }
        #endregion

        #region 增加
        ///// <summary>
        ///// 增加数据（增加时是否删除老数据）
        ///// </summary>
        ///// <param name="entity"></param>
        ///// <returns></returns>
        //public Result AddEntity(CustomerCategoryChosen entity)
        //{
        //    var result = new Result<bool>();
        //    try
        //    {
        //        ProductChosenRep.DeleteMany(x => x.MallID == entity.MallID);
        //        ProductChosenRep.Insert(entity);
        //        result.Data = true;
        //    }
        //    catch (Exception ex)
        //    {
        //        result.Exception = ex;
        //        result.Code = CodeEnum.Error;
        //    }
        //    return result;
        //}

        #endregion


    }
}
