using ShoppingMall.Entity.Record;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Repository.Mongo
{
    public class UserGetProductRecordRepository : ShoppingMallBaseRepository_Mongo<UserGetProductRecord, string>
    {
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
