using ShoppingMall.Entity.Record;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo
{
    /// <summary>
    /// 用户购买过的商品数量记录仓储
    /// </summary>
    public class UserGetProductRecordRepository : ShoppingMallBaseRepository_Mongo<UserGetProductRecord, string>
    {
        #region 更新用户购买商品数量限购操作(+count操作)

        /// <summary>
        /// 更新用户领取数量(+1操作)
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="productID">商品ID</param>
        /// <param name="count">购买数量（正整数）</param>
        public void QtyLimitUpdateCount(long mallID, long userID, long productID, int count)
        {
            //获取该用户当前商品的累计购买数量
            UserGetProductRecord ugpR = GetByProduct(mallID, userID, productID);

            #region 1. 当不存在该商品的购买记录时，则新增一条
            if (ugpR == null)
            {
                ugpR = new UserGetProductRecord()
                {
                    MallID = mallID,
                    UserID = userID,
                    ProductID = productID,
                    Count = count
                };
                Insert(ugpR);
                return;
            }
            #endregion

            #region 2. 当存在购买记录时，则累积商品购买数量
            var update = Update.Inc(x => x.Count, count);
            var updateFilter = Filter.Where(x => x.ID == ugpR.ID);
            UpdateOne(updateFilter, update);
            #endregion
        }
        #endregion

        #region 检查用户对于商品购买的限购数量
        /// <summary>
        /// 检查用户对于商品购买的限购数量
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="productID">商品ID</param>
        /// <param name="count">购买数量（正整数）</param>
        /// <param name="qtyLimit">限购数量</param>
        /// <param name="hasQtyLimit">商品是否开启了限购</param>
        public Tuple<bool,int> QtyLimitCheck(long mallID, long userID, long productID, int count, int qtyLimit, bool hasQtyLimit)
        {
            //商品限购且购买数量大于商品的限购数量
            if (hasQtyLimit && count > qtyLimit)
            {
                return new Tuple<bool, int>(false,0);
            }

            //获取该用户当前商品的累计购买数量
            UserGetProductRecord ugpR = GetByProduct(mallID, userID, productID)??new UserGetProductRecord();

            #region 当存在时，则看是否触发限购
            //商品开启限购，且目前购买商品数量加累计购买的超过限购数量
            if (ugpR != null && hasQtyLimit && (ugpR.Count + count) > qtyLimit)
            {
                return new Tuple<bool, int>(false, 0); 
            }
            #endregion

            return new Tuple<bool, int>(true, qtyLimit-ugpR?.Count??0) ;
        }

        /// <summary>
        /// 获取该用户当前商品的累计购买数量
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="productID">商品ID</param>
        /// <returns></returns>
        public UserGetProductRecord GetByProduct(long mallID, long userID, long productID)
        {
            //获取该用户当前商品的累计购买数量
            var filter = Filter.Where(x => x.MallID == mallID && x.UserID == userID && x.ProductID == productID);
            return Get(filter, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
        }
        #endregion

        #region 还原用户领取数量（-count操作）
        /// <summary>
        /// 还原用户领取数量（-count操作）
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="productID">商品ID</param>
        /// <param name="count">购买数量（正整数）</param>
        public void QtyLimitUpdateCountReset(long mallID, long userID, long productID, int count)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.UserID == userID && x.ProductID == productID && x.Count > 0);
            var update = Update.Inc(x => x.Count, -count);
            UpdateOne(filter, update);
        }
        #endregion
    }
}
