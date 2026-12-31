using ShoppingMall.Entity.Record;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo
{
    public class UserGetProductRecordForPeriodRepository : ShoppingMallBaseRepository_Mongo<UserGetProductRecordForPeriod, string>
    {
        /// <summary>
        /// 更新周期性限购记录
        /// </summary>
        /// <param name="param"></param>
        public void QtyLimitUpdateCount(UserGetProductRecordForPeriod param) {
            param.ToSetUnitID();
            var info = base.Get(o => o.UnitID ==param.UnitID,readPreference:MongoDB.Driver.ReadPreference.PrimaryPreferred);
            //新增
            if (info == null)
            {
                param.ToSetUnitID();
                base.Insert(param);
            }
            ///修改
            else {
                var update = Update.Inc(x => x.Count, param.Count);
                var updateFilter = Filter.Where(x => x.ID == info.ID);
                UpdateOne(updateFilter, update);
            }
        }

       /// <summary>
       /// 检查是否超过限制
       /// </summary>
       /// <param name="mallID"></param>
       /// <param name="userID"></param>
       /// <param name="productID"></param>
       /// <param name="time"></param>
       /// <param name="count"></param>
       /// <param name="qtyLimit"></param>
       /// <param name="periodType"></param>
       /// <returns></returns>
        public Tuple<bool,int> QtyLimitCheck(long mallID, long userID, long productID,int count,int qtyLimit, int time, PeriodLimitTypeEnum periodType)
        {
            if (count > qtyLimit) {
                return new Tuple<bool, int>(false,0);
            }
            UserGetProductRecordForPeriod ugpRp = GetByProduct(mallID,userID, productID, time, periodType)??new UserGetProductRecordForPeriod();
            if (ugpRp.Count + count > qtyLimit) {
                return new Tuple<bool, int>(false, 0);
            }
            return new Tuple<bool, int>(true, qtyLimit- ugpRp.Count);
        }



        /// <summary>
        /// 获取该用户当前商品的累计购买数量
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="productID">商品ID</param>
        /// <returns></returns>
        public UserGetProductRecordForPeriod GetByProduct(long mallID, long userID, long productID, int time, PeriodLimitTypeEnum periodType)
        {
            //获取该用户当前商品的累计购买数量
            var filter = Filter.Where(x => x.UnitID == (mallID+"_"+userID+"_"+ productID+"_"+((int)periodType))+"_"+time);
            return Get(filter, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
        }

        /// <summary>
        /// 还原用户购买数量
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="productID"></param>
        /// <param name="count"></param>
        /// <param name="time"></param>
        /// <param name="periodType"></param>
        public void QtyLimitUpdateCountReset(long mallID, long userID, long productID, int count, int time, PeriodLimitTypeEnum periodType) {
            var filter = Filter.Where(x => x.UnitID == (mallID + "_" + userID + "_" + productID + "_" + ((int)periodType)) + "_" + time);
            var update = Update.Inc(x => x.Count, -count);
            UpdateOne(filter, update);
        }
    }
}
