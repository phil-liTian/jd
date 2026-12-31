using MongoDB.Driver;
using ShoppingMall.Entity.Record;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    /// <summary>
    /// 用户购买过的商品数量记录仓储
    /// </summary>
    public class UserGetProductRecordRepository : ShoppingMallBaseRepository_Mongo<UserGetProductRecord, string>
    {
        #region 更新用户购买商品数量限购操作(仅做Flush数据用)

        /// <summary>
        /// 更新用户购买商品数量限购操作(Flush数据)
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="productID">商品ID</param>
        /// <param name="count">购买数量（正整数）</param>
        /// <param name="qtyLimit">限购数量</param>
        /// <param name="hasQtyLimit">商品是否开启了限购</param>
        /// <returns></returns>
        public void QtyLimitUpdateCount(long mallID, long userID, long productID, int count)
        {
            //获取该用户当前商品的累计购买数量
            var filter = Filter.Where(x => x.MallID == mallID && x.UserID == userID && x.ProductID == productID);
            UserGetProductRecord ugpR = Get(filter, readPreference: ReadPreference.PrimaryPreferred);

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
            UpdateOne(filter, update);
            #endregion
        }
        #endregion
    }
}
