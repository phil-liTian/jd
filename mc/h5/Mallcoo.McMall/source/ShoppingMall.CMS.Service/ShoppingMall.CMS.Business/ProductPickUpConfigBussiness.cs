using MongoDB.Driver;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
    public class ProductPickUpConfigBussiness
    {
        #region GetInstance

        private static Lazy<ProductPickUpConfigBussiness> _instance = new Lazy<ProductPickUpConfigBussiness>(() => new ProductPickUpConfigBussiness());
        public static ProductPickUpConfigBussiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion
        ProductPickUpConfigRepository  productPickUpConfigRep=> RepositoryContainer.Resolve<ProductPickUpConfigRepository>();

        /// <summary>
        /// 获取实体
        /// </summary>
        /// <param name="productID"></param>
        /// <returns></returns>
        public ProductPickUpConfig Get(long productID) {
            return productPickUpConfigRep.Get(o => o.ProductID == productID && o.Status == Mallcoo.Lib.Enum.Status.Normal);
        }
        public List<ProductPickUpConfig> GetList(IEnumerable<long> productIds)
        {
            return productPickUpConfigRep.GetList(o => productIds.Contains(o.ProductID)&& o.Status == Mallcoo.Lib.Enum.Status.Normal);
        }

        public void Add(ProductPickUpConfig m) {
            productPickUpConfigRep.InsertOne(m);
        }

        public void update(ProductPickUpConfig m) {
            productPickUpConfigRep.UpdateOne(o=>o.ID==m.ID,m);
        }

        /// <summary>
        /// 删除商品自提配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="productId"></param>
        /// <param name="userId"></param>
        /// <param name="userName"></param>
        public void DelProductConfig(long mallId, long productId,long userId,string userName) {
            productPickUpConfigRep.UpdateOne(o => o.MallID == mallId &&o.ProductID== productId &&o.Status==Mallcoo.Lib.Enum.Status.Normal, x=>x
            .Set(t=>t.Status,Mallcoo.Lib.Enum.Status.Deleted)
            .Set(t=>t.UpdateTime,DateTime.Now)
            .Set(t=>t.Updator,userName)
            .Set(t=>t.UpdatorID,userId));
        }


        /// <summary>
        /// 是否在
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="productId"></param>
        /// <returns></returns>
        public bool IsBind(long mallId, long pickUpConfigID) {
            return productPickUpConfigRep.Exists(x => x.MallID == mallId && x.StorePickUpConfigID == pickUpConfigID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
        }

        #region MyRegion
        PickUpTaskRepository pickUpTaskRep => RepositoryContainer.Resolve<PickUpTaskRepository>();

        /// <summary>
        /// 更新任务
        /// </summary>
        /// <param name="orderId"></param>
        public void UpdatePickUpTask(long orderId) {
            pickUpTaskRep.UpdateMany(x => x.OrderID == orderId && x.Status == 1, x => x.Inc(t => t.Timce, -1));
        }

        #endregion
    }
}
