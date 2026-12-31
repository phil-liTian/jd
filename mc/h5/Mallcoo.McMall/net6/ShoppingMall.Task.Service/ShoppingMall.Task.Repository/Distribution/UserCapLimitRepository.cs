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
    public class UserCapLimitRepository : ShoppingMallBaseRepository_Mongo<UserCapLimit, long>
    {
        /// <summary>
        /// 原子性 操作总分佣金额
        /// </summary>
        /// <param name="id"></param>
        /// <param name="_disAmount"></param>
        /// <param name="totalCap"></param>
        /// <returns></returns>
        public UserCapLimit OperatingTotalIncome(long daID,string distributerNo, decimal disAmount, long totalUserCap)
        {
            long _disAmount = (long)(disAmount * 100);//金额转成“分”

            //新增
            var usreCapLimit = Get(x => x.DAID == daID && x.DistributerNo == distributerNo);
            if (usreCapLimit == null)
            {
                if (_disAmount <= totalUserCap)
                {
                    usreCapLimit = new UserCapLimit()
                    {
                        DAID = daID,
                        DistributerNo = distributerNo,
                        TotalIncome = _disAmount,
                    };
                    Insert(usreCapLimit);
                }

                return usreCapLimit;
            }

            //原子更新
            var filter = Filter.And(Filter.Eq(nameof(UserCapLimit.DAID), daID),Filter.Eq(nameof(UserCapLimit.DistributerNo), distributerNo));

            if (_disAmount < 0)
            {
                filter = Filter.And(filter,
                    Filter.Gte(nameof(UserCapLimit.TotalIncome), Math.Abs(_disAmount)));
            }
            if (_disAmount > 0)
            {
                filter = Filter.And(filter,
                    Filter.Lte(nameof(UserCapLimit.TotalIncome), totalUserCap - _disAmount));
            }
            var update = Update.Inc(nameof(UserCapLimit.TotalIncome), _disAmount);
            return this.FindOneAndUpdate(filter, update);
        }

        /// <summary>
        /// 原子性 操作总分佣金额
        /// </summary>
        /// <param name="id"></param>
        /// <param name="_disAmount">必须传入小于0的数字，仅用于退款时，TotalIncome扣减</param>
        /// <returns></returns>
        public UserCapLimit DeduceTotalIncome(long daID, string distributerNo, decimal disAmount)
        {
            double _disAmount = Convert.ToDouble(disAmount);

            //原子更新
            var filter = Filter.And(Filter.Eq(nameof(UserCapLimit.DAID), daID), Filter.Eq(nameof(UserCapLimit.DistributerNo), distributerNo));

            if (_disAmount > 0)
            {
                return null;
            }

            if (_disAmount < 0)
            {
                filter = Filter.And(filter,
                    Filter.Gte(nameof(UserCapLimit.TotalIncome), Math.Abs(_disAmount)));
            }

            var update = Update.Inc(nameof(UserCapLimit.TotalIncome), _disAmount);
            return this.FindOneAndUpdate(filter, update);
        }
    }
}
