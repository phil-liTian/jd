using MongoDB.Driver;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
    public class ProductLabelActivityBusiness
    {
        #region GetInstance
        private static Lazy<ProductLabelActivityBusiness> _instance = new Lazy<ProductLabelActivityBusiness>(() => new ProductLabelActivityBusiness());

        public static ProductLabelActivityBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private ProductLabelActivityBusiness()
        { }

        ProductLabelActivityRepository labelActivityRep
        {
            get { return RepositoryContainer.Resolve<ProductLabelActivityRepository>(); }
        }

        /// <summary>
        /// 获取当前商场的标签活动
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="itemIds"></param>
        /// <returns></returns>
        public List<ProductLabelActivity> GetCurrentActivties(long mallId,List<long> itemIds) {
            var now = DateTime.Now;
            var filter = ProductLabelActivityRepository.Filter.Where(x =>
             x.Status == Mallcoo.Lib.Enum.Status.Normal &&
             x.MallId == mallId && x.StartTime <= now &&
             x.EndTime > now);
            filter = ProductLabelActivityRepository.Filter.And(filter, ProductLabelActivityRepository.Filter.AnyIn(x => x.ItemIds, itemIds));
            var project = ProductLabelActivityRepository.Projection.Include(x => x.ItemIds).Include(x=>x.LabelPhotoId);
            return labelActivityRep.GetList(filter, project);
        }
    }
}
