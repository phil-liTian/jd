using EntityFramework.Repository;
using Mallcoo.Lib.Enum;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.Service.Repository;
using ShoppingMall.Service.Repository.Model;
using System.Linq.Expressions;

namespace ShoppingMall.Service.Repository
{
    /// <summary>
    /// 商品规格计费方式
    /// </summary>
    public class ProductSpecExpensesRespository : EFRepository<ProductSpecExpenses, long>
    {
        public ProductSpecExpensesRespository(DbContext context)
            : base(context)
        {
        }

        public List<ProductSpecExpensesRepModel> GetSpecExpensesList(long mallId, List<long> productIds, List<long> productSpecIds,bool checkStatus=true)
        {
            var predicate = PredicateBuilder.True<ProductSpecExpenses>();
            predicate = predicate.And(t => t.MallID == mallId && productIds.Contains(t.ProductID) && productSpecIds.Contains(t.ProductSpecID));
            if (checkStatus) {
                predicate = predicate.And(t => t.Status == Status.Normal);
            }
            Expression<Func<ProductSpecExpenses, ProductSpecExpensesRepModel>> fieldPredicate = x => new ProductSpecExpensesRepModel
            {
                ID = x.ID,
                ProductID = x.ProductID,
                MarketPrice = x.MarketPrice,
                Price = x.Price,
                Points = x.Points,
                ProductSpecID = x.ProductSpecID,
                SumPrice = x.SumPrice
            };
            return readOnlyContext.Set<ProductSpecExpenses>().AsNoTracking().AsExpandable().Where(predicate).Select(fieldPredicate).ToList();
        }
    }
}
