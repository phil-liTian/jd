using EntityFramework.Repository;
using MySql.Data.MySqlClient;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.Task.Repository.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace ShoppingMall.Task.Repository
{
    public class ProductSpecRepository : EFRepository<ProductSpec, long>
    {
        public ProductSpecRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
            : base(context, readOnlyContextList)
        {

        }

        /// <summary>
        /// 根据规格值集合获取对应的数据集合
        /// </summary>
        /// <param name="propertyValueIds"></param>
        /// <returns></returns>
        public List<ProductSpec> GetListByPropertyValueIds(IEnumerable<string> propertyValueIds)
        {
            return GetList(x => propertyValueIds.Contains(x.PropertyValueIds)).ToList();
        }

        /// <summary>
        /// 根据code获取对应规格
        /// </summary>
        /// <param name="code"></param>
        /// <param name="productSource3TP"></param>
        /// <returns></returns>
        public ProductSpec GetByCode(string code, ProductSource3TP productSource3TP)
        {
            return Get(x => x.Code == code && x.ProductSource3TP == productSource3TP && x.Status != Mallcoo.Lib.Enum.Status.Deleted);
        }

        public List<ProductSpecKeyFieldRepModel> GetProductSpec(Expression<Func<ProductSpec, bool>> filterPredicate)
        {
            Expression<Func<ProductSpec, ProductSpecKeyFieldRepModel>> fieldPredicate = x => new ProductSpecKeyFieldRepModel
            {
                Id = x.ID,
                MallId = x.MallID,
                ShopId = x.ShopID,
                ProductId = x.ProductID,
                PropertyValueIds = x.PropertyValueIds,
                PropertyValueNames = x.PropertyValueNames,
                StoreCount = x.StoreCount
            };
            return GetList(filterPredicate, fieldPredicate).ToList();
        }

        /// <summary>
        /// 库存退还
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="productId"></param>
        /// <param name="sepcID"></param>
        /// <param name="backQuantity"></param>
        /// <param name="work"></param>
        /// <returns></returns>
        public int StockReturn(long mallId, long productId, long sepcID, int backQuantity, bool returnSaleCount, UnitOfWork work)
        {

            StringBuilder sqlBuilder = new StringBuilder();
            //扣库存的逻辑必须先 product_spec 后 product,严格保持统一
            //更新对应规格库存
            sqlBuilder.Append("update product_spec set StoreCount = StoreCount + @backQuantity ");
            if (returnSaleCount)
            {
                sqlBuilder.Append(",salecount=salecount-@backQuantity ");
            }
            sqlBuilder.Append(" where ID = @sepcID ; ");
            //更新该规格对应的商品的总库存
            sqlBuilder.Append(" update product set StoreCount = StoreCount + @backQuantity ");
            if (returnSaleCount)
            {
                sqlBuilder.Append(",salecount=salecount-@backQuantity ");
            }
            sqlBuilder.Append(" where ID = @productId; ");
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@backQuantity",backQuantity),
                new MySqlParameter("@sepcID",sepcID),
                new MySqlParameter("@productId",productId)
           };
            return work.context.Database.ExecuteSqlCommand(sqlBuilder.ToString(), parms);
        }


        /// <summary>
        /// 更新库存
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="productId"></param>
        /// <param name="sepcID"></param>
        /// <param name="backQuantity"></param>
        /// <param name="work"></param>
        /// <returns></returns>
        public int UpdateStock(UnitOfWork work, long specID, long stockCount, string updator, long updateId)
        {

            var sql = "update product_spec set StoreCount =@stockCount,UpdateTime = @updateTime,updator=@updator,updatorid=@updatorid where id = @specId";

            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@stockCount",stockCount),
                new MySqlParameter("@specId",specID),
                 new MySqlParameter("@updateTime",DateTime.Now),
                new MySqlParameter("@updator",updator),
                new MySqlParameter("@updatorid",updateId),
           };
            return work.context.Database.ExecuteSqlCommand(sql, parms);
        }






        /// <summary>
        /// 提交订单的更新库存 
        /// </summary>
        /// <param name="specToUpdateQuaList"></param>
        /// item1 扣库存数量
        /// item2 productSpec 
        /// <returns></returns>
        public List<long> FindAndModifyForSubtractStoreCount(List<Tuple<int, ProductSpec>> specToUpdateQuaList)
        {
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
