using EntityFramework.Repository;
using Mc.Mall.Enum;
using ShoppingMall.Entity;
using ShoppingMall.Service.Repository.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Transactions;

namespace ShoppingMall.Service.Repository
{
    /// <summary>
    /// 商品规格
    /// </summary>
    public class ProductSpecRepository : EFRepository<ProductSpec, long>
    {
        public ProductSpecRepository(DbContext context)
            : base(context)
        {

        }

        /// <summary>
        /// 根据商品规格Ids获取对应的商品规格列表
        /// </summary>
        /// <param name="propertyValueIds">商品规格值ids集合</param>
        /// <param name="productIds">商品ids集合</param>
        /// <returns></returns>
        public IQueryable<ProductSpec> GetListByPropertyValueIds(IEnumerable<string> propertyValueIds, IEnumerable<long> productIds)
        {
            return base.GetList(x => propertyValueIds.Contains(x.PropertyValueIds) && productIds.Contains(x.ProductID) && x.Status == Status.Normal);
        }

        /// <summary>
        /// 修改商品规格的销售数 SaleCount
        /// </summary>
        /// <param name="inventoryList"></param>
        /// <returns></returns>
        public bool AddSaleCount(List<Tuple<long, int>> inventoryList)
        {
            //商品规格的受影响条数
            int sumCount = 0;
            foreach (var t in inventoryList)
            {
                string sqlUpdate = string.Format(" update product_spec set SaleCount = SaleCount + {0} where ID = {1} ", t.Item2, t.Item1);
                var result = context.Database.ExecuteSqlCommand(sqlUpdate, new SqlParameter[0]);
                sumCount += result;
            }
            if (sumCount == inventoryList.Count())
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 获取在售的规格
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="productIds"></param>
        /// <returns></returns>
        public List<ProductSpecRepModel> GetListByProductIds(long mallId, List<long> productIds, bool chechStatus = true)
        {
            var predicate = PredicateBuilder.True<ProductSpec>();
            predicate = predicate.And(t => t.MallID == mallId);
            predicate = predicate.And(x => productIds.Contains(x.ProductID));
            if (chechStatus)
            {
                predicate = predicate.And(x => x.IsSale);
                predicate = predicate.And(x => x.Status == Status.Normal);
            }
            Expression<Func<ProductSpec, ProductSpecRepModel>> fieldPredicate = x => new ProductSpecRepModel
            {
                ID = x.ID,
                Code = x.Code,
                MallID = x.MallID,
                ShopID = x.ShopID,
                ProductID = x.ProductID,
                PropertyValueIds = x.PropertyValueIds,
                PropertyValueNames = x.PropertyValueNames,
                StoreCount = x.StoreCount,
                IsDefault = x.IsDefault
            };
            return readOnlyContext.Set<ProductSpec>().AsNoTracking().AsExpandable().Where(predicate).Select(fieldPredicate).ToList();
        }

        /// <summary>
        /// 扣减库存
        /// </summary>
        /// <param name="dict"></param>
        /// <returns></returns>
        public bool StockDeduct(Dictionary<long, Tuple<long, int, string>> dict)
        {
            TransactionOptions transactionOption = new TransactionOptions();
            transactionOption.IsolationLevel = IsolationLevel.RepeatableRead;
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, transactionOption))
            {
                foreach (var item in dict)
                {
                    StringBuilder sqlBuilder = new StringBuilder();
                    //扣库存的逻辑必须先 product_spec 后 product,严格保持统一
                    //更新对应规格库存
                    sqlBuilder.Append(string.Format("update product_spec set StoreCount = StoreCount - {0} ,SaleCount = SaleCount + {0} where ID = {1} and StoreCount >= {0} ; ", item.Value.Item2, item.Key));

                    //更新该规格对应的商品的总库存
                    sqlBuilder.Append(string.Format(" update product set StoreCount = StoreCount - {0},SaleCount = SaleCount + {0} where ID = {1} and StoreCount >= {0} ;", item.Value.Item2, item.Value.Item1));

                    int productResult = context.Database.ExecuteSqlCommand(sqlBuilder.ToString(), new SqlParameter[0]);
                    if (productResult < 2)
                    {
                        return false;
                    }
                }
                scope.Complete();
            }
            return true;
        }

        /// <summary>
        /// 扣减库存(抖音专属)
        /// </summary>
        /// <param name="dict"></param>
        /// <returns></returns>
        //public bool StockDeductForTT(Dictionary<long, Tuple<long, int, string>> dict)
        //{


        //    foreach (var item in dict)
        //    {
        //        //sku库存扣减
        //        string specSql = string.Format("update product_spec set StoreCount = StoreCount - {0} where ID = {1} and StoreCount >= {0} ; ", item.Value.Item2, item.Key);
        //        var count = context.Database.ExecuteSqlCommand(specSql, new SqlParameter[0]);
        //        if (count < 1)
        //        {
        //            return false;
        //        }
        //        //商品库存扣减
        //        string productSql = string.Format(" update product set StoreCount = StoreCount - {0} where ID = {1} and StoreCount >= {0} ;", item.Value.Item2, item.Value.Item1);
        //        context.Database.ExecuteSqlCommand(productSql, new SqlParameter[0]);
        //        context.SaveChanges();
        //    }

      
        //    return true;
        //}

        /// <summary>
        /// 扣减库存
        /// </summary>
        /// <param name="dict"></param>
        /// <returns></returns>
        public bool StockDeductSingle(long productId, long specId, int quantity)
        {
            //sku库存扣减
            string specSql = string.Format("update product_spec set StoreCount = StoreCount - {0} where ID = {1} and StoreCount >= {0} ; ", quantity, specId);
            var count = context.Database.ExecuteSqlCommand(specSql, new SqlParameter[0]);
            if (count < 1)
            {
                return false;
            }

            //商品库存扣减
            string productSql = string.Format(" update product set StoreCount = StoreCount - {0} where ID = {1} and StoreCount >= {0} ;", quantity, productId);
            context.Database.ExecuteSqlCommand(productSql, new SqlParameter[0]);
            context.SaveChanges();
            return true;
        }

        /// <summary>
        ///  回退库存
        /// </summary>
        /// <param name="dict"></param>
        /// <returns></returns>
        public bool StockRecovery(Dictionary<long, Tuple<long, int, string>> dict)
        {
            TransactionOptions transactionOption = new TransactionOptions();
            transactionOption.IsolationLevel = IsolationLevel.RepeatableRead;
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, transactionOption))
            {
                foreach (var item in dict)
                {
                    StringBuilder sqlBuilder = new StringBuilder();
                    //扣库存的逻辑必须先 product_spec 后 product,严格保持统一
                    //更新对应规格库存
                    sqlBuilder.Append(string.Format("update product_spec set StoreCount = StoreCount + {0},SaleCount = SaleCount + {1}  where ID = {2} ; ", item.Value.Item2, -item.Value.Item2, item.Key));

                    //更新该规格对应的商品的总库存
                    sqlBuilder.Append(string.Format(" update product set StoreCount = StoreCount + {0},SaleCount = SaleCount + {1}  where ID = {2} ;", item.Value.Item2, -item.Value.Item2, item.Value.Item1));

                    int productResult = context.Database.ExecuteSqlCommand(sqlBuilder.ToString(), new SqlParameter[0]);
                    if (productResult < 2)
                    {
                        return false;
                    }
                }
                scope.Complete();
            }
            return true;
        }
    }
}
