using ShoppingMall.Entity.Record;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.General.GeneralRepository
{
    /// <summary>
    /// 周期性限购记录
    /// </summary>
   public class UserGetProductRecordForPeriodRepository :ShoppingMallBaseRepository_Mongo<UserGetProductRecordForPeriod, string>
    {
        /// <summary>      
        /// 还原用户购买数量       
        /// </summary>      
        /// <param name="mallID"></param>       
        /// <param name="userID"></param>  
        /// <param name="productID"></param>     
        /// <param name="count"></param>      
        /// <param name="time"></param>     
        /// <param name="periodType"></param>      
        public void QtyLimitUpdateCountReset(long mallID, long userID, long productID, int count, int time, PeriodLimitTypeEnum periodType)
        {
            var filter = Filter.Where(x => x.UnitID == (mallID + "_" + userID + "_" + productID + "_" + ((int)periodType)) + "_" + time);
            var update = Update.Inc(x => x.Count, -count);
            UpdateOne(filter, update);
        }
    }
}
