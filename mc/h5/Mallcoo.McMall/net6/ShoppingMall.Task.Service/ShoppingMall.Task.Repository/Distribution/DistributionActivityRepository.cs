using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
{
    public class DistributionActivityRepository : ShoppingMallBaseRepository_Mongo<DistributionActivity, long>
    {
        /// <summary>
        /// 原子性 操作总分佣金额
        /// </summary>
        /// <param name="id"></param>
        /// <param name="_disAmount"></param>
        /// <param name="totalCap"></param>
        /// <returns></returns>
        public DistributionActivity OperatingTotalIncome(long id, decimal disAmount, long totalCap)
        {
            long _disAmount = (long)(disAmount * 100);//金额转成“分”

            var filter = Filter.And(Filter.Eq(nameof(DistributionActivity.ID), id));

            if (_disAmount < 0)
            {
                filter = Filter.And(filter,
                    Filter.Gte(nameof(DistributionActivity.TotalIncome), Math.Abs(_disAmount)));
            }
            if (_disAmount > 0)
            {
                filter = Filter.And(filter,
                    Filter.Lte(nameof(DistributionActivity.TotalIncome), totalCap - _disAmount));
            }
            var update = Update.Inc(nameof(DistributionActivity.TotalIncome), _disAmount);
            return this.FindOneAndUpdate(filter, update);
        }

        /// <summary>
        /// 原子性 操作总分佣金额
        /// </summary>
        /// <param name="id"></param>
        /// <param name="_disAmount">必须传入小于0的数字，仅用于退款时，TotalIncome扣减</param>
        /// <returns></returns>
        public DistributionActivity DeduceTotalIncome(long id, decimal disAmount)
        {
            double _disAmount = Convert.ToDouble(disAmount);

            var filter = Filter.And(Filter.Eq(nameof(DistributionActivity.ID), id));

            if (_disAmount > 0)
            {
                return null;//必须传入小于0的数字，仅用于退款时，TotalIncome扣减
            }

            if (_disAmount < 0)
            {
                filter = Filter.And(filter,
                    Filter.Gte(nameof(DistributionActivity.TotalIncome), Math.Abs(_disAmount)));
            }

            var update = Update.Inc(nameof(DistributionActivity.TotalIncome), _disAmount);
            return this.FindOneAndUpdate(filter, update);
        }
    }
}
