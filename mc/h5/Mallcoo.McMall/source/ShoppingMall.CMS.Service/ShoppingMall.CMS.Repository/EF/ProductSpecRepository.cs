using EntityFramework.Repository;
using Mallcoo.Lib.Enum;
using MySql.Data.MySqlClient;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace ShoppingMall.CMS.Repository
{
    public class ProductSpecRepository : EFRepository<ProductSpec, long>
    {
        public ProductSpecRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
            : base(context, readOnlyContextList)
        {

        }

        public void Delete()
        {

        }


        #region 获取指定商品下所有的规格集合
        /// <summary>
        /// 获取指定商场下，获取指定商品下所有的规格集合
        /// </summary>
        /// <param name="productID">商品ID</param>
        /// <returns></returns>
        public IQueryable<ProductSpec> GetListByProductID(long productID)
        {
            return GetList(x => x.ProductID == productID && x.Status == Status.Normal, readPreference: ReadPreference.Primary);
        }
        #endregion

        #region 获取指定商品下所有的规格集合
        /// <summary>
        /// 获取指定商场下，获取指定商品下所有的规格集合
        /// </summary>
        /// <param name="productID">商品ID</param>
        /// <returns></returns>
        public IQueryable<ProductSpec> GetListByProductID(long mallID,long productID)
        {
            return GetList(x => x.MallID == mallID && x.ProductID == productID && x.Status == Status.Normal);
        }
        #endregion


        #region 更新库存
        public bool UpdateInventory(int operateStore, long productId, long productSpecId)
        {
            bool isOk = false;
            TransactionOptions transactionOption = new TransactionOptions();
            transactionOption.IsolationLevel = IsolationLevel.RepeatableRead;
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, transactionOption))
            {
                int productResult = 0;
                StringBuilder sqlBuilder = new StringBuilder();
                if (operateStore > 0)
                {
                    sqlBuilder.Append($" update `product_spec` set StoreCount = StoreCount + {operateStore} where ID = {productSpecId};");
                    sqlBuilder.Append($" update `product` set StoreCount = StoreCount + {operateStore} where ID = {productId};");

                }
                else
                {
                    sqlBuilder.Append($" update `product_spec` set StoreCount = StoreCount + {operateStore}  where ID = {productSpecId} and StoreCount >= {-operateStore};");
                    sqlBuilder.Append($" update `product` set StoreCount = StoreCount + {operateStore}  where ID = {productId} and StoreCount >= {-operateStore};");
                }

                productResult += context.Database.ExecuteSqlCommand(sqlBuilder.ToString(), new SqlParameter[0]);

                if (productResult == 2)
                {
                    scope.Complete();
                    isOk = true;
                }
            }
            return isOk;
        }

        public void UpdateSec(long productSpecId, bool isSale)
        {
            string sql = $" update `product_spec` set isSale = @isSale where ID = @productSpecId ;";
            var parms = new MySqlParameter[] {
                new MySqlParameter("@isSale",isSale),
                new MySqlParameter("@productSpecId",productSpecId),
            };
            context.Database.ExecuteSqlCommand(sql, parms);
        }

        /// <summary>
        /// 扣减库存 以及修改销量
        /// </summary>
        /// <param name="operateStore"></param>
        /// <param name="productId"></param>
        /// <param name="productSpecId"></param>
        /// <returns></returns>
        public bool UpdateInventoryWishSaleCount(int operateStore, long productId, long productSpecId)
        {
            bool isOk = false;
            TransactionOptions transactionOption = new TransactionOptions();
            transactionOption.IsolationLevel = IsolationLevel.RepeatableRead;
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, transactionOption))
            {
                int productResult = 0;
                StringBuilder sqlBuilder = new StringBuilder();
                if (operateStore > 0)
                {
                    sqlBuilder.Append($" update `product_spec` set StoreCount = StoreCount + {operateStore},SaleCount=SaleCount-{operateStore} where ID = {productSpecId};");
                    sqlBuilder.Append($" update `product` set StoreCount = StoreCount + {operateStore},SaleCount=SaleCount-{operateStore} where ID = {productId};");
                }
                else
                {
                    sqlBuilder.Append($" update `product_spec` set StoreCount = StoreCount + {operateStore},SaleCount=SaleCount-{operateStore}  where ID = {productSpecId} and StoreCount >= {-operateStore};");
                    sqlBuilder.Append($" update `product` set StoreCount = StoreCount + {operateStore},SaleCount=SaleCount-{operateStore}  where ID = {productId} and StoreCount >= {-operateStore};");
                }

                productResult += context.Database.ExecuteSqlCommand(sqlBuilder.ToString(), new SqlParameter[0]);

                if (productResult == 2)
                {
                    scope.Complete();
                    isOk = true;
                }
            }
            return isOk;
        }
        #endregion


        /// <summary>
        /// product_sale_total 表刷数据
        /// </summary>
        /// <param name="id"></param>
        /// <param name="qty"></param>
        public void FlushProductSale(long id, int qty)
        {
            string sql = $" update `product_sale_total` set sale_qty = @sale_qty where ID = @id ;";
            var parms = new MySqlParameter[] {
                new MySqlParameter("@sale_qty",qty),
                new MySqlParameter("@id",id),
            };
            context.Database.ExecuteSqlCommand(sql, parms);
        }

        public void FlushProductSaleDaily(long id, string batch, int qty)
        {
            string sql = $" update `product_sale_daily` set sale_qty = @sale_qty,batch=@batch where ID = @id ;";
            var parms = new MySqlParameter[] {
                new MySqlParameter("@sale_qty",qty),
                new MySqlParameter("@batch",batch),
                new MySqlParameter("@id",id),
            };
            context.Database.ExecuteSqlCommand(sql, parms);
        }

        public void FlushProductBatch(long id)
        {
            string sql = $" update `product_batch` set sale_over = @sale_over where ID = @id ;";
            var parms = new MySqlParameter[] {
                new MySqlParameter("@sale_over",0),
                new MySqlParameter("@id",id),
            };
            context.Database.ExecuteSqlCommand(sql, parms);
        }

        public void FlushSkuPriceDaily(long wineBodyId)
        {
            string sql = $" update `sku_price_daily` set guide_price = sale_price where winebody_id=@winebody_id and guide_price!=sale_price  ;";
            var parms = new MySqlParameter[] {
                new MySqlParameter("@winebody_id",wineBodyId),
            };
            context.Database.ExecuteSqlCommand(sql, parms);
        }

        public void FlushSkuPriceDailyQty(long id, int sale_qty, int deposit_qty)
        {
            decimal deposit_rate = sale_qty == 0 ? 0 : Math.Floor(Convert.ToDecimal(deposit_qty * 100 / sale_qty)) / 100;
            string sql = $" update `sku_price_daily` set deposit_rate = @deposit_rate,deposit_qty=@deposit_qty,sale_qty=@sale_qty where id=@id   ;";
            var parms = new MySqlParameter[] {
                new MySqlParameter("@deposit_rate",deposit_rate),
                new MySqlParameter("@deposit_qty",deposit_qty),
                new MySqlParameter("@sale_qty",sale_qty),
                new MySqlParameter("@id",id),
            };
            context.Database.ExecuteSqlCommand(sql, parms);
        }

        public void UpdateCode(long productId)
        {

            string sql = $" update  product_spec set `code`=REPLACE(REPLACE(REPLACE(REPLACE(`Code`,CHAR(13),''),CHAR(10),''),CHAR(9),''),' ','') where productid=@productid ";
            var parms = new MySqlParameter[] {
                new MySqlParameter("@productid",productId),
            };
            context.Database.ExecuteSqlCommand(sql, parms);
        }


        /// <summary>
        /// 删除指定的商品规格
        /// </summary>
        /// <param name="id"></param>
        /// <param name="productId"></param>
        /// <param name="updateId"></param>
        /// <param name="updateName"></param>
        public int DelForId(long id, long productId, long updateId, string updateName)
        {
            string sql = $" update `product_spec` set `Status` = @Status,UpdatorID=@UpdatorID,Updator=@Updator,UpdateTime=@UpdateTime where id=@id and ProductID = @ProductID and Status != @QueryStatus  ;";
            var parms = new MySqlParameter[] {
                new MySqlParameter("@Status",(int)Status.Deleted),
                new MySqlParameter("@UpdatorID",updateId),
                new MySqlParameter("@Updator",updateName),
                new MySqlParameter("@UpdateTime",DateTime.Now),
                new MySqlParameter("@id",id),
                new MySqlParameter("@ProductID",productId),
                new MySqlParameter("@QueryStatus",(int)Status.Deleted),
            };
            return context.Database.ExecuteSqlCommand(sql, parms);
        }
    }
}
