using EntityFramework.Repository;
using Mc.Mall.Enum;
using ShoppingMall.Entity;
using ShoppingMall.Enum.PutInProduct;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Transactions;

namespace ShoppingMall.ClientApp.Repository
{
    /// <summary>
    /// 商品规格
    /// </summary>
    public class ProductSpecRepository : EFRepository<ProductSpec, long>
    {
        public ProductSpecRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
            : base(context, readOnlyContextList)
        {

        }

        /// <summary>
        /// 根据商品ID获取商品规格
        /// </summary>
        /// <param name="pid"></param>
        /// <returns></returns>
        public IQueryable<ProductSpec> GetList(long pid)
        {
            return base.GetList(x => x.ProductID == pid && x.Status == Status.Normal);
        }

        /// <summary>
        /// 根据商品ID获取商品规格
        /// </summary>
        /// <param name="pid"></param>
        /// <returns></returns>
        public IQueryable<ProductSpec> GetList(List<long> pids)
        {
            return base.GetList(x => pids.Contains(x.ProductID) && x.Status == Status.Normal);
        }

        /// <summary>
        /// 根据商品ID获取商品规格
        /// </summary>
        /// <param name="pid"></param>
        /// <returns></returns>
        public IQueryable<ProductSpec> GetListByProductIDs(IEnumerable<long> pids)
        {
            return base.GetList(x => pids.Contains(x.ProductID) && x.Status == Status.Normal);
        }

        /// <summary>
        /// 根据商品规格Ids获取对应的商品规格列表
        /// </summary>
        /// <param name="propertyValueIds">商品规格值ids集合</param>
        /// <param name="productIds">商品ids集合</param>
        /// <returns></returns>
        public IQueryable<ProductSpec> GetListByPropertyValueIds(IEnumerable<string> propertyValueIds, IEnumerable<long> productIds, ReadPreference readPreference = null)
        {
            return base.GetList(x => propertyValueIds.Contains(x.PropertyValueIds) && productIds.Contains(x.ProductID) && x.Status == Status.Normal, readPreference: readPreference);
        }

        /// <summary>
        /// 根据商品规格Ids获取对应的商品规格列表
        /// </summary>
        /// <param name="propertyValueIds">商品规格值ids集合</param>
        /// <param name="productIds">商品ids集合</param>
        /// <returns></returns>
        public IQueryable<ProductSpec> GetListByPropertyValueIds(IEnumerable<string> propertyValueIds)
        {
            return base.GetList(x => propertyValueIds.Contains(x.PropertyValueIds) && x.Status == Status.Normal);
        }

        /// <summary>
        /// 根据规格值获取其对应的商品规格对象
        /// </summary>
        /// <param name="propertyValueIds">商品规格值</param>
        /// <param name="productId">商品Id</param>
        /// <returns></returns>
        public ProductSpec GetByPropertyValueIds(string propertyValueIds, long productId)
        {
            return base.Get(x => x.PropertyValueIds == propertyValueIds && x.ProductID == productId && x.Status == Status.Normal);
        }

        /// <summary>
        /// 根据商品Id获取其默认的商品规格对象
        /// </summary>
        /// <param name="productId">商品Id</param>
        /// <returns></returns>
        public ProductSpec GetByProductIdAndDefault(long productId)
        {
            return base.Get(x => x.ProductID == productId && x.IsDefault && x.Status == Status.Normal);
        }

        /// <summary>
        /// 根据ProductSpecID更新对应的商品规格库存（第三方库存与本地库存同步用）
        /// </summary>
        /// <param name="id"></param>
        /// <param name="storeCount"></param>
        /// <returns></returns>
        public bool FindAndUpdateStoreCountByID(long id, int storeCount)
        {
            string sqlUpdate = string.Format("update product_spec set StoreCount = {0} where ID = {1}", storeCount, id);
            int result = context.Database.ExecuteSqlCommand(sqlUpdate, new SqlParameter[0]);
            if (result == 1)
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// 更新库存 
        /// </summary>
        /// <param name="specToUpdateQuaList"></param>
        /// item1 扣库存数量
        /// item2 productSpec 
        /// item3 是否是活动
        /// item4 活动Id
        /// item5 活动子集Id
        /// item6 活动类型
        /// <returns></returns>
        public List<long> FindAndModifyForSubtractStoreCount(List<Tuple<int, ProductSpec, bool, long, string, PutTypeEnum>> specToUpdateQuaList)
        {

            //单个sku 库存扣减
            if (specToUpdateQuaList.Count == 1)
            {
                return DeductSingleStoreCount(specToUpdateQuaList);
            }

            //注：现在的配置只支持单数据库的本地事务（若要连接多个数据库做事务管理则需要打开服务和防火墙之类的配置）

            TransactionOptions transactionOption = new TransactionOptions();
            transactionOption.IsolationLevel = IsolationLevel.RepeatableRead;
            var specIds = new List<long>();
            //TransactionScope 中不能有多个Context
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, transactionOption))
            {
                foreach (var item in specToUpdateQuaList)
                {
                    StringBuilder sqlBuilder = new StringBuilder();

                    if (!item.Item3)
                    {
                        //扣库存的逻辑必须先 product_spec 后 product,严格保持统一
                        //更新对应规格库存
                        sqlBuilder.Append(string.Format("update product_spec set StoreCount = StoreCount - {0} where ID = {1} and StoreCount >= {0} ; ", item.Item1, item.Item2.ID));

                        //更新该规格对应的商品的总库存
                        sqlBuilder.Append(string.Format(" update product set StoreCount = StoreCount - {0} where ID = {1} and StoreCount >= {0} ;", item.Item1, item.Item2.ProductID));

                        int productResult = context.Database.ExecuteSqlCommand(sqlBuilder.ToString(), new SqlParameter[0]);
                        if (productResult < 2)
                        {
                            specIds.Add(item.Item2.ID);
                        }

                    }
                    else
                    {
                        //更新库存投放表
                        sqlBuilder.Append(string.Format("update putinproduct set storeovercount = storeovercount - {0} where thirdid = '{1}' and PutType={2} and ProductID={3} and skuid={4} and ChildItemId='{5}'  and storeovercount >= {0} ; ",
                            item.Item1, item.Item4, (int)item.Item6, item.Item2.ProductID, item.Item2.ID, item.Item5));

                        int productResult = context.Database.ExecuteSqlCommand(sqlBuilder.ToString(), new SqlParameter[0]);
                        if (productResult < 1)
                        {
                            specIds.Add(item.Item2.ID);
                        }
                    }
                }

                if (specIds.Count == 0)
                {
                    scope.Complete();
                }
            }
            return specIds;
        }

        /// <summary>
        /// 单个sku 库存扣减
        /// </summary>
        /// <param name="specToUpdateQuaList"></param>
        /// <returns></returns>
        private List<long> DeductSingleStoreCount(List<Tuple<int, ProductSpec, bool, long, string, PutTypeEnum>> specToUpdateQuaList)
        {
            var specIds = new List<long>();
            var item = specToUpdateQuaList.FirstOrDefault();

            if (!item.Item3)
            {
                //sku库存扣减
                string specSql = string.Format("update product_spec set StoreCount = StoreCount - {0} where ID = {1} and StoreCount >= {0} ; ", item!.Item1, item.Item2.ID);
                var count = context.Database.ExecuteSqlCommand(specSql, new SqlParameter[0]);
                if (count < 1)
                {
                    specIds.Add(item.Item2.ID);
                    return specIds;
                }

                //商品库存扣减
                string productSql = string.Format(" update product set StoreCount = StoreCount - {0} where ID = {1} and StoreCount >= {0} ;", item.Item1, item.Item2.ProductID);
                context.Database.ExecuteSqlCommand(productSql, new SqlParameter[0]);
                context.SaveChanges();
            }
            else
            {
                string putinProductSql = string.Format("update putinproduct set storeovercount = storeovercount - {0} where thirdid = '{1}' and PutType={2} and ProductID={3} and skuid={4} and ChildItemId='{5}'  and storeovercount >= {0} ; ",
                                item.Item1, item.Item4, (int)item.Item6, item.Item2.ProductID, item.Item2.ID, item.Item5);
                var count = context.Database.ExecuteSqlCommand(putinProductSql, new SqlParameter[0]);
                if (count < 1)
                {
                    specIds.Add(item.Item2.ID);
                    return specIds;
                }
                context.SaveChanges();
            }
            return specIds;
        }

        /// <summary>
        /// 归还库存
        /// </summary>
        /// <param name="inventoryList">需要归还的库存（<商品规格id，需要归还的库存数量>）</param>
        /// <param name="productIdDic">商品Id集合<商品规格Id,商品Id></param>
        /// <returns>true成功</returns>
        public bool AddStoreCount(List<Tuple<long, int>> inventoryList, Dictionary<long, long> productIdDic)
        {
            //商品的受影响条数
            int productSumCount = 0;
            //商品规格的受影响条数
            int sumCount = 0;
            foreach (var t in inventoryList)
            {
                //归还商品规格的库存
                string sqlUpdate = string.Format(" update product_spec set StoreCount = StoreCount + {0} where ID = {1} ", t.Item2, t.Item1);
                var result = context.Database.ExecuteSqlCommand(sqlUpdate, new SqlParameter[0]);
                sumCount += result;

                //归还商品总库存
                var productId = productIdDic[t.Item1];
                string sqlUpdate_Product = string.Format(" update product set StoreCount = StoreCount + {0} where ID = {1} ", t.Item2, productId);
                var productResult = context.Database.ExecuteSqlCommand(sqlUpdate_Product, new SqlParameter[0]);
                productSumCount += productResult;
            }
            if ((sumCount == inventoryList.Count()) && productSumCount == inventoryList.Count())
            {
                return true;
            }
            else
            {
                return false;
            }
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
        /// 扣减猫库库存
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public List<long> DeductInventory(List<Tuple<int, ProductSpec>> list)
        {
            //注：现在的配置只支持单数据库的本地事务（若要连接多个数据库做事务管理则需要打开服务和防火墙之类的配置）

            TransactionOptions transactionOption = new TransactionOptions();
            transactionOption.IsolationLevel = IsolationLevel.RepeatableRead;
            var specIds = new List<long>();
            //TransactionScope 中不能有多个Context
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, transactionOption))
            {
                foreach (var item in list)
                {
                    StringBuilder sqlBuilder = new StringBuilder();

                    //扣库存的逻辑必须先 product_spec 后 product,严格保持统一
                    //更新对应规格库存
                    sqlBuilder.Append(string.Format("update product_spec set StoreCount = StoreCount - {0} where ID = {1} and StoreCount >= {0} ; ", item.Item1, item.Item2.ID));

                    //更新该规格对应的商品的总库存
                    sqlBuilder.Append(string.Format(" update product set StoreCount = StoreCount - {0} where ID = {1} and StoreCount >= {0} ;", item.Item1, item.Item2.ProductID));

                    int productResult = context.Database.ExecuteSqlCommand(sqlBuilder.ToString(), new SqlParameter[0]);
                    if (productResult < 2)
                    {
                        specIds.Add(item.Item2.ID);
                    }
                }

                if (specIds.Count == 0)
                {
                    scope.Complete();
                }
            }
            return specIds;
        }
    }
}
