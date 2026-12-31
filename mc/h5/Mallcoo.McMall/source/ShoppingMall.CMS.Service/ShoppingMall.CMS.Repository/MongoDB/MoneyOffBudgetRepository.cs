using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    /// <summary>
    /// 满减单商户预算
    /// </summary>
    public class MoneyOffBudgetRepository : ShoppingMallBaseRepository_Mongo<MoneyOffBudget, long>
    {
        /// <summary>
        /// 获取预算
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="moneyOffId"></param>
        /// <returns></returns>
        public List<MoneyOffBudget> GetList(long mallId, long moneyOffId) {
            return GetList(x => x.MallID == mallId && x.MoneyOffID == moneyOffId && x.Status == Mallcoo.Lib.Enum.Status.Normal);
        }
        /// <summary>
        /// 获取预算
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="moneyOffId"></param>
        /// <returns></returns>
        public List<MoneyOffBudget> GetList(long mallId, List<long> moneyOffIds) {
            return GetList(x => x.MallID == mallId && moneyOffIds.Contains(x.MoneyOffID) && x.Status == Mallcoo.Lib.Enum.Status.Normal);
        }
    }
}
