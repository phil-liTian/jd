using MongoDB.Driver;
using ShoppingMall.Entity.PointsCash;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo
{
    /// <summary>
    /// 积分抵现记录
    /// </summary>
    public class PointsCashUserRecordRepository : ShoppingMallBaseRepository_Mongo<PointsCashUserRecord, long>
    {

        /// <summary>
        /// 获取日期的使用次数 与 已使用的优惠金额
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="actId"></param>
        /// <param name="userId"></param>
        /// <param name="dateStr"></param>
        /// <returns></returns>
        public Tuple<long, decimal> GetByDate(long mallId, long actId, long userId, string dateStr)
        {
            var filter = Filter.Where(x => x.MallID == mallId && x.PointsCashActID == actId && x.UserID == userId && x.DateStr == dateStr & x.Status == Mc.Mall.Enum.Status.Normal);
            var project = Projection.Include(x => x.UseDiscount).Include(x => x.RemainDiscount);
            var count = this.Count(filter);
            var discount = this.GetList(filter, project).Sum(x => x.RemainDiscount);
            return new Tuple<long, decimal>(count, Convert.ToDecimal(discount) / 100);
        }

        /// <summary>
        /// 获取活动的使用次数 与 已使用的优惠金额
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="actId"></param>
        /// <param name="userId"></param>
        /// <param name="dateStr"></param>
        /// <returns></returns>
        public Tuple<long, decimal> GetByActId(long mallId, long actId, long userId)
        {
            var filter = Filter.Where(x => x.MallID == mallId && x.PointsCashActID == actId && x.UserID == userId && x.Status == Mc.Mall.Enum.Status.Normal);
            var project = Projection.Include(x => x.UseDiscount).Include(x => x.RemainDiscount);
            var count = this.Count(filter);
            var discount = this.GetList(filter, project).Sum(x => x.RemainDiscount);
            return new Tuple<long, decimal>(count, Convert.ToDecimal(discount) / 100);
        }

    }
}
