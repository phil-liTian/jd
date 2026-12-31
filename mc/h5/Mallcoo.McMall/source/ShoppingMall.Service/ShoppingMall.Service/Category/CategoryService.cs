using MongoDB.Driver;
using MongoDB.Repository;
using ShoppingMall.ContractModel;
using ShoppingMall.Entity;
using ShoppingMall.Service.Repository;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service
{
    public class CategoryService
    {

        #region GetInstance
        private static Lazy<CategoryService> _lazy = new Lazy<CategoryService>(() => { return new CategoryService(); });
        public static CategoryService GetInstance
        {
            get { return _lazy.Value; }
        }
        private CategoryService() { }
        #endregion

        /// <summary>
        ///精选分类 -  仓储
        /// </summary>
        CategoryCustomerRepository categoryCustomerRep => RepositoryContainer.Resolve<CategoryCustomerRepository>();



        /// <summary>
        /// 获取商场的聚合分类
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public List<CategoryCustomerModel> GetCustomerCategory(long mallId)
        {
            var project = CategoryCustomerRepository.Projection.Include(x => x.ID).Include(x => x.Name);
            var filter = CategoryCustomerRepository.Filter.Where(x => x.MallID == mallId && x.Status == Mallcoo.Lib.Enum.Status.Normal && x.IsChosen);
            var sort = CategoryCustomerRepository.Sort.Ascending(x => x.ID);
            var list = categoryCustomerRep.GetList(filter, project, sort);
            return ModelConverter.ConvertObject<List<CustomerCategory>, List<CategoryCustomerModel>>(list);

        }
    }
}
