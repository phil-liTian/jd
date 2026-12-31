using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo
{
    public class MoneyOffBudgetRepository : ShoppingMallBaseRepository_Mongo<MoneyOffBudget, long>
    {
        /// <summary>
        /// 获取预算
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="moneyOffId"></param>
        /// <returns></returns>
        public List<MoneyOffBudget> GetList(long mallId, long moneyOffId)
        {
            return GetList(x => x.MallID == mallId && x.MoneyOffID == moneyOffId && x.Status == Mallcoo.Lib.Enum.Status.Normal);
        }
    }
}
