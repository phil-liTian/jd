using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
    /// <summary>
    /// 首页--分类精选
    /// </summary>
    public class ChosenBusiness
    {
        #region GetInstance
        private static Lazy<ChosenBusiness> _instance = new Lazy<ChosenBusiness>(() => new ChosenBusiness());

        public static ChosenBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private ChosenBusiness()
        { }

        /// <summary>
        /// 商品分类 -  仓储
        /// </summary>
        CategoryCustomerRepository CategoryCustomerRep => RepositoryContainer.Resolve<CategoryCustomerRepository>();

        ChosenCustomerCategoryRepository ChosenCustomerCategoryRep
        {
            get { return RepositoryContainer.Resolve<ChosenCustomerCategoryRepository>(); }
        }

        //ChosenCustomerCategoryItemRepository ChosenCustomerCategoryItemRep
        //{
        //    get { return RepositoryContainer.Resolve<ChosenCustomerCategoryItemRepository>(); }
        //}

        ChosenProductCategoryRepository ChosenProductCategoryRep
        {
            get { return RepositoryContainer.Resolve<ChosenProductCategoryRepository>(); }
        }

        ChosenProductRepository ChosenProductRep
        {
            get { return RepositoryContainer.Resolve<ChosenProductRepository>(); }
        }

        #region 获取首页--分类精选
        /// <summary>
        /// 获取首页--分类精选
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        public List<CustomerCategoryChosen> GetChosenCustomerCategoryList(long mid, int pi = 1, int ps = 0)
        {
            List<CustomerCategoryChosen> list = ChosenCustomerCategoryRep.GetList(mid).ToList();
            if (list != null && list.Count > 0)
            {
                var list0 = list[0].ChosenCategoryItemList;
                if (ps != 0)
                {
                    list[0].ChosenCategoryItemList = list0.Skip(ps * (pi - 1)).Take(ps).OrderBy(o => o.Rank).ToList();
                }
                foreach (CustomerCategoryChosenItem item in list0)
                {
                    item.Photo = ImageUtility.GetPhotoUrl(item.Photo);
                }
            }

            return list;
        }
        #endregion

        #region 精选分类
        /// <summary>
        /// 获取首页展示的 精选分类
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public List<CustomerCategory> GetHomeChosenList(long mallID)
        {
            List<CustomerCategory> chosenList = CategoryCustomerRep.GetChosenList(mallID, pageIndex:1,pageSize: 23).ToList();
            if (chosenList == null) { chosenList = new List<CustomerCategory>(); }

            //增加一个“全部分类”
            chosenList.Add(new CustomerCategory() { ID = -1, MallID = mallID, ChosenRank = 999, IsChosen = true, Name = "全部" });

            return chosenList;
        }
        #endregion

        #region 首页精选商品分类
        /// <summary>
        /// 首页精选商品分类
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        public List<ProductChosenCategory> GetChosenProductCategoryList(long mid)
        {
            return ChosenProductCategoryRep.GetList(mid);
        }
        #endregion

        #region 首页--精选商品
        /// <summary>
        /// 首页--精选商品 单条
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        public List<ProductChosen> GetChosenProductList(long mid, long cid, bool isMore)
        {
            return ChosenProductRep.GetList(mid, cid, isMore);
        }

        /// <summary>
        /// 首页--精选商品 多条
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        public List<ProductChosen> GetChosenProductList(long mid, IEnumerable<long> cids, bool isMore)
        {
            return ChosenProductRep.GetList(mid, cids, isMore);
        }
        #endregion

        #region 首页聚合分类 页面管理组件专专享

        /// <summary>
        /// 获取分类名称以及分类下的商品
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="cId"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public Tuple<ProductChosenCategory, List<ProductChosen>> GetChosenProducts(long mallId, long cId, int pageSize = 4, int pageIndex = 1)
        {
            var cate = ChosenProductCategoryRep.GetById(cId, mallId);
            var chosenProducts = new List<ProductChosen>();
            if (cate != null)
            {
                chosenProducts = ChosenProductRep.GetListByCId(mallId, cId, pageSize, pageIndex);
            }
            return new Tuple<ProductChosenCategory, List<ProductChosen>>(cate, chosenProducts);
        }

        /// <summary>
        /// 根据id集合获取聚合分类名称
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="ids"></param>
        /// <returns></returns>
        public List<PageCategoryBModel> GetCategoriesName(long mallId, List<long> ids)
        {
            var cateList = ChosenProductCategoryRep.GetByIds(ids, mallId);
            var data = new List<PageCategoryBModel>();
            foreach (var item in cateList)
            {
                data.Add(new PageCategoryBModel
                {
                    CategoryId = item.ID,
                    CategoryName = item.Name,
                    CategoryType = Enum.CategoryType.ComposeCategory
                });
            }
            return data;
        }
        #endregion
    }
}
