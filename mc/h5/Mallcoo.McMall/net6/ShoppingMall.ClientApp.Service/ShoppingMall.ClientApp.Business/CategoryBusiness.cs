using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.ServiceModel.Request;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
    public class CategoryBusiness
    {
        #region GetInstance
        private static Lazy<CategoryBusiness> _instance = new Lazy<CategoryBusiness>(() => new CategoryBusiness());

        public static CategoryBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private CategoryBusiness() { }

        CategoryProductTypeRepository ProductTypeRep
        {
            get { return RepositoryContainer.Resolve<CategoryProductTypeRepository>(); }
        }

        CategoryCustomerRepository CategoryRep
        {
            get { return RepositoryContainer.Resolve<CategoryCustomerRepository>(); }
        }

        /// <summary>
        /// 商场 商品类型
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        public List<ProductType> GetProductTypeList(long mid)
        {
            return ProductTypeRep.GetList(mid).ToList();
        }

        /// <summary>
        /// 用户端商品分类
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="sid"></param>
        /// <returns></returns>
        public List<CustomerCategory> GetCustomerCategoryList(long mid, long? sid)
        {
            return CategoryRep.GetList(mid, sid).OrderByDescending(x => x.Rank).ToList();
        }

        /// <summary>
        /// 根据类别ID获取类别实体
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public CustomerCategory GetCustomerCategory(long mid, long id)
        {
            return CategoryRep.Get(x => x.MallID == mid && x.ID == id);
        }

        /// <summary>
        /// 获取此商场下所有的 父级 商品分类
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public List<CustomerCategory> GetParentCategoryList(long mallID, Enum.DeliveryChannelType platform)
        {
            return CategoryRep.GetParentCategoryList(mallID, (int)platform);
        }

        /// <summary>
        /// 获取此商场下指定父级分类下的所有 子级商品分类
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="parentID">父级商品分类ID</param>
        /// <returns></returns>
        public IEnumerable<CustomerCategory> GetChildrenCategoryList(long mallID, long parentID)
        {
            return CategoryRep.GetChildrenCategoryList(mallID, parentID);
        }

        #region 页面管理 电商首页
        /// <summary>
        /// 根据id集合获取聚合分类名称
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="ids"></param>
        /// <returns></returns>
        public List<PageCategoryBModel> GetCategoriesName(long mallId, List<long> ids)
        {
            var cateList = CategoryRep.GetByIds(mallId, ids);
            var data = new List<PageCategoryBModel>();
            foreach (var item in cateList)
            {
                data.Add(new PageCategoryBModel
                {
                    CategoryId = item.ID,
                    CategoryName = item.Name,
                    CategoryType = Enum.CategoryType.ChoseCategory
                });
            }
            return data;
        }
        #endregion

    

    }
}
