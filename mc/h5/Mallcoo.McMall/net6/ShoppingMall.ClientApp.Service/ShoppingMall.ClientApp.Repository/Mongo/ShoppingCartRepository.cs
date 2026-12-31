using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using ShoppingMall.Repository;
using Mc.Mall.Enum;
using MongoDB.Bson;
using MongoDB.Driver.Builders;
using MongoDB.Driver;
using ShoppingMall.Enum;

namespace ShoppingMall.ClientApp.Repository
{
    /// <summary>
    /// 购物车
    /// </summary>
    public class ShoppingCartRepository : ShoppingMallBaseRepository_Mongo<ShoppingCart, long>
    {
        /// <summary>
        /// 获取当前用户的在当前商城的购物车列表
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="mallId"></param>
        /// <param name="s"></param>
        /// <returns></returns>
        public IEnumerable<ShoppingCart> GetList(long uid, long mallId, Status s = Status.Normal, CartSourceType sourceType = CartSourceType.Normal)
        {
            return base.GetList(x => x.UID == uid && x.MallID == mallId && x.Status == s && x.SourceType == sourceType);
        }

        /// <summary>
        /// 获取指定商户下的购物车数据
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="mallId"></param>
        /// <param name="shopId"></param>
        /// <param name="s"></param>
        /// <returns></returns>
        public IEnumerable<ShoppingCart> GetList(long uid, long mallId, long shopId, Status s = Status.Normal, CartSourceType sourceType = CartSourceType.Normal)
        {
            return base.GetList(x => x.UID == uid && x.MallID == mallId && x.ShopID == shopId && x.SourceType == sourceType && x.Status == s, readPreference: ReadPreference.PrimaryPreferred);
        }
        /// <summary>
        /// 获取购物车商品数量
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public long ItemCount(long uid, long mallId, Status s = Status.Normal, CartSourceType sourceType = CartSourceType.Normal)
        {
            var filter = Filter.Where(x => x.UID == uid && x.MallID == mallId && x.Status == s && x.SourceType == sourceType);
            var projection = Projection.Include(x => x.Quantity);
            List<ShoppingCart> scList = base.GetList(filter, projection, limit: 999);
            //List<ShoppingCart> scList = base.GetList(x => x.UID == uid && x.MallID == mallId && x.Status == s && x.SourceType == sourceType).ToList();
            long count = 0;
            //将购物车中所有商品的数量加起来则为购物车的商品总数量
            foreach (var model in scList)
            {
                count += model.Quantity;
            }
            return count;
        }

        /// <summary>
        /// 获取指定的购物车对象
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="uid">用户Id</param>
        /// <param name="id">购物车Id</param>
        /// <returns></returns>
        public ShoppingCart Get(long mallID, long uid, long id)
        {
            return base.Get(x => x.ID == id && x.MallID == mallID && x.UID == uid);
        }

        /// <summary>
        /// 更新数量
        /// </summary>
        /// <param name="uid">用户Id</param>
        /// <param name="id">主键</param>
        /// <param name="quantity">商品数量</param>
        public void UpdateQuantity(long uid, long id, int quantity)
        {
            //base.Update(x => x.ID == id && x.UID == uid, a => MongoDB.Driver.Builders.Update.Set("Quantity", quantity));

            base.UpdateOne(x => x.ID == id && x.UID == uid, c => c.Set(x => x.Quantity, quantity));
        }

        /// <summary>
        /// 更新数量
        /// </summary>
        /// <param name="uid">用户Id</param>
        /// <param name="propertyValueIds">规格值ids</param>
        /// <param name="productId">商品Id</param>
        /// <param name="mallId">商场id</param>
        /// <param name="increment">增量值</param>
        /// <param name="backupfield1">备用字段1</param>
        /// <param name="backupfield2">备用字段2</param>
        /// <returns></returns>
        public ShoppingCart FindAndModifyForUpdateQuantity(long uid, string propertyValueIds, long productId, long mallId, int increment, string backupfield1, string backupfield2, string distributerNo, long daid, string channelCode = "", CartSourceType sourceType = CartSourceType.Normal)
        {
            ShoppingCart model = base.Get(x => x.UID == uid && x.PropertyValueIds == propertyValueIds && x.ProductID == productId && x.MallID == mallId && x.Status == Status.Normal);
            if (model != null)
            {
                //base.Update(x => x.ID == model.ID, a => MongoDB.Driver.Builders.Update.Inc("Quantity", increment));
                //base.UpdateOne(x => x.ID == model.ID, a => a.Inc(x => x.Quantity, increment));

                var filter = Filter.Where(x => x.ID == model.ID);
                var update = Update.Inc(x => x.Quantity, increment)
                    .Set(x => x.BackupField1, backupfield1)
                    .Set(x => x.BackupField2, backupfield2)
                     .Set(x => x.DistributerNo, distributerNo)
                      .Set(x => x.DAID, daid)
                      .Set(x => x.ChannelType, Enum.ChannelTypeEnum.DGP)
                      .Set(x => x.SourceType, sourceType)
                      .Set(x => x.ChannelCode, channelCode);
                base.UpdateOne(filter, update);
            }
            /*
             * 不用FindAndModify的原因为：
             * 2016-07-29T05:13:01.139+0800 [conn3970149] warning: ClientCursor::staticYield can't unlock b/c of recursive lock ns:  top: { opid: 1659428324, active: true, secs_running: 0, microsecs_runni
            ng: 387, op: "query", ns: "MallcooShoppingMall", query: { findAndModify: "ShoppingCart", query: { UID: 3316949, PropertyValueIds: "732,735", ProductID: 695, MallID: 103, Status: 1 }, sort:
            {}, update: { $inc: { Quantity: 1 } }, new: true, upsert: false }, client: "10.116.207.112:53364", desc: "conn3970149", threadId: "0x7fa0593c4700", connectionId: 3970149, locks: { ^: "w", ^
             MallcooShoppingMall: "W" }, waitingForLock: false, numYields: 0, lockStats: { timeLockedMicros: {}, timeAcquiringMicros: { r: 0, w: 6 } } }
             */
            //ShoppingCart model = base.FindAndModify(x => x.UID == uid && x.PropertyValueIds == propertyValueIds && x.ProductID == productId && x.MallID == mallId && x.Status == Status.Normal, MongoDB.Driver.Builders.Update.Inc("Quantity", increment));
            return model;
        }

        #region 修改购物车中选中商品的选择规格
        /// <summary>
        /// 修改购物车中选中商品的选择规格
        /// </summary>
        /// <param name="shoppingCart"></param>
        public void UpdateProperty(ShoppingCart shoppingCart)
        {
            var filter = Filter.Where(x => x.ID == shoppingCart.ID && x.MallID == shoppingCart.MallID && x.ShopID == shoppingCart.ShopID
            && x.UID == shoppingCart.UID && x.ProductID == shoppingCart.ProductID);
            var update = Update.Set(x => x.PropertyIds, shoppingCart.PropertyIds)
                               .Set(x => x.PropertyNames, shoppingCart.PropertyNames)
                               .Set(x => x.PropertyValueIds, shoppingCart.PropertyValueIds)
                               .Set(x => x.PropertyValueNames, shoppingCart.PropertyValueNames)
                               .Set(x => x.Quantity, shoppingCart.Quantity)
                               .Set(x => x.DAID, shoppingCart.DAID)
                               .Set(x => x.DistributerNo, shoppingCart.DistributerNo);

            base.UpdateOne(filter: filter, update: update);
        }
        #endregion

        /// <summary>
        /// 更新状态
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public void UpdateStatus(long uid, List<long> ids)
        {
            //base.Update(x => ids.Contains(x.ID) && x.UID == uid, a => MongoDB.Driver.Builders.Update.Set("Status", Status.Deleted), MongoDB.Driver.UpdateFlags.Multi);

            base.UpdateMany(x => ids.Contains(x.ID) && x.UID == uid, a => a.Set(x => x.Status, Status.Deleted));
        }

        /// <summary>
        /// 添加一个商品到购物车中
        /// </summary>
        /// <param name="model">购物车对象</param>
        /// <returns></returns>
        public ShoppingCart AddShoppingCart(ShoppingCart model)
        {
            base.Insert(model);
            if (model.ID > 0)
            {
                return model;
            }
            else
            {
                return null;
            }
        }



        /// <summary>
        /// 更新数量
        /// </summary>
        /// <param name="uid">用户Id</param>
        /// <param name="id">主键</param>
        /// <param name="quantity">商品数量</param>
        public ShoppingCart UpdateQty(long mallId, long uid, long id, int quantity)
        {
            var filter = Filter.Where(x => x.MallID == mallId && x.UID == uid && x.ID == id);
            if (quantity < 0)
            {
                filter = Filter.And(filter, Filter.Where(x => x.Quantity >= -quantity));
            }
            var update = Update.Set(x => x.UpdateTime, DateTime.Now).Inc(x => x.Quantity, quantity);

            return base.FindOneAndUpdate(filter, update);
        }
    }
}
