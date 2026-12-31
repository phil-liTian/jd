using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Entity.ProductV2;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    public class ProductExpandRepository : ShoppingMallBaseRepository_Mongo<ProductExpand, long>
    {
      

        public void UpdateById(long productId,bool openedPreSaleCount,long preSaleCount,int startNum, bool isFullScreen, List<ThirdSku> thirdSkuList, bool openServiceLabel, List<long> serviceLabelIdList, string uName,long uid, bool isMallCoo = false)
        {
            var filter = Filter.Where(x => x.ProductId == productId);
            var update = Update.Set(t => t.OpenedPreSaleCount, openedPreSaleCount)
                   .Set(t => t.PreSaleCount, preSaleCount)
                   .Set(t => t.IsFullScreen, isFullScreen)
                   .Set(t => t.UpdateTime, DateTime.Now)
                   .Set(t => t.Updator, uName)
                   .Set(t => t.UpdatorID, uid);

            if (!isMallCoo)
            {
                update = update.Set(t => t.StartNum, startNum);
                update = update.Set(t => t.OpenServiceLabel, openServiceLabel);
                update = update.Set(t => t.ServiceLabelIdList, serviceLabelIdList);
                update = update.Set(t => t.ThirdSkuList, thirdSkuList);
            }
            this.UpdateOne(filter, update);
        }

        /// <summary>
        /// 获取商品税率相关
        /// </summary>
        /// <param name="productIds"></param>
        /// <returns></returns>
        public List<ProductExpand> GetListTax(List<long> productIds)
        {
            var filter = Filter.Where(x => productIds.Contains(x.ProductId));
            var project = Projection.Include(x => x.ProductId).Include(x => x.TaxCategoryCode).Include(x => x.Tax);
            return GetList(filter, project);
        }
    }
}
