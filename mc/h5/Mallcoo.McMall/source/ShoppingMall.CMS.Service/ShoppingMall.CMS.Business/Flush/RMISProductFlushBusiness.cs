using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.Flush
{
    public class RMISProductFlushBusiness
    {
        #region GetInstance
        private static Lazy<RMISProductFlushBusiness> _lazy = new Lazy<RMISProductFlushBusiness>(() => { return new RMISProductFlushBusiness(); });
        public static RMISProductFlushBusiness GetInstance => _lazy.Value;
        private RMISProductFlushBusiness() { }
        #endregion

        private RMISSyncTaskRepository RMISSyncTaskRep => RepositoryContainer.Resolve<RMISSyncTaskRepository>();

        /// <summary>
        /// 昂捷商品老数据商品 修改 
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="excludeShopIds"></param>
        /// <param name="channelId"></param>
        public void Flush(long mallId, List<long> excludeShopIds, List<long> includeShopIds, long channelId)
        {
            List<Product> products = new List<Product>();
            List<RMISSyncTask> taskList = new List<RMISSyncTask>();
            using (UnitOfWork work = new UnitOfWork())
            {
               var productsQuerybale = work.ProductRep.GetList(x => x.MallID == mallId && !excludeShopIds.Contains(x.ShopID) && x.Status != Mallcoo.Lib.Enum.Status.Deleted && x.ProductPrepaidType == Enum.ProductPrepaidType.Common &&x.ProductSource3TP!=Enum.ProductSource3TP.RMIS);
                if (includeShopIds.Count > 0) {
                    productsQuerybale = productsQuerybale.Where(x => includeShopIds.Contains(x.ShopID));
                }
                products = productsQuerybale.ToList();
                foreach (var product in products)
                {
                    product.ChannelID = channelId;
                    product.ProductSource3TP = Enum.ProductSource3TP.RMIS;
                    product.UpdateTime = DateTime.Now;
                    product.Updator = "系统更新";
                    product.UpdatorID = 0;
                    work.ProductRep.Update(product);
                    taskList.Add(new RMISSyncTask
                    {
                        MallID=mallId,
                        ProductID=product.ID,
                    });
                }
                work.Save();
            }

            if (taskList.Count > 0) {
                RMISSyncTaskRep.InsertBatch(taskList);
            }
        }
    }
}
