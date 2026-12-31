using MongoDB.Driver;
using ShoppingMall.Entity;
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
      

        public void UpdateById(long productId,ProductExpand expand, string uName,long uid, bool isMallCoo = false)
        {
            var filter = Filter.Where(x => x.ProductId == productId);
            var update = Update.Set(t => t.OpenedPreSaleCount, expand.OpenedPreSaleCount)
                   .Set(t => t.PreSaleCount, expand.PreSaleCount)
                   .Set(t => t.IsFullScreen, expand.IsFullScreen)
                   .Set(t => t.UpdateTime, DateTime.Now)
                   .Set(t => t.Updator, uName)
                   .Set(t => t.UpdatorID, uid);

            if (!isMallCoo)
            {
                update = update.Set(t => t.StartNum, expand.StartNum);
                update = update.Set(t => t.CloseShare, expand.CloseShare);
                update = update.Set(t => t.OnlyLiveBroadcast, expand.OnlyLiveBroadcast);
                update = update.Set(t => t.OpenServiceLabel, expand.OpenServiceLabel);
                update = update.Set(t => t.ServiceLabelIdList, expand.ServiceLabelIdList);
                update = update.Set(t => t.ThirdSkuList, expand.ThirdSkuList);
                update = update.Set(t => t.TiktokProductType, expand.TiktokProductType);
                update = update.Set(t => t.TiktokSettleType, expand.TiktokSettleType);
                update = update.Set(t => t.RechargeAccountTypeList, expand.RechargeAccountTypeList);
                update = update.Set(t => t.TiktokCodeTimeType, expand.TiktokCodeTimeType);
                update = update.Set(t => t.TiktokCodeValidDay, expand.TiktokCodeValidDay);
                update = update.Set(t => t.TiktokCodeSTime, expand.TiktokCodeSTime);
                update = update.Set(t => t.TiktokCodeETime, expand.TiktokCodeETime);
                update = update.Set(t => t.TiktokShopIdList, expand.TiktokShopIdList);
                update = update.Set(t => t.TiktokShopList, expand.TiktokShopList);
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
