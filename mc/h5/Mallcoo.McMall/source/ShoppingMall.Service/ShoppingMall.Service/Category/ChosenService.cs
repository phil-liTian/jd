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
    public class ChosenService
    {

        #region GetInstance
        private static Lazy<ChosenService> _lazy = new Lazy<ChosenService>(() => { return new ChosenService(); });
        public static ChosenService GetInstance
        {
            get { return _lazy.Value; }
        }
        private ChosenService() { }
        #endregion

        /// <summary>
        /// 聚合分类 -  仓储
        /// </summary>
        ChosenProductCategoryRepository chosenProductCategoryRep => RepositoryContainer.Resolve<ChosenProductCategoryRepository>();

        /// <summary>
        /// 获取商场的聚合分类
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public List<ProductChosenModel> GetProductChosenCategory(long mallId)
        {
            var project = ChosenProductCategoryRepository.Projection.Include(x => x.ID).Include(x => x.Name);
            var filter = ChosenProductCategoryRepository.Filter.Where(x => x.MallID == mallId && x.Status == Mallcoo.Lib.Enum.Status.Normal&&x.IsDisplayOnIndex);
            var sort = ChosenProductCategoryRepository.Sort.Ascending(x => x.CreateTime);
            var list = chosenProductCategoryRep.GetList(filter, project, sort);
            return ModelConverter.ConvertObject<List<ProductChosenCategory>, List<ProductChosenModel>>(list);

        }
    }
}
