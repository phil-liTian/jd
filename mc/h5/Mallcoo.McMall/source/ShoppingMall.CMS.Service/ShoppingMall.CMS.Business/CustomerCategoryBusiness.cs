using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using ShoppingMall.Enum;

namespace ShoppingMall.CMS.Business
{
    public class CustomerCategoryBusiness
    {
        #region GetInstance

        private static Lazy<CustomerCategoryBusiness> _instance = new Lazy<CustomerCategoryBusiness>(() => new CustomerCategoryBusiness());
        public static CustomerCategoryBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        CustomerCategoryRepository CustomerCategoryRep
        {
            get { return RepositoryContainer.Resolve<CustomerCategoryRepository>(); }
        }

        ProductTypeRepository ProductTypeRep
        {
            get { return RepositoryContainer.Resolve<ProductTypeRepository>(); }
        }


        private CustomerCategoryBusiness()
        {

        }


        public Result<CustomerCategoryDomain> Search(CustomerCategorySearch search)
        {
            var result = new Result<CustomerCategoryDomain>() { Data = new CustomerCategoryDomain() };
            try
            {
                var filterList = new List<FilterDefinition<CustomerCategory>>();

                #region MallID 和 ShopID 组合查询
                if (search.MallID > 0 && search.ShopID > 0)
                {
                    filterList.Add(CustomerCategoryRepository.Filter.Where(r => (r.MallID == search.MallID && r.ShopID == search.ShopID) ||
                                                                                (r.MallID == search.MallID && r.ShopID == 0)));
                }
                else
                {
                    if (search.ShopID > 0)
                    {
                        filterList.Add(CustomerCategoryRepository.Filter.Where(r => r.ShopID == search.ShopID));
                    }
                    else
                    {
                        filterList.Add(CustomerCategoryRepository.Filter.Where(r => r.MallID == search.MallID && r.ShopID == 0));
                    }

                }
                #endregion

                #region 有商场ID就是此商场进入，没有就是公共库进入
                if (search.MallID > 0)
                {
                    filterList.Add(CustomerCategoryRepository.Filter.Where(r => r.ProductSource == ProductSource.SelfCreated));
                }
                else
                {
                    filterList.Add(CustomerCategoryRepository.Filter.Where(r => r.ProductSource == ProductSource.PublicProduct));
                }
                #endregion

                //是否为父级分类
                if (search.IsParent.HasValue)
                {
                    filterList.Add(CustomerCategoryRepository.Filter.Where(r => r.IsParent == search.IsParent));
                }
                //所属父级分类ID
                if (search.ParentID > 0)
                {
                    filterList.Add(CustomerCategoryRepository.Filter.Where(r => r.ParentID == search.ParentID));
                }
                //是否查询精选的商品分类
                if (search.IsChosen.HasValue)
                {
                    filterList.Add(CustomerCategoryRepository.Filter.Where(r => r.IsChosen == search.IsChosen));
                }
                //是否仅查询本商场的商品分类
                if (search.MallID > 0 && search.IsOnlyCurrent.HasValue && search.IsOnlyCurrent.Value)
                {
                    filterList.Add(CustomerCategoryRepository.Filter.Where(r => r.LinkedID == 0));
                }

                if (search.Status.HasValue)
                {
                    filterList.Add(CustomerCategoryRepository.Filter.Where(r => r.Status == search.Status.Value));
                }
                if (!string.IsNullOrWhiteSpace(search.Name))
                {
                    var n = search.Name.Trim();
                    filterList.Add(CustomerCategoryRepository.Filter.Where(r => r.Name.Contains(n)));
                }
                if (!string.IsNullOrWhiteSpace(search.Description))
                {
                    var d = search.Description.Trim();
                    filterList.Add(CustomerCategoryRepository.Filter.Where(r => r.Description.Contains(d)));
                }

                var filter = CustomerCategoryRepository.Filter.And(filterList);
                var sort = CustomerCategoryRepository.Sort.Descending(r => r.ID);
                var sortDict = search.Sort?.Where(x => !string.IsNullOrWhiteSpace(x.SortType)).ToDictionary(x => x.SortField, x => x.SortType) ?? new Dictionary<string, string>();
                if (sortDict.Count > 0)
                {
                    sort = CustomerCategoryRepository.Sort.Combine(SetSort(sortDict));
                }
                //如果是查询精选的商品分类，则按照精选设置的排序
                if (search.IsChosen.HasValue && search.IsChosen.Value) { sort = CustomerCategoryRepository.Sort.Ascending(r => r.ChosenRank); }
                //当前分类列表
                result.Data.CustomerCategorys = this.CustomerCategoryRep.GetPageList(filter, search.PageIndex, search.PageSize, sort: sort);
                result.Data.CustomerCategoryCount = this.CustomerCategoryRep.GetList(filter).Count;
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }

        /// <summary>
        /// 获取排序
        /// </summary>
        /// <param name="sortDict"></param>
        /// <returns></returns>
        private List<SortDefinition<CustomerCategory>> SetSort(Dictionary<string, string> sortDict)
        {
            List<SortDefinition<CustomerCategory>> sortList = new List<SortDefinition<CustomerCategory>>();
            if (sortDict.ContainsKey("rank"))
            {
                if (sortDict["rank"] == "asc")
                {
                    sortList.Add(CustomerCategoryRepository.Sort.Ascending(t => t.Rank));
                }
                else
                {
                    sortList.Add(CustomerCategoryRepository.Sort.Descending(t => t.Rank));
                }
            }
            if (sortDict.ContainsKey("status"))
            {
                if (sortDict["status"] == "asc")
                {
                    sortList.Add(CustomerCategoryRepository.Sort.Ascending(t => t.Status));
                }
                else
                {
                    sortList.Add(CustomerCategoryRepository.Sort.Descending(t => t.Status));
                }
            }
            sortList.Add(CustomerCategoryRepository.Sort.Descending(r => r.ID));
            return sortList;
        }

        #region 获取指定父级分类ID下所拥有的所有子类集合
        /// <summary>
        /// 分页的商品分类列表（包含了上下级关系）
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        public Result<CustomerCategoryDomain> SearchList(CustomerCategorySearch search)
        {
            var result = Search(search);
            if (result.Code != CodeEnum.Success || result.Data == null || result.Data.CustomerCategorys == null || result.Data.CustomerCategorys.Count == 0)
            {
                return result;
            }

            #region 获取其对应的父级分类集合
            #region 状态查询处理
            var statusFilter = CustomerCategoryRepository.Filter.Where(x => x.Status != Mallcoo.Lib.Enum.Status.Deleted);
            if (search.Status.HasValue)
            {
                statusFilter = CustomerCategoryRepository.Filter.Where(x => x.Status == search.Status);
            }
            #endregion
            //当查询的是 子级分类列表时
            if (search.IsParent.HasValue && !search.IsParent.Value)
            {
                var parentIDs = result.Data.CustomerCategorys.Select(x => x.ParentID);
                var filter = CustomerCategoryRepository.Filter.And(statusFilter, CustomerCategoryRepository.Filter.Where(x => x.MallID == search.MallID && x.IsParent && parentIDs.Contains(x.ID)));
                result.Data.ParentCustomerCategorys = CustomerCategoryRep.GetList(filter: filter);
            }
            #endregion

            #region 获取其对应的子级分类集合
            //当查询的是 父级分类列表时
            if (search.IsParent.HasValue && search.IsParent.Value)
            {
                var childIDs = result.Data.CustomerCategorys.Select(x => x.ID);
                var filter = CustomerCategoryRepository.Filter.And(statusFilter, CustomerCategoryRepository.Filter.Where(x => x.MallID == search.MallID && !x.IsParent && childIDs.Contains(x.ParentID)));
                result.Data.ChildCustomerCategorys = CustomerCategoryRep.GetList(filter: filter);
            }
            #endregion

            return result;
        }
        #endregion

        /// <summary>
        /// 根据ID查询
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        public Result<CustomerCategory> Get(long ID)
        {
            var result = new Result<CustomerCategory>();
            try
            {
                result.Data = this.CustomerCategoryRep.Get(r => r.ID == ID);
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }

        /// <summary>
        /// 新增更新商品分类
        /// </summary>
        /// <param name="customerCategory"></param>
        /// <returns></returns>
        public Result AddUpdate(CustomerCategory customerCategory)
        {
            var result = new Result();
            try
            {
                #region 商品一级分类 名称重复校验
                if (customerCategory.IsParent)
                {
                    var same = this.CustomerCategoryRep.Get(r => r.Name == customerCategory.Name && r.MallID == customerCategory.MallID && r.IsParent && r.ID != customerCategory.ID && r.Status != Mallcoo.Lib.Enum.Status.Deleted);
                    if (same != null) { throw new Exception("名称重复"); }
                }
                //商场层页面，禁止编辑和新增公共商品库分类
                if (customerCategory.MallID > 0)
                {
                    if (customerCategory.LinkedID > 0)
                    {
                        throw new Exception("公共商品库分类，禁止编辑");
                    }
                    else if (customerCategory.ParentID > 0)
                    {
                        var parentCategory = this.CustomerCategoryRep.Get(customerCategory.ParentID);
                        if (parentCategory != null && parentCategory.LinkedID > 0)
                        {
                            throw new Exception("公共商品库分类，禁止新增二级分类");
                        }
                    }
                }
                #endregion

                if (customerCategory.ID != 0)
                {
                    this.CustomerCategoryRep.UpdateOne(r => r.ID == customerCategory.ID, r => r.Set(t => t.Name, customerCategory.Name)
                                                                                                  .Set(t => t.Description, customerCategory.Description)
                                                                                                  .Set(t => t.Picture, customerCategory.Picture)
                                                                                                  .Set(t => t.Rank, customerCategory.Rank)
                                                                                                  .Set(t => t.SysfunctionResID, customerCategory.SysfunctionResID)
                                                                                                  .Set(t => t.IsSupportJumpOtherUrl, customerCategory.IsSupportJumpOtherUrl)
                                                                                                  .Set(t => t.Status, customerCategory.Status));
                }
                else
                {
                    this.CustomerCategoryRep.Insert(customerCategory);
                }

                #region  公共库 新增/编辑时 做商品分类同步
                if (customerCategory.ProductSource == ProductSource.PublicProduct)
                {
                    PCLSyncBusiness.GetInstance.ConductCustomerCategory(customerCategory);
                }
                #endregion
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }

        ///// <summary>
        ///// 根据商场ID与id删除数据
        ///// </summary>
        ///// <param name="mallID"></param>
        ///// <param name="ID"></param>
        ///// <returns></returns>
        //public Result Delete(long ID)
        //{
        //    var result = new Result();
        //    try
        //    {
        //        this.CustomerCategoryRep.UpdateOne(x => x.ID == ID, u => u.Set(x => x.Status, Mallcoo.Lib.Enum.Status.Deleted));
        //    }
        //    catch (Exception ex)
        //    {
        //        result.SetException(ex);
        //    }
        //    return result;
        //}

        /// <summary>
        /// 变更商品分类状态
        /// </summary>
        /// <param name="id">主键ID</param>
        /// <param name="status">要变更到的状态</param>
        /// <returns></returns>
        public Result StatusChange(long id, Mallcoo.Lib.Enum.Status status)
        {
            Result result = new Result() { Code = CodeEnum.Success };

            #region 基本参数验证
            if (id <= 0 || !System.Enum.IsDefined(typeof(Mallcoo.Lib.Enum.Status), status))
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "参数错误";
                return result;
            }
            #endregion

            CustomerCategory customerCategory = CustomerCategoryRep.FindOneAndUpdate(x => x.ID == id, u => u.Set(x => x.Status, status));

            #region  若公共库禁用或启用该分类，则商场端同步禁用或启用（不管之前是否被禁用）
            if (customerCategory.ProductSource == ProductSource.PublicProduct)
            {
                PCLSyncBusiness.GetInstance.ConductCustomerCategory(customerCategory);
            }
            #endregion

            return result;
        }
    }
}
