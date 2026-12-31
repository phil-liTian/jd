using ShoppingMall.Entity;
using ShoppingMall.Repository;
using ShoppingMall.Service.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMallService.Business.Category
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

        #region 仓储
        CategoryCustomerRepository categoryCustomerRep => RepositoryContainer.Resolve<CategoryCustomerRepository>();
        #endregion

        /// <summary>
        /// 获取第一级分类接口
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public List<CustomerCategory> GetParentCategoryList(long mallId)
        {
            return categoryCustomerRep.GetParentCategoryList(mallId);
        }

        /// <summary>
        /// 获取第二级分类接口
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="parentId"></param>
        /// <returns></returns>
        public List<CustomerCategory> GetChildrenCategoryList(long mallId, long parentId)
        {
            return categoryCustomerRep.GetChildrenCategoryList(mallId, parentId);
        }
    }
}
