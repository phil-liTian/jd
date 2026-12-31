using ShoppingMall.Entity;
using ShoppingMall.Entity.Other;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Repository.Mongo
{
    public class UserCapLimitRepository : ShoppingMallBaseRepository_Mongo<UserCapLimit, long>
    {
        /// <summary>
        /// 原子性 操作总分佣金额
        /// </summary>
        /// <param name="id"></param>
        /// <param name="_disAmount">必须传入小于0的数字，仅用于退款时，TotalIncome扣减</param>
        /// <returns></returns>
        public UserCapLimit DeduceTotalIncome(long daID, string distributerNo, decimal disAmount)
        {
            long _disAmount = (long)(disAmount * 100);//金额转成“分”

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
