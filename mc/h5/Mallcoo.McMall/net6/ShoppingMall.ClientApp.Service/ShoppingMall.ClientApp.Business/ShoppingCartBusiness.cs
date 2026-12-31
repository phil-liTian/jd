using Mc.Mall.Enum;
using MongoDB.Driver;
using Org.BouncyCastle.Crypto;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
    /// <summary>
    /// 购物车
    /// </summary>
    public class ShoppingCartBusiness
    {
        #region GetInstance
        private static Lazy<ShoppingCartBusiness> _instance = new Lazy<ShoppingCartBusiness>(() => new ShoppingCartBusiness());

        public static ShoppingCartBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion
        private ShoppingCartBusiness()
        { }
        ShoppingCartRepository ShoppingCartRep
        {
            get { return RepositoryContainer.Resolve<ShoppingCartRepository>(); }
        }

        /// <summary>
        /// 获取当前用户的在当前商城的购物车列表
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="mallId"></param>
        /// <param name="s"></param>
        /// <returns></returns>
        public List<ShoppingCart> GetList(long uid, long mid, Status s = Status.Normal, CartSourceType sourceType = CartSourceType.Normal)
        {
            return ShoppingCartRep.GetList(uid, mid, s,sourceType).ToList();
        }

        /// <summary>
        /// 获取指定商户下的购物车数据
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="mid"></param>
        /// <param name="shopId"></param>
        /// <param name="s"></param>
        /// <returns></returns>
        public List<ShoppingCart> GetList(long uid, long mid, long shopId, Status s = Status.Normal, CartSourceType sourceType = CartSourceType.Normal)
        {
            return ShoppingCartRep.GetList(uid, mid, shopId, s, sourceType: sourceType).ToList();
        }

        /// <summary>
        /// 根据用户、商品ID 及 商品属性 获取该用户在该商品下单的购物车列表
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="mid"></param>
        /// <param name="productId"></param>
        /// <param name="propertyValueIds">规格属性ids</param>
        /// <param name="s"></param>
        /// <returns></returns>
        public int GetListCountByWhere(long uid, long mid, long productId, string propertyValueIds, Status s = Status.Normal, CartSourceType? sourceType = null)
        {
            int count = 0;
            var filter = ShoppingCartRepository.Filter.Where(x => x.UID == uid && x.MallID == mid && x.ProductID == productId &&
                    x.PropertyValueIds == propertyValueIds && x.Status == s);
            if (sourceType.HasValue)
            {
                filter &= ShoppingCartRepository.Filter.Where(x => x.SourceType == sourceType.Value);
            }
            List<ShoppingCart> list = ShoppingCartRep.GetList(filter).ToList();
            if (list != null && list.Count > 0)
            {
                count = list[0].Quantity;
            }
            return count;
        }
        /// <summary>
        /// 根据用户、商品ID 及 商品Id 获取该用户在该商品下单的购物车列表
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="mid"></param>
        /// <param name="productId"></param>
        /// <param name="propertyValueIds">规格属性ids</param>
        /// <param name="s"></param>
        /// <returns></returns>
        public int GetListCountByPID(long uid, long mid, long productId, Status s = Status.Normal)
        {
            int count = 0;
            List<ShoppingCart> list = ShoppingCartRep.GetList(x => x.UID == uid && x.MallID == mid && x.ProductID == productId && x.Status == s);
            if (list != null && list.Count > 0)
            {
                count = list.Sum(o => o.Quantity);
            }
            return count;
        }
        /// <summary>
        /// 根据 用户、商品ID 及 商品属性 获取该用户在该商品下单的购物车列表
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="mid"></param>
        /// <param name="ignoreId">剔除掉的购物车ID，一般指当前操作的购物车</param>
        /// <param name="productId"></param>
        /// <param name="propertyValueIds"></param>
        /// <param name="s"></param>
        /// <returns></returns>
        public List<ShoppingCart> GetExistingShoppingCart(long uid, long mid, long ignoreId, long productId, string propertyValueIds, Status s = Status.Normal)
        {
            List<ShoppingCart> list = ShoppingCartRep.GetList(x => x.UID == uid && x.MallID == mid && x.ID != ignoreId && x.ProductID == productId &&
             x.PropertyValueIds == propertyValueIds && x.Status == s).ToList();

            return list;
        }

        /// <summary>
        /// 根据用户、商品ID获取该用户在该商场下的商品数量
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="mid"></param>
        /// <param name="productId"></param>
        /// <returns></returns>
        public int CountByUserOfProductId(long uid, long mid, long productId)
        {
            int count = 0;
            List<ShoppingCart> list = ShoppingCartRep.GetList(x => x.UID == uid && x.MallID == mid && x.ProductID == productId && x.Status == Status.Normal).ToList();
            if (list != null && list.Count > 0)
            {
                count = list.Sum(x => x.Quantity);
            }
            return count;
        }

        /// <summary>
        /// 获取购物车商品数量
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public long ItemCount(long uid, long mid, Status s = Status.Normal, CartSourceType sourceType = CartSourceType.Normal)
        {
            return ShoppingCartRep.ItemCount(uid, mid, s, sourceType: sourceType);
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
            return ShoppingCartRep.Get(mallID, uid, id);
        }

        /// <summary>
        /// 更新数量
        /// </summary>
        /// <param name="uid">用户Id</param>
        /// <param name="id">主键</param>
        /// <param name="quantity">数量</param>
        public Result UpdateQuantity(long uid, long id, int quantity)
        {
            Result result = new Result();
            ShoppingCartRep.UpdateQuantity(uid, id, quantity);
            return result;
        }


        #region 修改购物车中选中商品的选择规格
        /// <summary>
        /// 修改购物车中选中商品的选择规格
        /// </summary>
        /// <param name="shoppingCart"></param>
        public void UpdateProperty(ShoppingCart shoppingCart)
        {
            ShoppingCartRep.UpdateProperty(shoppingCart);
        }
        #endregion

        /// <summary>
        /// 更新数量
        /// </summary>
        /// <param name="uid">用户Id</param>
        /// <param name="propertyValueIds">规格值ids</param>
        /// <param name="productId">商品Id</param>
        /// <param name="mid">商场id</param>
        /// <param name="increment">增量值</param>
        /// <param name="backupfield1">备用字段1</param>
        /// <returns></returns>
        public ShoppingCart FindAndModifyForUpdateQuantity(long uid, string propertyValueIds, long productId, long mid, int increment, string backupfield1, string backupfield2, string distributerNo = null, long daid = 0, string channelCode = "", CartSourceType sourceType = CartSourceType.Normal)
        {
            return ShoppingCartRep.FindAndModifyForUpdateQuantity(uid, propertyValueIds, productId, mid, increment, backupfield1, backupfield2, distributerNo, daid, channelCode, sourceType);
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public Result UpdateStatus(long uid, List<long> ids)
        {
            Result result = new Result();
            ShoppingCartRep.UpdateStatus(uid, ids);
            return result;
        }

        /// <summary>
        /// 添加一个商品到购物车中
        /// </summary>
        /// <param name="model">购物车对象</param>
        /// <returns></returns>
        public Result AddShoppingCart(ShoppingCart model)
        {
            Result<ShoppingCart> result = new Result<ShoppingCart>();
            result.Data = ShoppingCartRep.AddShoppingCart(model);
            return result;
        }

        /// <summary>
        /// 清除商户下所有购物车记录
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        public void ClearAll(long uid, long mallID, long shopID, CartSourceType sourceType = CartSourceType.Normal)
        {
            ShoppingCartRep.UpdateMany(x => x.UID == uid && x.MallID == mallID && x.ShopID == shopID && x.SourceType == sourceType, x => x
            .Set(t => t.Status, Status.Deleted)
            .Set(t => t.UpdateTime, DateTime.Now)
            .Set(t => t.UpdatorID, uid)
            .Set(t => t.Updator, uid.ToString()));
        }

        /// <summary>
        /// 更新数量
        /// </summary>
        /// <param name="uid">用户Id</param>
        /// <param name="id">主键</param>
        /// <param name="quantity">数量</param>
        public ShoppingCart UpdateQty(long mallId, long uid, long id, int quantity)
        {
            return ShoppingCartRep.UpdateQty(mallId, uid, id, quantity);
        }

        /// <summary>
        /// 同步集团ID批量删除
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="groupID"></param>
        public void DeleteByGroupID(long mallID,long userID, long groupID)
        {
            ShoppingCartRep.UpdateMany(x=>x.MallID==mallID&& x.GroupID==groupID &&x.UID==userID && x.Status!=Status.Deleted, a => a.Set(x => x.Status, Status.Deleted));
        }
    }
}
